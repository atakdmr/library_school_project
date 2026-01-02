"""
Kütüphane Otomasyon Sistemi - Ana Uygulama
Modern GUI ile kapsamlı kütüphane yönetim sistemi
"""
import customtkinter as ctk
from tkinter import messagebox, filedialog, ttk
from database import Database
from pdf_scanner import PDFScanner
import os
from datetime import datetime
from typing import List, Dict, Optional


# CustomTkinter tema ayarları
ctk.set_appearance_mode("light")
ctk.set_default_color_theme("blue")


class KutuphaneApp(ctk.CTk):
    def __init__(self):
        super().__init__()
        
        self.title("Kütüphane Otomasyon Sistemi")
        self.geometry("1400x900")
        self.minsize(1200, 700)
        
        # Veritabanı bağlantısı
        try:
            self.db = Database()
            self.pdf_scanner = PDFScanner(self.db)
        except Exception as e:
            messagebox.showerror("Hata", f"Veritabanı bağlantı hatası:\n{e}")
            self.destroy()
            return
        
        # Ana arayüzü oluştur
        self.olustur_arayuz()
        
        # Başlangıçta kitapları yükle
        self.kitaplari_yukle()
    
    def olustur_arayuz(self):
        """Ana arayüzü oluştur"""
        # Sol menü paneli
        self.sol_panel = ctk.CTkFrame(self, width=250)
        self.sol_panel.pack(side="left", fill="y", padx=10, pady=10)
        self.sol_panel.pack_propagate(False)
        
        # Logo/Başlık
        baslik = ctk.CTkLabel(
            self.sol_panel,
            text="📚 Kütüphane\nOtomasyon",
            font=ctk.CTkFont(size=24, weight="bold")
        )
        baslik.pack(pady=20)
        
        # Menü butonları
        menu_butonlari = [
            ("📖 Kitaplar", self.kitaplar_sayfasi),
            ("👥 Kullanıcılar", self.kullanicilar_sayfasi),
            ("📤 Ödünç Verme", self.odunc_verme_sayfasi),
            ("📥 İade İşlemleri", self.iade_sayfasi),
            ("🔍 Arama", self.arama_sayfasi),
            ("📊 Raporlar", self.raporlar_sayfasi),
            ("📄 PDF Tarama", self.pdf_tarama_sayfasi),
            ("⚙️ Ayarlar", self.ayarlar_sayfasi)
        ]
        
        for text, command in menu_butonlari:
            btn = ctk.CTkButton(
                self.sol_panel,
                text=text,
                command=command,
                height=40,
                font=ctk.CTkFont(size=14),
                anchor="w",
                fg_color="transparent",
                text_color=("gray10", "gray90"),
                hover_color=("gray70", "gray30")
            )
            btn.pack(fill="x", padx=10, pady=5)
        
        # Ana içerik alanı
        self.icerik_frame = ctk.CTkFrame(self)
        self.icerik_frame.pack(side="right", fill="both", expand=True, padx=10, pady=10)
        
        # Başlangıç sayfası
        self.kitaplar_sayfasi()
    
    def sayfa_temizle(self):
        """İçerik alanını temizle"""
        for widget in self.icerik_frame.winfo_children():
            widget.destroy()
    
    # ========== KİTAPLAR SAYFASI ==========
    
    def kitaplar_sayfasi(self):
        """Kitaplar yönetim sayfası"""
        self.sayfa_temizle()
        
        # Başlık ve butonlar
        ust_frame = ctk.CTkFrame(self.icerik_frame)
        ust_frame.pack(fill="x", padx=20, pady=20)
        
        baslik = ctk.CTkLabel(
            ust_frame,
            text="📖 Kitap Yönetimi",
            font=ctk.CTkFont(size=28, weight="bold")
        )
        baslik.pack(side="left")
        
        buton_frame = ctk.CTkFrame(ust_frame)
        buton_frame.pack(side="right")
        
        ctk.CTkButton(
            buton_frame,
            text="➕ Yeni Kitap Ekle",
            command=self.kitap_ekle_formu,
            width=150,
            height=35
        ).pack(side="left", padx=5)
        
        ctk.CTkButton(
            buton_frame,
            text="🔄 Yenile",
            command=self.kitaplari_yukle,
            width=100,
            height=35
        ).pack(side="left", padx=5)
        
        # Arama çubuğu
        arama_frame = ctk.CTkFrame(self.icerik_frame)
        arama_frame.pack(fill="x", padx=20, pady=10)
        
        ctk.CTkLabel(arama_frame, text="🔍 Ara:", font=ctk.CTkFont(size=14)).pack(side="left", padx=10)
        
        self.kitap_arama_entry = ctk.CTkEntry(arama_frame, width=400, height=35)
        self.kitap_arama_entry.pack(side="left", padx=10)
        self.kitap_arama_entry.bind("<KeyRelease>", lambda e: self.kitap_ara())
        
        ctk.CTkButton(
            arama_frame,
            text="Ara",
            command=self.kitap_ara,
            width=100,
            height=35
        ).pack(side="left", padx=5)
        
        # Kitap listesi
        liste_frame = ctk.CTkFrame(self.icerik_frame)
        liste_frame.pack(fill="both", expand=True, padx=20, pady=10)
        
        # Treeview için scrollbar
        scrollbar = ctk.CTkScrollbar(liste_frame)
        scrollbar.pack(side="right", fill="y")
        
        # Treeview (ttk kullanarak)
        self.kitap_tree = ttk.Treeview(
            liste_frame,
            columns=("ID", "ISBN", "Başlık", "Yazar", "Kategori", "Durum", "Yayın Yılı"),
            show="headings",
            yscrollcommand=scrollbar.set
        )
        
        scrollbar.configure(command=self.kitap_tree.yview)
        
        # Sütun başlıkları
        self.kitap_tree.heading("ID", text="ID")
        self.kitap_tree.heading("ISBN", text="ISBN")
        self.kitap_tree.heading("Başlık", text="Başlık")
        self.kitap_tree.heading("Yazar", text="Yazar")
        self.kitap_tree.heading("Kategori", text="Kategori")
        self.kitap_tree.heading("Durum", text="Durum")
        self.kitap_tree.heading("Yayın Yılı", text="Yayın Yılı")
        
        # Sütun genişlikleri
        self.kitap_tree.column("ID", width=50)
        self.kitap_tree.column("ISBN", width=120)
        self.kitap_tree.column("Başlık", width=300)
        self.kitap_tree.column("Yazar", width=200)
        self.kitap_tree.column("Kategori", width=150)
        self.kitap_tree.column("Durum", width=100)
        self.kitap_tree.column("Yayın Yılı", width=100)
        
        self.kitap_tree.pack(side="left", fill="both", expand=True)
        
        # Çift tıklama ile düzenleme
        self.kitap_tree.bind("<Double-1>", lambda e: self.kitap_duzenle())
        
        # Alt butonlar
        alt_buton_frame = ctk.CTkFrame(self.icerik_frame)
        alt_buton_frame.pack(fill="x", padx=20, pady=10)
        
        ctk.CTkButton(
            alt_buton_frame,
            text="✏️ Düzenle",
            command=self.kitap_duzenle,
            width=120
        ).pack(side="left", padx=5)
        
        ctk.CTkButton(
            alt_buton_frame,
            text="🗑️ Sil",
            command=self.kitap_sil,
            width=120,
            fg_color="red",
            hover_color="darkred"
        ).pack(side="left", padx=5)
        
        ctk.CTkButton(
            alt_buton_frame,
            text="👁️ Detay",
            command=self.kitap_detay,
            width=120
        ).pack(side="left", padx=5)
    
    def kitaplari_yukle(self):
        """Kitapları veritabanından yükle"""
        # Mevcut öğeleri temizle
        for item in self.kitap_tree.get_children():
            self.kitap_tree.delete(item)
        
        try:
            kitaplar = self.db.tum_kitaplar()
            for kitap in kitaplar:
                yazar = f"{kitap.get('yazar_ad', '')} {kitap.get('yazar_soyad', '')}".strip()
                if not yazar:
                    yazar = "-"
                
                self.kitap_tree.insert(
                    "",
                    "end",
                    values=(
                        kitap['id'],
                        kitap.get('isbn', '-'),
                        kitap['baslik'],
                        yazar,
                        kitap.get('kategori_adi', '-'),
                        kitap['durum'],
                        kitap.get('yayin_yili', '-')
                    )
                )
        except Exception as e:
            messagebox.showerror("Hata", f"Kitaplar yüklenirken hata oluştu:\n{e}")
    
    def kitap_ara(self):
        """Kitap ara"""
        arama_terimi = self.kitap_arama_entry.get().strip()
        
        # Mevcut öğeleri temizle
        for item in self.kitap_tree.get_children():
            self.kitap_tree.delete(item)
        
        if not arama_terimi:
            self.kitaplari_yukle()
            return
        
        try:
            kitaplar = self.db.kitap_ara(arama_terimi)
            for kitap in kitaplar:
                yazar = f"{kitap.get('yazar_ad', '')} {kitap.get('yazar_soyad', '')}".strip()
                if not yazar:
                    yazar = "-"
                
                self.kitap_tree.insert(
                    "",
                    "end",
                    values=(
                        kitap['id'],
                        kitap.get('isbn', '-'),
                        kitap['baslik'],
                        yazar,
                        kitap.get('kategori_adi', '-'),
                        kitap['durum'],
                        kitap.get('yayin_yili', '-')
                    )
                )
        except Exception as e:
            messagebox.showerror("Hata", f"Arama sırasında hata oluştu:\n{e}")
    
    def kitap_ekle_formu(self):
        """Yeni kitap ekleme formu"""
        self.kitap_form_penceresi(None)
    
    def kitap_duzenle(self):
        """Kitap düzenleme"""
        secili = self.kitap_tree.selection()
        if not secili:
            messagebox.showwarning("Uyarı", "Lütfen düzenlemek için bir kitap seçin.")
            return
        
        item = self.kitap_tree.item(secili[0])
        kitap_id = item['values'][0]
        self.kitap_form_penceresi(kitap_id)
    
    def kitap_form_penceresi(self, kitap_id: Optional[int]):
        """Kitap ekleme/düzenleme form penceresi"""
        pencere = ctk.CTkToplevel(self)
        pencere.title("Kitap Ekle/Düzenle" if kitap_id is None else "Kitap Düzenle")
        pencere.geometry("700x800")
        
        # Scrollable frame
        scroll_frame = ctk.CTkScrollableFrame(pencere)
        scroll_frame.pack(fill="both", expand=True, padx=20, pady=20)
        
        # Form alanları
        form_verileri = {}
        
        alanlar = [
            ("isbn", "ISBN", "text"),
            ("baslik", "Başlık *", "text"),
            ("alt_baslik", "Alt Başlık", "text"),
            ("yayin_yili", "Yayın Yılı", "number"),
            ("sayfa_sayisi", "Sayfa Sayısı", "number"),
            ("raf_no", "Raf No", "text"),
            ("stok_adedi", "Stok Adedi", "number"),
            ("fiyat", "Fiyat", "number"),
            ("aciklama", "Açıklama", "textbox")
        ]
        
        kitap_data = None
        if kitap_id:
            kitap_data = self.db.kitap_getir(kitap_id)
        
        for alan_adi, etiket, tip in alanlar:
            ctk.CTkLabel(scroll_frame, text=etiket, font=ctk.CTkFont(size=12, weight="bold")).pack(anchor="w", pady=(10, 5))
            
            if tip == "textbox":
                entry = ctk.CTkTextbox(scroll_frame, height=100)
                entry.pack(fill="x", pady=5)
                if kitap_data:
                    entry.insert("1.0", str(kitap_data.get(alan_adi, "") or ""))
            elif tip == "number":
                entry = ctk.CTkEntry(scroll_frame)
                entry.pack(fill="x", pady=5)
                if kitap_data:
                    entry.insert(0, str(kitap_data.get(alan_adi, "") or ""))
            else:
                entry = ctk.CTkEntry(scroll_frame)
                entry.pack(fill="x", pady=5)
                if kitap_data:
                    entry.insert(0, str(kitap_data.get(alan_adi, "") or ""))
            
            form_verileri[alan_adi] = entry
        
        # Yazar, Yayınevi, Kategori seçimi
        ctk.CTkLabel(scroll_frame, text="Yazar", font=ctk.CTkFont(size=12, weight="bold")).pack(anchor="w", pady=(10, 5))
        yazarlar = self.db.tum_yazarlar()
        yazar_options = ["-"] + [f"{y['ad']} {y['soyad']}" for y in yazarlar]
        yazar_combo = ctk.CTkComboBox(scroll_frame, values=yazar_options)
        yazar_combo.pack(fill="x", pady=5)
        form_verileri['yazar'] = yazar_combo
        
        ctk.CTkLabel(scroll_frame, text="Kategori", font=ctk.CTkFont(size=12, weight="bold")).pack(anchor="w", pady=(10, 5))
        kategoriler = self.db.tum_kategoriler()
        kategori_options = ["-"] + [k['kategori_adi'] for k in kategoriler]
        kategori_combo = ctk.CTkComboBox(scroll_frame, values=kategori_options)
        kategori_combo.pack(fill="x", pady=5)
        form_verileri['kategori'] = kategori_combo
        
        # Durum
        ctk.CTkLabel(scroll_frame, text="Durum", font=ctk.CTkFont(size=12, weight="bold")).pack(anchor="w", pady=(10, 5))
        durum_combo = ctk.CTkComboBox(scroll_frame, values=["Mevcut", "Ödünç", "Rezerve", "Bakımda", "Kayıp"])
        durum_combo.pack(fill="x", pady=5)
        if kitap_data:
            durum_combo.set(kitap_data.get('durum', 'Mevcut'))
        else:
            durum_combo.set("Mevcut")
        form_verileri['durum'] = durum_combo
        
        # Kaydet butonu
        def kaydet():
            try:
                kitap_data = {
                    'baslik': form_verileri['baslik'].get().strip(),
                    'isbn': form_verileri['isbn'].get().strip() or None,
                    'alt_baslik': form_verileri['alt_baslik'].get().strip() or None,
                    'yayin_yili': int(form_verileri['yayin_yili'].get()) if form_verileri['yayin_yili'].get() else None,
                    'sayfa_sayisi': int(form_verileri['sayfa_sayisi'].get()) if form_verileri['sayfa_sayisi'].get() else None,
                    'raf_no': form_verileri['raf_no'].get().strip() or None,
                    'stok_adedi': int(form_verileri['stok_adedi'].get()) if form_verileri['stok_adedi'].get() else 1,
                    'fiyat': float(form_verileri['fiyat'].get()) if form_verileri['fiyat'].get() else None,
                    'aciklama': form_verileri['aciklama'].get("1.0", "end-1c").strip() or None,
                    'durum': form_verileri['durum'].get()
                }
                
                # Yazar ID
                yazar_secim = form_verileri['yazar'].get()
                if yazar_secim and yazar_secim != "-":
                    yazar_ad, yazar_soyad = yazar_secim.split(" ", 1)
                    yazarlar = self.db.tum_yazarlar()
                    for y in yazarlar:
                        if y['ad'] == yazar_ad and y['soyad'] == yazar_soyad:
                            kitap_data['yazar_id'] = y['id']
                            break
                
                # Kategori ID
                kategori_secim = form_verileri['kategori'].get()
                if kategori_secim and kategori_secim != "-":
                    kategoriler = self.db.tum_kategoriler()
                    for k in kategoriler:
                        if k['kategori_adi'] == kategori_secim:
                            kitap_data['kategori_id'] = k['id']
                            break
                
                if not kitap_data['baslik']:
                    messagebox.showerror("Hata", "Başlık alanı zorunludur!")
                    return
                
                if kitap_id:
                    self.db.kitap_guncelle(kitap_id, kitap_data)
                    messagebox.showinfo("Başarılı", "Kitap güncellendi!")
                else:
                    self.db.kitap_ekle(kitap_data)
                    messagebox.showinfo("Başarılı", "Kitap eklendi!")
                
                self.kitaplari_yukle()
                pencere.destroy()
            except Exception as e:
                messagebox.showerror("Hata", f"Kayıt sırasında hata oluştu:\n{e}")
        
        ctk.CTkButton(
            scroll_frame,
            text="💾 Kaydet",
            command=kaydet,
            height=40,
            font=ctk.CTkFont(size=14, weight="bold")
        ).pack(pady=20)
    
    def kitap_sil(self):
        """Kitap sil"""
        secili = self.kitap_tree.selection()
        if not secili:
            messagebox.showwarning("Uyarı", "Lütfen silmek için bir kitap seçin.")
            return
        
        item = self.kitap_tree.item(secili[0])
        kitap_id = item['values'][0]
        kitap_baslik = item['values'][2]
        
        if messagebox.askyesno("Onay", f"'{kitap_baslik}' adlı kitabı silmek istediğinize emin misiniz?"):
            try:
                self.db.kitap_sil(kitap_id)
                messagebox.showinfo("Başarılı", "Kitap silindi!")
                self.kitaplari_yukle()
            except Exception as e:
                messagebox.showerror("Hata", f"Silme işlemi sırasında hata oluştu:\n{e}")
    
    def kitap_detay(self):
        """Kitap detaylarını göster"""
        secili = self.kitap_tree.selection()
        if not secili:
            messagebox.showwarning("Uyarı", "Lütfen detaylarını görmek için bir kitap seçin.")
            return
        
        item = self.kitap_tree.item(secili[0])
        kitap_id = item['values'][0]
        
        kitap = self.db.kitap_getir(kitap_id)
        if not kitap:
            messagebox.showerror("Hata", "Kitap bulunamadı!")
            return
        
        # Detay penceresi
        detay_pencere = ctk.CTkToplevel(self)
        detay_pencere.title(f"Kitap Detayları - {kitap['baslik']}")
        detay_pencere.geometry("600x700")
        
        scroll_frame = ctk.CTkScrollableFrame(detay_pencere)
        scroll_frame.pack(fill="both", expand=True, padx=20, pady=20)
        
        detay_bilgileri = [
            ("ID", kitap['id']),
            ("ISBN", kitap.get('isbn', '-')),
            ("Başlık", kitap['baslik']),
            ("Alt Başlık", kitap.get('alt_baslik', '-')),
            ("Yazar", f"{kitap.get('yazar_ad', '')} {kitap.get('yazar_soyad', '')}".strip() or '-'),
            ("Yayınevi", kitap.get('yayinevi_adi', '-')),
            ("Kategori", kitap.get('kategori_adi', '-')),
            ("Yayın Yılı", kitap.get('yayin_yili', '-')),
            ("Sayfa Sayısı", kitap.get('sayfa_sayisi', '-')),
            ("Durum", kitap['durum']),
            ("Raf No", kitap.get('raf_no', '-')),
            ("Stok", kitap.get('stok_adedi', '-')),
            ("Fiyat", f"{kitap.get('fiyat', 0):.2f} TL" if kitap.get('fiyat') else '-'),
            ("Açıklama", kitap.get('aciklama', '-'))
        ]
        
        for etiket, deger in detay_bilgileri:
            frame = ctk.CTkFrame(scroll_frame)
            frame.pack(fill="x", pady=5)
            
            ctk.CTkLabel(
                frame,
                text=f"{etiket}:",
                font=ctk.CTkFont(size=12, weight="bold"),
                width=150
            ).pack(side="left", padx=10)
            
            ctk.CTkLabel(
                frame,
                text=str(deger),
                font=ctk.CTkFont(size=12)
            ).pack(side="left", padx=10)
    
    # ========== DİĞER SAYFALAR (Kısaltılmış) ==========
    
    def kullanicilar_sayfasi(self):
        """Kullanıcılar yönetim sayfası"""
        self.sayfa_temizle()
        
        # Başlık ve butonlar
        ust_frame = ctk.CTkFrame(self.icerik_frame)
        ust_frame.pack(fill="x", padx=20, pady=20)
        
        baslik = ctk.CTkLabel(
            ust_frame,
            text="👥 Kullanıcı Yönetimi",
            font=ctk.CTkFont(size=28, weight="bold")
        )
        baslik.pack(side="left")
        
        buton_frame = ctk.CTkFrame(ust_frame)
        buton_frame.pack(side="right")
        
        ctk.CTkButton(
            buton_frame,
            text="➕ Yeni Kullanıcı",
            command=self.kullanici_ekle_formu,
            width=150,
            height=35
        ).pack(side="left", padx=5)
        
        ctk.CTkButton(
            buton_frame,
            text="🔄 Yenile",
            command=self.kullanicilari_yukle,
            width=100,
            height=35
        ).pack(side="left", padx=5)
        
        # Kullanıcı listesi
        liste_frame = ctk.CTkFrame(self.icerik_frame)
        liste_frame.pack(fill="both", expand=True, padx=20, pady=10)
        
        scrollbar = ctk.CTkScrollbar(liste_frame)
        scrollbar.pack(side="right", fill="y")
        
        self.kullanici_tree = ttk.Treeview(
            liste_frame,
            columns=("ID", "TC", "Ad", "Soyad", "Telefon", "Email", "Üye Tipi"),
            show="headings",
            yscrollcommand=scrollbar.set
        )
        
        scrollbar.configure(command=self.kullanici_tree.yview)
        
        self.kullanici_tree.heading("ID", text="ID")
        self.kullanici_tree.heading("TC", text="TC Kimlik")
        self.kullanici_tree.heading("Ad", text="Ad")
        self.kullanici_tree.heading("Soyad", text="Soyad")
        self.kullanici_tree.heading("Telefon", text="Telefon")
        self.kullanici_tree.heading("Email", text="Email")
        self.kullanici_tree.heading("Üye Tipi", text="Üye Tipi")
        
        self.kullanici_tree.column("ID", width=50)
        self.kullanici_tree.column("TC", width=100)
        self.kullanici_tree.column("Ad", width=150)
        self.kullanici_tree.column("Soyad", width=150)
        self.kullanici_tree.column("Telefon", width=120)
        self.kullanici_tree.column("Email", width=200)
        self.kullanici_tree.column("Üye Tipi", width=120)
        
        self.kullanici_tree.pack(side="left", fill="both", expand=True)
        self.kullanici_tree.bind("<Double-1>", lambda e: self.kullanici_duzenle())
        
        # Alt butonlar
        alt_buton_frame = ctk.CTkFrame(self.icerik_frame)
        alt_buton_frame.pack(fill="x", padx=20, pady=10)
        
        ctk.CTkButton(
            alt_buton_frame,
            text="✏️ Düzenle",
            command=self.kullanici_duzenle,
            width=120
        ).pack(side="left", padx=5)
        
        ctk.CTkButton(
            alt_buton_frame,
            text="🗑️ Sil",
            command=self.kullanici_sil,
            width=120,
            fg_color="red",
            hover_color="darkred"
        ).pack(side="left", padx=5)
        
        self.kullanicilari_yukle()
    
    def kullanicilari_yukle(self):
        """Kullanıcıları yükle"""
        for item in self.kullanici_tree.get_children():
            self.kullanici_tree.delete(item)
        
        try:
            kullanicilar = self.db.tum_kullanicilar()
            for kullanici in kullanicilar:
                self.kullanici_tree.insert(
                    "",
                    "end",
                    values=(
                        kullanici['id'],
                        kullanici.get('tc_kimlik', '-'),
                        kullanici['ad'],
                        kullanici['soyad'],
                        kullanici.get('telefon', '-'),
                        kullanici.get('email', '-'),
                        kullanici.get('tip_adi', '-')
                    )
                )
        except Exception as e:
            messagebox.showerror("Hata", f"Kullanıcılar yüklenirken hata oluştu:\n{e}")
    
    def kullanici_ekle_formu(self):
        """Yeni kullanıcı ekleme formu"""
        self.kullanici_form_penceresi(None)
    
    def kullanici_duzenle(self):
        """Kullanıcı düzenleme"""
        secili = self.kullanici_tree.selection()
        if not secili:
            messagebox.showwarning("Uyarı", "Lütfen düzenlemek için bir kullanıcı seçin.")
            return
        
        item = self.kullanici_tree.item(secili[0])
        kullanici_id = item['values'][0]
        self.kullanici_form_penceresi(kullanici_id)
    
    def kullanici_form_penceresi(self, kullanici_id: Optional[int]):
        """Kullanıcı ekleme/düzenleme formu"""
        pencere = ctk.CTkToplevel(self)
        pencere.title("Kullanıcı Ekle" if kullanici_id is None else "Kullanıcı Düzenle")
        pencere.geometry("600x700")
        
        scroll_frame = ctk.CTkScrollableFrame(pencere)
        scroll_frame.pack(fill="both", expand=True, padx=20, pady=20)
        
        form_verileri = {}
        kullanici_data = None
        if kullanici_id:
            kullanici_data = self.db.kullanici_getir(kullanici_id)
        
        alanlar = [
            ("tc_kimlik", "TC Kimlik No"),
            ("ad", "Ad *"),
            ("soyad", "Soyad *"),
            ("telefon", "Telefon"),
            ("email", "Email"),
            ("adres", "Adres"),
            ("dogum_tarihi", "Doğum Tarihi (YYYY-MM-DD)"),
            ("notlar", "Notlar")
        ]
        
        for alan_adi, etiket in alanlar:
            ctk.CTkLabel(scroll_frame, text=etiket, font=ctk.CTkFont(size=12, weight="bold")).pack(anchor="w", pady=(10, 5))
            
            if alan_adi == "notlar":
                entry = ctk.CTkTextbox(scroll_frame, height=100)
                entry.pack(fill="x", pady=5)
                if kullanici_data:
                    entry.insert("1.0", str(kullanici_data.get(alan_adi, "") or ""))
            else:
                entry = ctk.CTkEntry(scroll_frame)
                entry.pack(fill="x", pady=5)
                if kullanici_data:
                    entry.insert(0, str(kullanici_data.get(alan_adi, "") or ""))
            
            form_verileri[alan_adi] = entry
        
        # Üye tipi
        ctk.CTkLabel(scroll_frame, text="Üye Tipi", font=ctk.CTkFont(size=12, weight="bold")).pack(anchor="w", pady=(10, 5))
        uye_tipleri = self.db.tum_uye_tipleri()
        tip_options = ["-"] + [f"{t['id']} - {t['tip_adi']}" for t in uye_tipleri]
        
        uye_tipi_combo = ctk.CTkComboBox(scroll_frame, values=tip_options)
        uye_tipi_combo.pack(fill="x", pady=5)
        if kullanici_data:
            uye_tipi_combo.set(f"{kullanici_data.get('uye_tipi_id', 1)} - {kullanici_data.get('tip_adi', '')}")
        else:
            uye_tipi_combo.set("1 - Normal Üye")
        form_verileri['uye_tipi'] = uye_tipi_combo
        
        def kaydet():
            try:
                kullanici_data = {
                    'tc_kimlik': form_verileri['tc_kimlik'].get().strip() or None,
                    'ad': form_verileri['ad'].get().strip(),
                    'soyad': form_verileri['soyad'].get().strip(),
                    'telefon': form_verileri['telefon'].get().strip() or None,
                    'email': form_verileri['email'].get().strip() or None,
                    'adres': form_verileri['adres'].get().strip() or None,
                    'dogum_tarihi': form_verileri['dogum_tarihi'].get().strip() or None,
                    'notlar': form_verileri['notlar'].get("1.0", "end-1c").strip() or None
                }
                
                uye_tipi_secim = form_verileri['uye_tipi'].get()
                if uye_tipi_secim and uye_tipi_secim != "-":
                    kullanici_data['uye_tipi_id'] = int(uye_tipi_secim.split(" - ")[0])
                else:
                    kullanici_data['uye_tipi_id'] = 1
                
                if not kullanici_data['ad'] or not kullanici_data['soyad']:
                    messagebox.showerror("Hata", "Ad ve Soyad alanları zorunludur!")
                    return
                
                if kullanici_id:
                    self.db.kullanici_guncelle(kullanici_id, kullanici_data)
                    messagebox.showinfo("Başarılı", "Kullanıcı güncellendi!")
                else:
                    self.db.kullanici_ekle(kullanici_data)
                    messagebox.showinfo("Başarılı", "Kullanıcı eklendi!")
                
                self.kullanicilari_yukle()
                pencere.destroy()
            except Exception as e:
                messagebox.showerror("Hata", f"Kayıt sırasında hata oluştu:\n{e}")
        
        ctk.CTkButton(scroll_frame, text="💾 Kaydet", command=kaydet, height=40, font=ctk.CTkFont(size=14, weight="bold")).pack(pady=20)
    
    def kullanici_sil(self):
        """Kullanıcı sil"""
        secili = self.kullanici_tree.selection()
        if not secili:
            messagebox.showwarning("Uyarı", "Lütfen silmek için bir kullanıcı seçin.")
            return
        
        item = self.kullanici_tree.item(secili[0])
        kullanici_id = item['values'][0]
        kullanici_ad = f"{item['values'][2]} {item['values'][3]}"
        
        if messagebox.askyesno("Onay", f"'{kullanici_ad}' adlı kullanıcıyı silmek istediğinize emin misiniz?"):
            try:
                self.db.kullanici_sil(kullanici_id)
                messagebox.showinfo("Başarılı", "Kullanıcı silindi!")
                self.kullanicilari_yukle()
            except Exception as e:
                messagebox.showerror("Hata", f"Silme işlemi sırasında hata oluştu:\n{e}")
    
    def odunc_verme_sayfasi(self):
        """Ödünç verme sayfası"""
        self.sayfa_temizle()
        
        baslik = ctk.CTkLabel(
            self.icerik_frame,
            text="📤 Ödünç Verme İşlemleri",
            font=ctk.CTkFont(size=28, weight="bold")
        )
        baslik.pack(pady=20)
        
        # Form frame
        form_frame = ctk.CTkFrame(self.icerik_frame)
        form_frame.pack(pady=20, padx=20, fill="x")
        
        # Kitap seçimi
        ctk.CTkLabel(form_frame, text="Kitap ID veya ISBN:", font=ctk.CTkFont(size=14)).grid(row=0, column=0, padx=10, pady=10, sticky="w")
        self.odunc_kitap_entry = ctk.CTkEntry(form_frame, width=300)
        self.odunc_kitap_entry.grid(row=0, column=1, padx=10, pady=10)
        
        # Kullanıcı seçimi
        ctk.CTkLabel(form_frame, text="Kullanıcı ID veya TC:", font=ctk.CTkFont(size=14)).grid(row=1, column=0, padx=10, pady=10, sticky="w")
        self.odunc_kullanici_entry = ctk.CTkEntry(form_frame, width=300)
        self.odunc_kullanici_entry.grid(row=1, column=1, padx=10, pady=10)
        
        # Gün sayısı
        ctk.CTkLabel(form_frame, text="Ödünç Süresi (gün):", font=ctk.CTkFont(size=14)).grid(row=2, column=0, padx=10, pady=10, sticky="w")
        self.odunc_gun_entry = ctk.CTkEntry(form_frame, width=300)
        self.odunc_gun_entry.insert(0, "14")
        self.odunc_gun_entry.grid(row=2, column=1, padx=10, pady=10)
        
        def odunc_ver():
            try:
                kitap_arama = self.odunc_kitap_entry.get().strip()
                kullanici_arama = self.odunc_kullanici_entry.get().strip()
                gun_sayisi = int(self.odunc_gun_entry.get() or "14")
                
                # Kitap bul
                if kitap_arama.isdigit():
                    kitap = self.db.kitap_getir(int(kitap_arama))
                else:
                    kitaplar = self.db.kitap_ara(kitap_arama)
                    if not kitaplar:
                        messagebox.showerror("Hata", "Kitap bulunamadı!")
                        return
                    kitap = kitaplar[0]
                
                # Kullanıcı bul
                cursor = self.db.get_cursor()
                if kullanici_arama.isdigit():
                    kullanici = self.db.kullanici_getir(int(kullanici_arama))
                else:
                    cursor.execute("SELECT * FROM kullanicilar WHERE tc_kimlik=%s AND aktif=1", (kullanici_arama,))
                    kullanici = cursor.fetchone()
                cursor.close()
                
                if not kullanici:
                    messagebox.showerror("Hata", "Kullanıcı bulunamadı!")
                    return
                
                if kitap['durum'] != 'Mevcut':
                    messagebox.showerror("Hata", f"Kitap şu anda {kitap['durum']} durumunda!")
                    return
                
                self.db.odunc_ver(kitap['id'], kullanici['id'], gun_sayisi)
                messagebox.showinfo("Başarılı", f"Kitap '{kitap['baslik']}' kullanıcıya ödünç verildi!")
                
                # Formu temizle
                self.odunc_kitap_entry.delete(0, "end")
                self.odunc_kullanici_entry.delete(0, "end")
                self.odunc_gun_entry.delete(0, "end")
                self.odunc_gun_entry.insert(0, "14")
                
            except Exception as e:
                messagebox.showerror("Hata", f"Ödünç verme hatası:\n{e}")
        
        ctk.CTkButton(
            form_frame,
            text="✅ Ödünç Ver",
            command=odunc_ver,
            width=200,
            height=40,
            font=ctk.CTkFont(size=16, weight="bold")
        ).grid(row=3, column=0, columnspan=2, pady=20)
        
        # Aktif ödünçler listesi
        liste_baslik = ctk.CTkLabel(
            self.icerik_frame,
            text="Aktif Ödünçler",
            font=ctk.CTkFont(size=20, weight="bold")
        )
        liste_baslik.pack(pady=(30, 10))
        
        liste_frame = ctk.CTkFrame(self.icerik_frame)
        liste_frame.pack(fill="both", expand=True, padx=20, pady=10)
        
        scrollbar = ctk.CTkScrollbar(liste_frame)
        scrollbar.pack(side="right", fill="y")
        
        self.odunc_tree = ttk.Treeview(
            liste_frame,
            columns=("ID", "Kitap", "Kullanıcı", "Ödünç Tarihi", "Son İade Tarihi"),
            show="headings",
            yscrollcommand=scrollbar.set
        )
        
        scrollbar.configure(command=self.odunc_tree.yview)
        
        for col in ("ID", "Kitap", "Kullanıcı", "Ödünç Tarihi", "Son İade Tarihi"):
            self.odunc_tree.heading(col, text=col)
            self.odunc_tree.column(col, width=150)
        
        self.odunc_tree.pack(side="left", fill="both", expand=True)
        
        # Aktif ödünçleri yükle
        try:
            odunc_listesi = self.db.aktif_odunc_listesi()
            for odunc in odunc_listesi:
                self.odunc_tree.insert(
                    "",
                    "end",
                    values=(
                        odunc['id'],
                        odunc.get('baslik', '-'),
                        odunc.get('kullanici_adi', '-'),
                        str(odunc.get('odunc_tarihi', '-'))[:10],
                        str(odunc.get('son_iade_tarihi', '-'))
                    )
                )
        except Exception as e:
            messagebox.showerror("Hata", f"Ödünç listesi yüklenirken hata:\n{e}")
    
    def iade_sayfasi(self):
        """İade sayfası"""
        self.sayfa_temizle()
        
        baslik = ctk.CTkLabel(
            self.icerik_frame,
            text="📥 İade İşlemleri",
            font=ctk.CTkFont(size=28, weight="bold")
        )
        baslik.pack(pady=20)
        
        # İade formu
        form_frame = ctk.CTkFrame(self.icerik_frame)
        form_frame.pack(pady=20, padx=20, fill="x")
        
        ctk.CTkLabel(form_frame, text="Ödünç ID:", font=ctk.CTkFont(size=14)).grid(row=0, column=0, padx=10, pady=10, sticky="w")
        self.iade_odunc_id_entry = ctk.CTkEntry(form_frame, width=300)
        self.iade_odunc_id_entry.grid(row=0, column=1, padx=10, pady=10)
        
        ctk.CTkLabel(form_frame, text="Notlar:", font=ctk.CTkFont(size=14)).grid(row=1, column=0, padx=10, pady=10, sticky="w")
        self.iade_notlar_entry = ctk.CTkTextbox(form_frame, width=300, height=100)
        self.iade_notlar_entry.grid(row=1, column=1, padx=10, pady=10)
        
        def iade_al():
            try:
                odunc_id = int(self.iade_odunc_id_entry.get().strip())
                notlar = self.iade_notlar_entry.get("1.0", "end-1c").strip()
                
                self.db.iade_al(odunc_id, notlar)
                messagebox.showinfo("Başarılı", "Kitap iade alındı!")
                
                self.iade_odunc_id_entry.delete(0, "end")
                self.iade_notlar_entry.delete("1.0", "end")
                
                # Listeyi yenile
                self.odunc_verme_sayfasi()
                
            except ValueError:
                messagebox.showerror("Hata", "Lütfen geçerli bir ödünç ID girin!")
            except Exception as e:
                messagebox.showerror("Hata", f"İade işlemi hatası:\n{e}")
        
        ctk.CTkButton(
            form_frame,
            text="✅ İade Al",
            command=iade_al,
            width=200,
            height=40,
            font=ctk.CTkFont(size=16, weight="bold")
        ).grid(row=2, column=0, columnspan=2, pady=20)
    
    def arama_sayfasi(self):
        """Arama sayfası"""
        self.sayfa_temizle()
        ctk.CTkLabel(
            self.icerik_frame,
            text="🔍 Gelişmiş Arama",
            font=ctk.CTkFont(size=28, weight="bold")
        ).pack(pady=50)
        # TODO: Gelişmiş arama buraya eklenecek
    
    def raporlar_sayfasi(self):
        """Raporlar sayfası"""
        self.sayfa_temizle()
        ctk.CTkLabel(
            self.icerik_frame,
            text="📊 Raporlar",
            font=ctk.CTkFont(size=28, weight="bold")
        ).pack(pady=50)
        # TODO: Raporlar buraya eklenecek
    
    def pdf_tarama_sayfasi(self):
        """PDF tarama sayfası"""
        self.sayfa_temizle()
        
        baslik = ctk.CTkLabel(
            self.icerik_frame,
            text="📄 PDF Tarama ve İçerik Çıkarma",
            font=ctk.CTkFont(size=28, weight="bold")
        )
        baslik.pack(pady=20)
        
        # Klasör seçme
        klasor_frame = ctk.CTkFrame(self.icerik_frame)
        klasor_frame.pack(pady=20, padx=20, fill="x")
        
        self.pdf_klasor_yolu = ctk.CTkLabel(klasor_frame, text="Klasör seçilmedi")
        self.pdf_klasor_yolu.pack(side="left", padx=10)
        
        def klasor_sec():
            klasor = filedialog.askdirectory()
            if klasor:
                self.pdf_klasor_yolu.configure(text=klasor)
                self.secili_klasor = klasor
        
        ctk.CTkButton(
            klasor_frame,
            text="📁 Klasör Seç",
            command=klasor_sec,
            width=150
        ).pack(side="right", padx=10)
        
        # Tarama butonu
        def pdf_tara():
            if not hasattr(self, 'secili_klasor'):
                messagebox.showwarning("Uyarı", "Lütfen önce bir klasör seçin!")
                return
            
            try:
                sonuclar = self.pdf_scanner.klasoru_tara(self.secili_klasor)
                basarili = sum(1 for s in sonuclar if s['durum'] == 'Başarılı')
                messagebox.showinfo(
                    "Tarama Tamamlandı",
                    f"Toplam {len(sonuclar)} PDF dosyası tarandı.\n"
                    f"Başarılı: {basarili}\n"
                    f"Hata: {len(sonuclar) - basarili}"
                )
                self.kitaplari_yukle()
            except Exception as e:
                messagebox.showerror("Hata", f"PDF tarama hatası:\n{e}")
        
        ctk.CTkButton(
            self.icerik_frame,
            text="🔍 PDF'leri Tara",
            command=pdf_tara,
            width=200,
            height=40,
            font=ctk.CTkFont(size=16, weight="bold")
        ).pack(pady=20)
    
    def ayarlar_sayfasi(self):
        """Ayarlar sayfası"""
        self.sayfa_temizle()
        ctk.CTkLabel(
            self.icerik_frame,
            text="⚙️ Ayarlar",
            font=ctk.CTkFont(size=28, weight="bold")
        ).pack(pady=50)
        # TODO: Ayarlar buraya eklenecek
    
    def on_closing(self):
        """Uygulama kapanırken"""
        if hasattr(self, 'db'):
            self.db.close()
        self.destroy()


if __name__ == "__main__":
    app = KutuphaneApp()
    app.protocol("WM_DELETE_WINDOW", app.on_closing)
    app.mainloop()

