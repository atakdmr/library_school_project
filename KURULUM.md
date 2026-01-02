# Kurulum ve Başlatma Kılavuzu

## 1. MySQL Kurulumu ve Başlatma

### MySQL Kurulu Değilse:
1. MySQL Server'ı indirin ve kurun: https://dev.mysql.com/downloads/mysql/
2. Veya XAMPP/WAMP kullanabilirsiniz: https://www.apachefriends.org/

### MySQL'i Başlatma:

**Windows Services ile:**
1. `Win + R` tuşlarına basın
2. `services.msc` yazın ve Enter'a basın
3. "MySQL" servisini bulun
4. Sağ tıklayıp "Start" seçin

**XAMPP ile:**
1. XAMPP Control Panel'i açın
2. MySQL'in yanındaki "Start" butonuna tıklayın

**Komut satırı ile:**
```bash
net start MySQL
```

## 2. Veritabanı Ayarları

`config.env` dosyasını düzenleyin:
```
DB_HOST=localhost
DB_NAME=kutuphane_db
DB_USER=root
DB_PASSWORD=your_password
```

Eğer MySQL şifreniz yoksa, `DB_PASSWORD=` boş bırakabilirsiniz.

## 3. Uygulamayı Başlatma

### Yöntem 1: Python ile
```bash
python main.py
```

### Yöntem 2: Batch dosyası ile
```bash
baslat.bat
```

## Sorun Giderme

### "Can't connect to MySQL server" Hatası:
- MySQL sunucusunun çalıştığından emin olun
- MySQL'in 3306 portunda dinlediğini kontrol edin
- Firewall'ın MySQL'i engellemediğinden emin olun

### "Access denied" Hatası:
- MySQL kullanıcı adı ve şifresini kontrol edin
- `config.env` dosyasındaki bilgileri doğrulayın

### Diğer Hatalar:
- Python paketlerinin yüklü olduğundan emin olun: `pip install -r requirements.txt`
- Python sürümünün 3.8+ olduğunu kontrol edin

