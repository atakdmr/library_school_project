using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public class DatabaseHelper
    {
        private static string dbPath = Path.Combine(Application.StartupPath, "Kutuphane.db");
        private static string connectionString = $"Data Source={dbPath};Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        public static void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
            }

            using (var conn = GetConnection())
            {
                conn.Open();

                // Kitaplar tablosu
                string createKitaplar = @"
                    CREATE TABLE IF NOT EXISTS Kitaplar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ISBN TEXT UNIQUE,
                        Baslik TEXT NOT NULL,
                        Yazar TEXT NOT NULL,
                        YayinYili INTEGER,
                        Yayinevi TEXT,
                        Kategori TEXT,
                        StokAdedi INTEGER DEFAULT 0,
                        Durum TEXT DEFAULT 'Mevcut'
                    )";

                // Uyeler tablosu
                string createUyeler = @"
                    CREATE TABLE IF NOT EXISTS Uyeler (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        TCKimlik TEXT UNIQUE,
                        Ad TEXT NOT NULL,
                        Soyad TEXT NOT NULL,
                        Telefon TEXT,
                        Email TEXT,
                        Adres TEXT,
                        KayitTarihi TEXT,
                        Durum TEXT DEFAULT 'Aktif'
                    )";

                // OduncVerme tablosu
                string createOduncVerme = @"
                    CREATE TABLE IF NOT EXISTS OduncVerme (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UyeId INTEGER NOT NULL,
                        KitapId INTEGER NOT NULL,
                        OduncAlmaTarihi TEXT NOT NULL,
                        IadeTarihi TEXT,
                        Durum TEXT DEFAULT 'OduncAlindi',
                        FOREIGN KEY (UyeId) REFERENCES Uyeler(Id),
                        FOREIGN KEY (KitapId) REFERENCES Kitaplar(Id)
                    )";

                using (var cmd = new SQLiteCommand(createKitaplar, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SQLiteCommand(createUyeler, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SQLiteCommand(createOduncVerme, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

