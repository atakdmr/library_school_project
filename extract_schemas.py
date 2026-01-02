"""
PDF dosyalarından şema bilgilerini çıkaran script
"""
import pdf_reader
import json

# PDF dosyalarını oku
pdfs = pdf_reader.klasordeki_pdf_tara('.')

# Şema ve gereksinim bilgilerini çıkar
schemas = {}
for pdf in pdfs:
    if pdf['basari']:
        metin = pdf['metin']
        dosya_adi = pdf['dosya_adi']
        schemas[dosya_adi] = metin[:5000]  # İlk 5000 karakteri al

# Sonuçları kaydet
with open('extracted_schemas.txt', 'w', encoding='utf-8') as f:
    for dosya, icerik in schemas.items():
        f.write(f"\n{'='*80}\n")
        f.write(f"DOSYA: {dosya}\n")
        f.write(f"{'='*80}\n")
        f.write(icerik)
        f.write("\n\n")

print("PDF içerikleri extracted_schemas.txt dosyasına kaydedildi.")

