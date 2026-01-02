"""
PDF dosyalarını okuyup içeriklerini çıkaran modül
"""
import pdfplumber
import PyPDF2
import os
from typing import Dict, List


def pdf_oku(pdf_yolu: str) -> Dict:
    """PDF dosyasını oku ve içeriğini çıkar"""
    try:
        # pdfplumber ile okuma
        with pdfplumber.open(pdf_yolu) as pdf:
            metin = ""
            for sayfa in pdf.pages:
                metin += sayfa.extract_text() or ""
        
        return {
            "basari": True,
            "metin": metin,
            "sayfa_sayisi": len(pdf.pages)
        }
    except Exception as e:
        try:
            # PyPDF2 ile alternatif okuma
            with open(pdf_yolu, 'rb') as dosya:
                pdf_reader = PyPDF2.PdfReader(dosya)
                metin = ""
                for sayfa in pdf_reader.pages:
                    metin += sayfa.extract_text() or ""
                
                return {
                    "basari": True,
                    "metin": metin,
                    "sayfa_sayisi": len(pdf_reader.pages)
                }
        except Exception as e2:
            return {
                "basari": False,
                "hata": str(e2),
                "metin": ""
            }


def klasordeki_pdf_tara(klasor_yolu: str = ".") -> List[Dict]:
    """Klasördeki tüm PDF dosyalarını tara"""
    pdf_dosyalari = []
    
    for dosya in os.listdir(klasor_yolu):
        if dosya.lower().endswith('.pdf'):
            dosya_yolu = os.path.join(klasor_yolu, dosya)
            sonuc = pdf_oku(dosya_yolu)
            pdf_dosyalari.append({
                "dosya_adi": dosya,
                "dosya_yolu": dosya_yolu,
                **sonuc
            })
    
    return pdf_dosyalari

