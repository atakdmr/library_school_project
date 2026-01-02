"""
PDF Tarama ve İçerik Çıkarma Modülü
"""
import os
import pdf_reader
from database import Database
from typing import List, Dict
from datetime import datetime


class PDFScanner:
    def __init__(self, db: Database):
        """PDF tarayıcı başlat"""
        self.db = db
    
    def klasoru_tara(self, klasor_yolu: str = ".") -> List[Dict]:
        """Klasördeki PDF dosyalarını tara ve veritabanına kaydet"""
        sonuclar = []
        pdf_dosyalari = pdf_reader.klasordeki_pdf_tara(klasor_yolu)
        
        for pdf in pdf_dosyalari:
            try:
                if pdf['basari']:
                    # PDF içeriğinden kitap bilgilerini çıkar
                    kitap_bilgileri = self._pdf_icerikten_bilgi_cikar(
                        pdf['dosya_adi'],
                        pdf['metin']
                    )
                    
                    # Veritabanına kaydet
                    if kitap_bilgileri:
                        kitap_id = self.db.kitap_ekle(kitap_bilgileri)
                        
                        # Tarama geçmişini kaydet
                        cursor = self.db.get_cursor()
                        cursor.execute("""
                            INSERT INTO pdf_tarama_gecmisi 
                            (dosya_yolu, dosya_adi, durum, kitap_id, sayfa_sayisi, karakter_sayisi)
                            VALUES (%s, %s, %s, %s, %s, %s)
                        """, (
                            pdf['dosya_yolu'],
                            pdf['dosya_adi'],
                            'Başarılı',
                            kitap_id,
                            pdf.get('sayfa_sayisi', 0),
                            len(pdf.get('metin', ''))
                        ))
                        self.db.connection.commit()
                        cursor.close()
                        
                        sonuclar.append({
                            'dosya': pdf['dosya_adi'],
                            'durum': 'Başarılı',
                            'kitap_id': kitap_id
                        })
                    else:
                        sonuclar.append({
                            'dosya': pdf['dosya_adi'],
                            'durum': 'Bilgi çıkarılamadı'
                        })
                else:
                    # Hata durumunu kaydet
                    cursor = self.db.get_cursor()
                    cursor.execute("""
                        INSERT INTO pdf_tarama_gecmisi 
                        (dosya_yolu, dosya_adi, durum, hata_mesaji)
                        VALUES (%s, %s, %s, %s)
                    """, (
                        pdf.get('dosya_yolu', ''),
                        pdf['dosya_adi'],
                        'Hata',
                        pdf.get('hata', 'Bilinmeyen hata')
                    ))
                    self.db.connection.commit()
                    cursor.close()
                    
                    sonuclar.append({
                        'dosya': pdf['dosya_adi'],
                        'durum': 'Hata',
                        'hata': pdf.get('hata', 'Bilinmeyen hata')
                    })
            except Exception as e:
                sonuclar.append({
                    'dosya': pdf['dosya_adi'],
                    'durum': 'Hata',
                    'hata': str(e)
                })
        
        return sonuclar
    
    def _pdf_icerikten_bilgi_cikar(self, dosya_adi: str, icerik: str) -> Dict:
        """PDF içeriğinden kitap bilgilerini çıkar"""
        # Dosya adından bilgi çıkarma
        dosya_adi_temiz = dosya_adi.replace('.pdf', '').replace('_', ' ').replace('-', ' ')
        
        # Basit bir parsing - gerçek uygulamada daha gelişmiş NLP kullanılabilir
        satirlar = icerik.split('\n')[:50]  # İlk 50 satırı al
        
        kitap_bilgileri = {
            'baslik': dosya_adi_temiz,
            'pdf_yolu': dosya_adi,
            'pdf_icerik': icerik[:50000],  # İlk 50000 karakter
            'durum': 'Mevcut'
        }
        
        # İçerikten bilgi çıkarma denemeleri
        for satir in satirlar:
            satir = satir.strip()
            if not satir:
                continue
            
            # ISBN bulma
            if 'isbn' in satir.lower() or 'ISBN' in satir:
                try:
                    # ISBN numarasını çıkar
                    kelimeler = satir.split()
                    for kelime in kelimeler:
                        if len(kelime) >= 10 and any(c.isdigit() for c in kelime):
                            kitap_bilgileri['isbn'] = ''.join(c for c in kelime if c.isdigit() or c == '-')
                            break
                except:
                    pass
            
            # Yıl bulma
            if not kitap_bilgileri.get('yayin_yili'):
                try:
                    for kelime in satir.split():
                        if len(kelime) == 4 and kelime.isdigit():
                            yil = int(kelime)
                            if 1900 <= yil <= datetime.now().year:
                                kitap_bilgileri['yayin_yili'] = yil
                                break
                except:
                    pass
        
        return kitap_bilgileri
    
    def pdf_icerik_guncelle(self, kitap_id: int, pdf_yolu: str):
        """Mevcut bir kitabın PDF içeriğini güncelle"""
        try:
            pdf_sonuc = pdf_reader.pdf_oku(pdf_yolu)
            if pdf_sonuc['basari']:
                kitap = self.db.kitap_getir(kitap_id)
                if kitap:
                    kitap['pdf_icerik'] = pdf_sonuc['metin'][:50000]
                    kitap['pdf_yolu'] = pdf_yolu
                    self.db.kitap_guncelle(kitap_id, kitap)
                    return True
        except Exception as e:
            print(f"PDF güncelleme hatası: {e}")
        return False

