"""
MySQL Veritabanı Modülü - Kütüphane Otomasyon Sistemi
"""
import mysql.connector
from mysql.connector import Error
from typing import Dict, List, Optional, Tuple
from datetime import datetime, timedelta
import os
from dotenv import load_dotenv

load_dotenv()


class Database:
    def __init__(self):
        """MySQL veritabanı bağlantısını başlat"""
        self.connection = None
        # .env dosyasını yükle
        env_file = os.path.join(os.path.dirname(__file__), '.env')
        if not os.path.exists(env_file):
            env_file = os.path.join(os.path.dirname(__file__), 'config.env')
        
        if os.path.exists(env_file):
            load_dotenv(env_file)
        
        self.config = {
            'host': os.getenv('DB_HOST', 'localhost'),
            'database': os.getenv('DB_NAME', 'kutuphane_db'),
            'user': os.getenv('DB_USER', 'root'),
            'password': os.getenv('DB_PASSWORD', ''),
            'charset': 'utf8mb4',
            'collation': 'utf8mb4_unicode_ci'
        }
        self.connect()
        self.init_database()
    
    def connect(self):
        """Veritabanına bağlan"""
        try:
            # Önce veritabanı olmadan bağlan
            temp_config = self.config.copy()
            db_name = temp_config.pop('database')
            
            self.connection = mysql.connector.connect(**temp_config)
            if self.connection.is_connected():
                cursor = self.connection.cursor()
                # Veritabanını oluştur
                cursor.execute(f"CREATE DATABASE IF NOT EXISTS {db_name} CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci")
                cursor.close()
                self.connection.close()
            
            # Veritabanı ile bağlan
            self.connection = mysql.connector.connect(**self.config)
            if self.connection.is_connected():
                print("MySQL veritabanına başarıyla bağlandı!")
        except Error as e:
            error_msg = str(e)
            if "2003" in error_msg or "Can't connect" in error_msg:
                print("\n" + "="*60)
                print("MySQL Sunucusu Çalışmıyor!")
                print("="*60)
                print("Lütfen MySQL sunucusunu başlatın:")
                print("1. MySQL servisini başlatın (Windows Services)")
                print("2. Veya XAMPP/WAMP kullanıyorsanız MySQL'i başlatın")
                print("3. Veya komut satırından: mysql -u root -p")
                print("="*60 + "\n")
            raise
    
    def get_cursor(self):
        """Cursor oluştur"""
        if not self.connection or not self.connection.is_connected():
            self.connect()
        return self.connection.cursor(dictionary=True)
    
    def init_database(self):
        """Veritabanı tablolarını oluştur"""
        cursor = self.get_cursor()
        
        try:
            # Kategoriler tablosu
            cursor.execute("""
                CREATE TABLE IF NOT EXISTS kategoriler (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    kategori_adi VARCHAR(100) NOT NULL UNIQUE,
                    aciklama TEXT,
                    olusturma_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    INDEX idx_kategori_adi (kategori_adi)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
            """)
            
            # Yayınevleri tablosu
            cursor.execute("""
                CREATE TABLE IF NOT EXISTS yayinevleri (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    yayinevi_adi VARCHAR(200) NOT NULL UNIQUE,
                    adres TEXT,
                    telefon VARCHAR(20),
                    email VARCHAR(100),
                    website VARCHAR(255),
                    olusturma_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    INDEX idx_yayinevi_adi (yayinevi_adi)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
            """)
            
            # Yazarlar tablosu
            cursor.execute("""
                CREATE TABLE IF NOT EXISTS yazarlar (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    ad VARCHAR(100) NOT NULL,
                    soyad VARCHAR(100) NOT NULL,
                    dogum_tarihi DATE,
                    ulke VARCHAR(50),
                    biyografi TEXT,
                    olusturma_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    INDEX idx_yazar_ad (ad, soyad),
                    INDEX idx_yazar_soyad (soyad)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
            """)
            
            # Kitaplar tablosu
            cursor.execute("""
                CREATE TABLE IF NOT EXISTS kitaplar (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    isbn VARCHAR(20) UNIQUE,
                    baslik VARCHAR(500) NOT NULL,
                    alt_baslik VARCHAR(500),
                    yazar_id INT,
                    yayinevi_id INT,
                    kategori_id INT,
                    yayin_yili YEAR,
                    sayfa_sayisi INT,
                    dil VARCHAR(50) DEFAULT 'Türkçe',
                    durum ENUM('Mevcut', 'Ödünç', 'Rezerve', 'Bakımda', 'Kayıp') DEFAULT 'Mevcut',
                    raf_no VARCHAR(50),
                    pdf_yolu VARCHAR(500),
                    pdf_icerik LONGTEXT,
                    kapak_resmi VARCHAR(500),
                    aciklama TEXT,
                    stok_adedi INT DEFAULT 1,
                    fiyat DECIMAL(10,2),
                    ekleme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    guncelleme_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
                    FOREIGN KEY (yazar_id) REFERENCES yazarlar(id) ON DELETE SET NULL,
                    FOREIGN KEY (yayinevi_id) REFERENCES yayinevleri(id) ON DELETE SET NULL,
                    FOREIGN KEY (kategori_id) REFERENCES kategoriler(id) ON DELETE SET NULL,
                    INDEX idx_isbn (isbn),
                    INDEX idx_baslik (baslik),
                    INDEX idx_durum (durum),
                    INDEX idx_yazar (yazar_id),
                    INDEX idx_kategori (kategori_id),
                    FULLTEXT INDEX idx_arama (baslik, pdf_icerik)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
            """)
            
            # Üye tipleri tablosu
            cursor.execute("""
                CREATE TABLE IF NOT EXISTS uye_tipleri (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    tip_adi VARCHAR(50) NOT NULL UNIQUE,
                    max_odunc_kitap INT DEFAULT 3,
                    odunc_sure_gun INT DEFAULT 14,
                    ceza_gunluk_tutar DECIMAL(5,2) DEFAULT 1.00,
                    aciklama TEXT
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
            """)
            
            # Kullanıcılar/Üyeler tablosu
            cursor.execute("""
                CREATE TABLE IF NOT EXISTS kullanicilar (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    tc_kimlik VARCHAR(11) UNIQUE,
                    ad VARCHAR(100) NOT NULL,
                    soyad VARCHAR(100) NOT NULL,
                    telefon VARCHAR(20),
                    email VARCHAR(100),
                    adres TEXT,
                    dogum_tarihi DATE,
                    uye_tipi_id INT DEFAULT 1,
                    kayit_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    son_giris_tarihi TIMESTAMP NULL,
                    aktif TINYINT(1) DEFAULT 1,
                    notlar TEXT,
                    FOREIGN KEY (uye_tipi_id) REFERENCES uye_tipleri(id),
                    INDEX idx_tc_kimlik (tc_kimlik),
                    INDEX idx_ad_soyad (ad, soyad),
                    INDEX idx_email (email),
                    INDEX idx_aktif (aktif)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
            """)
            
            # Ödünç verme tablosu
            cursor.execute("""
                CREATE TABLE IF NOT EXISTS odunc_verme (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    kitap_id INT NOT NULL,
                    kullanici_id INT NOT NULL,
                    odunc_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    son_iade_tarihi DATE NOT NULL,
                    iade_tarihi TIMESTAMP NULL,
                    durum ENUM('Ödünç', 'İade Edildi', 'Gecikmiş', 'Kayıp') DEFAULT 'Ödünç',
                    ceza_tutari DECIMAL(10,2) DEFAULT 0.00,
                    notlar TEXT,
                    iade_notlari TEXT,
                    FOREIGN KEY (kitap_id) REFERENCES kitaplar(id) ON DELETE RESTRICT,
                    FOREIGN KEY (kullanici_id) REFERENCES kullanicilar(id) ON DELETE RESTRICT,
                    INDEX idx_kitap (kitap_id),
                    INDEX idx_kullanici (kullanici_id),
                    INDEX idx_durum (durum),
                    INDEX idx_son_iade (son_iade_tarihi)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
            """)
            
            # Rezervasyon tablosu
            cursor.execute("""
                CREATE TABLE IF NOT EXISTS rezervasyonlar (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    kitap_id INT NOT NULL,
                    kullanici_id INT NOT NULL,
                    rezervasyon_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    son_gecerlilik_tarihi DATE NOT NULL,
                    durum ENUM('Beklemede', 'Hazır', 'İptal', 'Tamamlandı') DEFAULT 'Beklemede',
                    bildirim_gonderildi TINYINT(1) DEFAULT 0,
                    notlar TEXT,
                    FOREIGN KEY (kitap_id) REFERENCES kitaplar(id) ON DELETE CASCADE,
                    FOREIGN KEY (kullanici_id) REFERENCES kullanicilar(id) ON DELETE CASCADE,
                    INDEX idx_kitap (kitap_id),
                    INDEX idx_kullanici (kullanici_id),
                    INDEX idx_durum (durum)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
            """)
            
            # Ceza işlemleri tablosu
            cursor.execute("""
                CREATE TABLE IF NOT EXISTS ceza_islemleri (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    odunc_id INT,
                    kullanici_id INT NOT NULL,
                    ceza_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    ceza_tutari DECIMAL(10,2) NOT NULL,
                    ceza_sebebi ENUM('Gecikme', 'Hasarlı İade', 'Kayıp', 'Diğer') NOT NULL,
                    odeme_durumu ENUM('Ödenmedi', 'Ödendi', 'İptal') DEFAULT 'Ödenmedi',
                    odeme_tarihi TIMESTAMP NULL,
                    aciklama TEXT,
                    FOREIGN KEY (odunc_id) REFERENCES odunc_verme(id) ON DELETE SET NULL,
                    FOREIGN KEY (kullanici_id) REFERENCES kullanicilar(id) ON DELETE RESTRICT,
                    INDEX idx_kullanici (kullanici_id),
                    INDEX idx_odeme_durumu (odeme_durumu)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
            """)
            
            # PDF tarama geçmişi tablosu
            cursor.execute("""
                CREATE TABLE IF NOT EXISTS pdf_tarama_gecmisi (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    dosya_yolu VARCHAR(500) NOT NULL,
                    dosya_adi VARCHAR(255),
                    tarama_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    durum ENUM('Başarılı', 'Hata', 'İşleniyor') DEFAULT 'İşleniyor',
                    hata_mesaji TEXT,
                    kitap_id INT,
                    sayfa_sayisi INT,
                    karakter_sayisi INT,
                    FOREIGN KEY (kitap_id) REFERENCES kitaplar(id) ON DELETE SET NULL,
                    INDEX idx_durum (durum),
                    INDEX idx_tarama_tarihi (tarama_tarihi)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
            """)
            
            # Sistem logları tablosu
            cursor.execute("""
                CREATE TABLE IF NOT EXISTS sistem_loglari (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    kullanici_id INT,
                    islem_tipi VARCHAR(50) NOT NULL,
                    islem_detay TEXT,
                    ip_adresi VARCHAR(45),
                    tarayici_bilgisi VARCHAR(255),
                    islem_tarihi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY (kullanici_id) REFERENCES kullanicilar(id) ON DELETE SET NULL,
                    INDEX idx_islem_tipi (islem_tipi),
                    INDEX idx_islem_tarihi (islem_tarihi)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
            """)
            
            self.connection.commit()
            
            # Varsayılan verileri ekle
            self.insert_default_data(cursor)
            
            self.connection.commit()
            print("Veritabanı tabloları başarıyla oluşturuldu!")
            
        except Error as e:
            print(f"Veritabanı oluşturma hatası: {e}")
            self.connection.rollback()
        finally:
            cursor.close()
    
    def insert_default_data(self, cursor):
        """Varsayılan verileri ekle"""
        # Üye tipleri
        cursor.execute("SELECT COUNT(*) as sayi FROM uye_tipleri")
        if cursor.fetchone()['sayi'] == 0:
            uye_tipleri = [
                ('Normal Üye', 3, 14, 1.00, 'Standart üye tipi'),
                ('Öğrenci', 5, 21, 0.50, 'Öğrenci üye tipi'),
                ('Öğretmen', 7, 30, 0.00, 'Öğretmen üye tipi'),
                ('VIP Üye', 10, 30, 0.00, 'VIP üye tipi')
            ]
            cursor.executemany("""
                INSERT INTO uye_tipleri (tip_adi, max_odunc_kitap, odunc_sure_gun, ceza_gunluk_tutar, aciklama)
                VALUES (%s, %s, %s, %s, %s)
            """, uye_tipleri)
        
        # Kategoriler
        cursor.execute("SELECT COUNT(*) as sayi FROM kategoriler")
        if cursor.fetchone()['sayi'] == 0:
            kategoriler = [
                ('Roman', 'Roman türü kitaplar'),
                ('Bilim Kurgu', 'Bilim kurgu kitapları'),
                ('Tarih', 'Tarih kitapları'),
                ('Biyografi', 'Biyografi kitapları'),
                ('Felsefe', 'Felsefe kitapları'),
                ('Bilim', 'Bilim kitapları'),
                ('Teknoloji', 'Teknoloji kitapları'),
                ('Edebiyat', 'Edebiyat kitapları'),
                ('Çocuk', 'Çocuk kitapları'),
                ('Ders Kitabı', 'Ders kitapları')
            ]
            cursor.executemany("""
                INSERT INTO kategoriler (kategori_adi, aciklama)
                VALUES (%s, %s)
            """, kategoriler)
    
    # ========== KİTAP İŞLEMLERİ ==========
    
    def kitap_ekle(self, kitap_data: Dict) -> int:
        """Yeni kitap ekle"""
        cursor = self.get_cursor()
        try:
            cursor.execute("""
                INSERT INTO kitaplar (
                    isbn, baslik, alt_baslik, yazar_id, yayinevi_id, kategori_id,
                    yayin_yili, sayfa_sayisi, dil, durum, raf_no, pdf_yolu,
                    pdf_icerik, kapak_resmi, aciklama, stok_adedi, fiyat
                ) VALUES (%s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s)
            """, (
                kitap_data.get('isbn'),
                kitap_data.get('baslik'),
                kitap_data.get('alt_baslik'),
                kitap_data.get('yazar_id'),
                kitap_data.get('yayinevi_id'),
                kitap_data.get('kategori_id'),
                kitap_data.get('yayin_yili'),
                kitap_data.get('sayfa_sayisi'),
                kitap_data.get('dil', 'Türkçe'),
                kitap_data.get('durum', 'Mevcut'),
                kitap_data.get('raf_no'),
                kitap_data.get('pdf_yolu'),
                kitap_data.get('pdf_icerik'),
                kitap_data.get('kapak_resmi'),
                kitap_data.get('aciklama'),
                kitap_data.get('stok_adedi', 1),
                kitap_data.get('fiyat')
            ))
            kitap_id = cursor.lastrowid
            self.connection.commit()
            return kitap_id
        except Error as e:
            self.connection.rollback()
            raise e
        finally:
            cursor.close()
    
    def kitap_guncelle(self, kitap_id: int, kitap_data: Dict):
        """Kitap bilgilerini güncelle"""
        cursor = self.get_cursor()
        try:
            cursor.execute("""
                UPDATE kitaplar SET
                    isbn=%s, baslik=%s, alt_baslik=%s, yazar_id=%s, yayinevi_id=%s,
                    kategori_id=%s, yayin_yili=%s, sayfa_sayisi=%s, dil=%s,
                    durum=%s, raf_no=%s, pdf_yolu=%s, pdf_icerik=%s,
                    kapak_resmi=%s, aciklama=%s, stok_adedi=%s, fiyat=%s
                WHERE id=%s
            """, (
                kitap_data.get('isbn'),
                kitap_data.get('baslik'),
                kitap_data.get('alt_baslik'),
                kitap_data.get('yazar_id'),
                kitap_data.get('yayinevi_id'),
                kitap_data.get('kategori_id'),
                kitap_data.get('yayin_yili'),
                kitap_data.get('sayfa_sayisi'),
                kitap_data.get('dil'),
                kitap_data.get('durum'),
                kitap_data.get('raf_no'),
                kitap_data.get('pdf_yolu'),
                kitap_data.get('pdf_icerik'),
                kitap_data.get('kapak_resmi'),
                kitap_data.get('aciklama'),
                kitap_data.get('stok_adedi'),
                kitap_data.get('fiyat'),
                kitap_id
            ))
            self.connection.commit()
        except Error as e:
            self.connection.rollback()
            raise e
        finally:
            cursor.close()
    
    def kitap_sil(self, kitap_id: int):
        """Kitap sil"""
        cursor = self.get_cursor()
        try:
            cursor.execute("DELETE FROM kitaplar WHERE id=%s", (kitap_id,))
            self.connection.commit()
        except Error as e:
            self.connection.rollback()
            raise e
        finally:
            cursor.close()
    
    def kitap_getir(self, kitap_id: int) -> Optional[Dict]:
        """Kitap bilgilerini getir"""
        cursor = self.get_cursor()
        try:
            cursor.execute("""
                SELECT k.*, 
                       y.ad as yazar_ad, y.soyad as yazar_soyad,
                       yv.yayinevi_adi,
                       kat.kategori_adi
                FROM kitaplar k
                LEFT JOIN yazarlar y ON k.yazar_id = y.id
                LEFT JOIN yayinevleri yv ON k.yayinevi_id = yv.id
                LEFT JOIN kategoriler kat ON k.kategori_id = kat.id
                WHERE k.id=%s
            """, (kitap_id,))
            return cursor.fetchone()
        finally:
            cursor.close()
    
    def kitap_ara(self, arama_terimi: str, limit: int = 100) -> List[Dict]:
        """Kitap ara"""
        cursor = self.get_cursor()
        try:
            arama = f"%{arama_terimi}%"
            cursor.execute("""
                SELECT k.*, 
                       y.ad as yazar_ad, y.soyad as yazar_soyad,
                       yv.yayinevi_adi,
                       kat.kategori_adi
                FROM kitaplar k
                LEFT JOIN yazarlar y ON k.yazar_id = y.id
                LEFT JOIN yayinevleri yv ON k.yayinevi_id = yv.id
                LEFT JOIN kategoriler kat ON k.kategori_id = kat.id
                WHERE k.baslik LIKE %s 
                   OR k.isbn LIKE %s 
                   OR y.ad LIKE %s 
                   OR y.soyad LIKE %s
                   OR kat.kategori_adi LIKE %s
                   OR MATCH(k.baslik, k.pdf_icerik) AGAINST(%s IN BOOLEAN MODE)
                ORDER BY k.baslik
                LIMIT %s
            """, (arama, arama, arama, arama, arama, arama_terimi, limit))
            return cursor.fetchall()
        finally:
            cursor.close()
    
    def tum_kitaplar(self, limit: int = 1000) -> List[Dict]:
        """Tüm kitapları getir"""
        cursor = self.get_cursor()
        try:
            cursor.execute("""
                SELECT k.*, 
                       y.ad as yazar_ad, y.soyad as yazar_soyad,
                       yv.yayinevi_adi,
                       kat.kategori_adi
                FROM kitaplar k
                LEFT JOIN yazarlar y ON k.yazar_id = y.id
                LEFT JOIN yayinevleri yv ON k.yayinevi_id = yv.id
                LEFT JOIN kategoriler kat ON k.kategori_id = kat.id
                ORDER BY k.baslik
                LIMIT %s
            """, (limit,))
            return cursor.fetchall()
        finally:
            cursor.close()
    
    # ========== KULLANICI İŞLEMLERİ ==========
    
    def kullanici_ekle(self, kullanici_data: Dict) -> int:
        """Yeni kullanıcı ekle"""
        cursor = self.get_cursor()
        try:
            cursor.execute("""
                INSERT INTO kullanicilar (
                    tc_kimlik, ad, soyad, telefon, email, adres,
                    dogum_tarihi, uye_tipi_id, notlar
                ) VALUES (%s, %s, %s, %s, %s, %s, %s, %s, %s)
            """, (
                kullanici_data.get('tc_kimlik'),
                kullanici_data.get('ad'),
                kullanici_data.get('soyad'),
                kullanici_data.get('telefon'),
                kullanici_data.get('email'),
                kullanici_data.get('adres'),
                kullanici_data.get('dogum_tarihi'),
                kullanici_data.get('uye_tipi_id', 1),
                kullanici_data.get('notlar')
            ))
            kullanici_id = cursor.lastrowid
            self.connection.commit()
            return kullanici_id
        except Error as e:
            self.connection.rollback()
            raise e
        finally:
            cursor.close()
    
    def kullanici_guncelle(self, kullanici_id: int, kullanici_data: Dict):
        """Kullanıcı bilgilerini güncelle"""
        cursor = self.get_cursor()
        try:
            cursor.execute("""
                UPDATE kullanicilar SET
                    tc_kimlik=%s, ad=%s, soyad=%s, telefon=%s, email=%s,
                    adres=%s, dogum_tarihi=%s, uye_tipi_id=%s, aktif=%s, notlar=%s
                WHERE id=%s
            """, (
                kullanici_data.get('tc_kimlik'),
                kullanici_data.get('ad'),
                kullanici_data.get('soyad'),
                kullanici_data.get('telefon'),
                kullanici_data.get('email'),
                kullanici_data.get('adres'),
                kullanici_data.get('dogum_tarihi'),
                kullanici_data.get('uye_tipi_id'),
                kullanici_data.get('aktif', 1),
                kullanici_data.get('notlar'),
                kullanici_id
            ))
            self.connection.commit()
        except Error as e:
            self.connection.rollback()
            raise e
        finally:
            cursor.close()
    
    def kullanici_getir(self, kullanici_id: int) -> Optional[Dict]:
        """Kullanıcı bilgilerini getir"""
        cursor = self.get_cursor()
        try:
            cursor.execute("""
                SELECT k.*, ut.tip_adi, ut.max_odunc_kitap, ut.odunc_sure_gun
                FROM kullanicilar k
                LEFT JOIN uye_tipleri ut ON k.uye_tipi_id = ut.id
                WHERE k.id=%s
            """, (kullanici_id,))
            return cursor.fetchone()
        finally:
            cursor.close()
    
    def tum_kullanicilar(self) -> List[Dict]:
        """Tüm kullanıcıları getir"""
        cursor = self.get_cursor()
        try:
            cursor.execute("""
                SELECT k.*, ut.tip_adi
                FROM kullanicilar k
                LEFT JOIN uye_tipleri ut ON k.uye_tipi_id = ut.id
                WHERE k.aktif=1
                ORDER BY k.ad, k.soyad
            """)
            return cursor.fetchall()
        finally:
            cursor.close()
    
    # ========== ÖDÜNÇ VERME İŞLEMLERİ ==========
    
    def odunc_ver(self, kitap_id: int, kullanici_id: int, gun_sayisi: int = None) -> int:
        """Kitap ödünç ver"""
        cursor = self.get_cursor()
        try:
            # Kullanıcı bilgilerini al
            kullanici = self.kullanici_getir(kullanici_id)
            if not kullanici:
                raise ValueError("Kullanıcı bulunamadı")
            
            # Üye tipine göre gün sayısını belirle
            if gun_sayisi is None:
                gun_sayisi = kullanici.get('odunc_sure_gun', 14)
            
            # Kitap durumunu kontrol et
            kitap = self.kitap_getir(kitap_id)
            if not kitap:
                raise ValueError("Kitap bulunamadı")
            if kitap['durum'] != 'Mevcut':
                raise ValueError(f"Kitap şu anda {kitap['durum']} durumunda")
            
            son_iade_tarihi = (datetime.now() + timedelta(days=gun_sayisi)).date()
            
            cursor.execute("""
                INSERT INTO odunc_verme (kitap_id, kullanici_id, son_iade_tarihi)
                VALUES (%s, %s, %s)
            """, (kitap_id, kullanici_id, son_iade_tarihi))
            
            # Kitap durumunu güncelle
            cursor.execute("UPDATE kitaplar SET durum='Ödünç' WHERE id=%s", (kitap_id,))
            
            odunc_id = cursor.lastrowid
            self.connection.commit()
            return odunc_id
        except Error as e:
            self.connection.rollback()
            raise e
        finally:
            cursor.close()
    
    def iade_al(self, odunc_id: int, notlar: str = None):
        """Kitap iade al"""
        cursor = self.get_cursor()
        try:
            # Ödünç kaydını al
            cursor.execute("SELECT * FROM odunc_verme WHERE id=%s", (odunc_id,))
            odunc = cursor.fetchone()
            
            if not odunc:
                raise ValueError("Ödünç kaydı bulunamadı")
            
            iade_tarihi = datetime.now()
            son_iade_tarihi = odunc['son_iade_tarihi']
            
            # Gecikme kontrolü
            durum = 'İade Edildi'
            if iade_tarihi.date() > son_iade_tarihi:
                durum = 'Gecikmiş'
                # Ceza hesapla
                gecikme_gunu = (iade_tarihi.date() - son_iade_tarihi).days
                kullanici = self.kullanici_getir(odunc['kullanici_id'])
                # Ceza hesaplama burada yapılabilir
            
            cursor.execute("""
                UPDATE odunc_verme 
                SET iade_tarihi=%s, durum=%s, iade_notlari=%s
                WHERE id=%s
            """, (iade_tarihi, durum, notlar, odunc_id))
            
            # Kitap durumunu güncelle
            cursor.execute("UPDATE kitaplar SET durum='Mevcut' WHERE id=%s", (odunc['kitap_id'],))
            
            self.connection.commit()
        except Error as e:
            self.connection.rollback()
            raise e
        finally:
            cursor.close()
    
    def aktif_odunc_listesi(self) -> List[Dict]:
        """Aktif ödünç listesini getir"""
        cursor = self.get_cursor()
        try:
            cursor.execute("""
                SELECT o.*, 
                       k.baslik, k.isbn,
                       CONCAT(u.ad, ' ', u.soyad) as kullanici_adi, u.tc_kimlik
                FROM odunc_verme o
                JOIN kitaplar k ON o.kitap_id = k.id
                JOIN kullanicilar u ON o.kullanici_id = u.id
                WHERE o.durum = 'Ödünç'
                ORDER BY o.son_iade_tarihi
            """)
            return cursor.fetchall()
        finally:
            cursor.close()
    
    # ========== YARDIMCI METODLAR ==========
    
    def yazar_ekle(self, ad: str, soyad: str, **kwargs) -> int:
        """Yazar ekle"""
        cursor = self.get_cursor()
        try:
            cursor.execute("""
                INSERT INTO yazarlar (ad, soyad, dogum_tarihi, ulke, biyografi)
                VALUES (%s, %s, %s, %s, %s)
            """, (ad, soyad, kwargs.get('dogum_tarihi'), kwargs.get('ulke'), kwargs.get('biyografi')))
            yazar_id = cursor.lastrowid
            self.connection.commit()
            return yazar_id
        except Error as e:
            self.connection.rollback()
            raise e
        finally:
            cursor.close()
    
    def yayinevi_ekle(self, yayinevi_adi: str, **kwargs) -> int:
        """Yayınevi ekle"""
        cursor = self.get_cursor()
        try:
            cursor.execute("""
                INSERT INTO yayinevleri (yayinevi_adi, adres, telefon, email, website)
                VALUES (%s, %s, %s, %s, %s)
            """, (yayinevi_adi, kwargs.get('adres'), kwargs.get('telefon'), 
                  kwargs.get('email'), kwargs.get('website')))
            yayinevi_id = cursor.lastrowid
            self.connection.commit()
            return yayinevi_id
        except Error as e:
            self.connection.rollback()
            raise e
        finally:
            cursor.close()
    
    def kategori_ekle(self, kategori_adi: str, aciklama: str = None) -> int:
        """Kategori ekle"""
        cursor = self.get_cursor()
        try:
            cursor.execute("""
                INSERT INTO kategoriler (kategori_adi, aciklama)
                VALUES (%s, %s)
            """, (kategori_adi, aciklama))
            kategori_id = cursor.lastrowid
            self.connection.commit()
            return kategori_id
        except Error as e:
            self.connection.rollback()
            raise e
        finally:
            cursor.close()
    
    def tum_kategoriler(self) -> List[Dict]:
        """Tüm kategorileri getir"""
        cursor = self.get_cursor()
        try:
            cursor.execute("SELECT * FROM kategoriler ORDER BY kategori_adi")
            return cursor.fetchall()
        finally:
            cursor.close()
    
    def tum_yazarlar(self) -> List[Dict]:
        """Tüm yazarları getir"""
        cursor = self.get_cursor()
        try:
            cursor.execute("SELECT * FROM yazarlar ORDER BY ad, soyad")
            return cursor.fetchall()
        finally:
            cursor.close()
    
    def tum_yayinevleri(self) -> List[Dict]:
        """Tüm yayınevlerini getir"""
        cursor = self.get_cursor()
        try:
            cursor.execute("SELECT * FROM yayinevleri ORDER BY yayinevi_adi")
            return cursor.fetchall()
        finally:
            cursor.close()
    
    def tum_uye_tipleri(self) -> List[Dict]:
        """Tüm üye tiplerini getir"""
        cursor = self.get_cursor()
        try:
            cursor.execute("SELECT * FROM uye_tipleri ORDER BY tip_adi")
            return cursor.fetchall()
        finally:
            cursor.close()
    
    def close(self):
        """Bağlantıyı kapat"""
        if self.connection and self.connection.is_connected():
            self.connection.close()
            print("MySQL bağlantısı kapatıldı.")
