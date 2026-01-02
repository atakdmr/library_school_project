using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public partial class OduncVermeForm : Form
    {
        private ComboBox cmbUye = null!, cmbKitap = null!;
        private DateTimePicker dtpOduncAlmaTarihi = null!;
        private Button btnKaydet = null!, btnIadeEt = null!;
        private DataGridView dgvOduncListe = null!;
        private int seciliOduncId = 0;

        public OduncVermeForm()
        {
            InitializeComponent();
            UyeleriYukle();
            KitaplariYukle();
            OduncListesiYukle();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "🔄 Ödünç Verme/Geri Alma";
            this.Size = new System.Drawing.Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = ModernStyleHelper.BackgroundColor;

            // Başlık paneli
            Panel headerPanel = new Panel();
            headerPanel.Size = new System.Drawing.Size(900, 70);
            headerPanel.Location = new System.Drawing.Point(0, 0);
            headerPanel.BackColor = ModernStyleHelper.SuccessColor;
            this.Controls.Add(headerPanel);

            Label headerLabel = new Label();
            headerLabel.Text = "🔄 Ödünç Verme/Geri Alma";
            headerLabel.Font = ModernStyleHelper.HeadingFont;
            headerLabel.ForeColor = Color.White;
            headerLabel.AutoSize = true;
            headerLabel.Location = new System.Drawing.Point(20, 20);
            headerPanel.Controls.Add(headerLabel);

            // Form paneli
            Panel formPanel = new Panel();
            formPanel.Size = new System.Drawing.Size(860, 180);
            formPanel.Location = new System.Drawing.Point(20, 80);
            formPanel.BackColor = ModernStyleHelper.CardColor;
            ModernStyleHelper.ApplyModernPanelStyle(formPanel, true);
            this.Controls.Add(formPanel);

            int yPos = 20;

            // Üye seçimi
            Label lblUye = new Label();
            lblUye.Text = "👤 Üye:";
            lblUye.Location = new System.Drawing.Point(20, yPos);
            lblUye.Size = new System.Drawing.Size(120, 25);
            lblUye.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblUye, true);
            formPanel.Controls.Add(lblUye);

            cmbUye = new ComboBox();
            cmbUye.Location = new System.Drawing.Point(150, yPos);
            cmbUye.Size = new System.Drawing.Size(300, 30);
            ModernStyleHelper.ApplyModernComboBoxStyle(cmbUye);
            formPanel.Controls.Add(cmbUye);
            yPos += 45;

            // Kitap seçimi
            Label lblKitap = new Label();
            lblKitap.Text = "📖 Kitap:";
            lblKitap.Location = new System.Drawing.Point(20, yPos);
            lblKitap.Size = new System.Drawing.Size(120, 25);
            lblKitap.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblKitap, true);
            formPanel.Controls.Add(lblKitap);

            cmbKitap = new ComboBox();
            cmbKitap.Location = new System.Drawing.Point(150, yPos);
            cmbKitap.Size = new System.Drawing.Size(300, 30);
            ModernStyleHelper.ApplyModernComboBoxStyle(cmbKitap);
            formPanel.Controls.Add(cmbKitap);
            yPos += 45;

            // Ödünç alma tarihi
            Label lblTarih = new Label();
            lblTarih.Text = "📅 Ödünç Alma Tarihi:";
            lblTarih.Location = new System.Drawing.Point(20, yPos);
            lblTarih.Size = new System.Drawing.Size(120, 25);
            lblTarih.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblTarih, true);
            formPanel.Controls.Add(lblTarih);

            dtpOduncAlmaTarihi = new DateTimePicker();
            dtpOduncAlmaTarihi.Location = new System.Drawing.Point(150, yPos);
            dtpOduncAlmaTarihi.Size = new System.Drawing.Size(300, 30);
            dtpOduncAlmaTarihi.Value = DateTime.Now;
            ModernStyleHelper.ApplyModernDateTimePickerStyle(dtpOduncAlmaTarihi);
            formPanel.Controls.Add(dtpOduncAlmaTarihi);
            yPos = 270;

            // Butonlar
            btnKaydet = new Button();
            btnKaydet.Text = "📤 Ödünç Ver";
            btnKaydet.Location = new System.Drawing.Point(150, yPos);
            btnKaydet.Size = new System.Drawing.Size(150, 40);
            ModernStyleHelper.ApplyModernButtonStyle(btnKaydet, ModernStyleHelper.PrimaryColor, true);
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);

            btnIadeEt = new Button();
            btnIadeEt.Text = "📥 İade Et";
            btnIadeEt.Location = new System.Drawing.Point(320, yPos);
            btnIadeEt.Size = new System.Drawing.Size(150, 40);
            ModernStyleHelper.ApplyModernButtonStyle(btnIadeEt, ModernStyleHelper.SuccessColor, true);
            btnIadeEt.Click += BtnIadeEt_Click;
            this.Controls.Add(btnIadeEt);
            yPos += 60;

            // Ödünç listesi
            Label lblListe = new Label();
            lblListe.Text = "📋 Ödünç Verilen Kitaplar:";
            lblListe.Location = new System.Drawing.Point(20, yPos);
            lblListe.Size = new System.Drawing.Size(250, 25);
            ModernStyleHelper.ApplyModernLabelStyle(lblListe, true);
            this.Controls.Add(lblListe);
            yPos += 30;

            dgvOduncListe = new DataGridView();
            dgvOduncListe.Location = new System.Drawing.Point(20, yPos);
            dgvOduncListe.Size = new System.Drawing.Size(860, 280);
            ModernStyleHelper.ApplyModernDataGridViewStyle(dgvOduncListe);
            dgvOduncListe.SelectionChanged += DgvOduncListe_SelectionChanged;
            this.Controls.Add(dgvOduncListe);

            this.ResumeLayout(false);
        }

        private void UyeleriYukle()
        {
            try
            {
                cmbUye.Items.Clear();
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SQLiteCommand("SELECT Id, Ad, Soyad FROM Uyeler WHERE Durum='Aktif' ORDER BY Ad, Soyad", conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cmbUye.Items.Add(new { Id = reader.GetInt32(0), Ad = reader.GetString(1) + " " + reader.GetString(2) });
                            }
                        }
                    }
                }
                cmbUye.DisplayMember = "Ad";
                cmbUye.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KitaplariYukle()
        {
            try
            {
                cmbKitap.Items.Clear();
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SQLiteCommand("SELECT Id, Baslik, StokAdedi FROM Kitaplar WHERE Durum='Mevcut' AND StokAdedi > 0 ORDER BY Baslik", conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int stok = reader.GetInt32(2);
                                cmbKitap.Items.Add(new { Id = reader.GetInt32(0), Baslik = reader.GetString(1) + " (Stok: " + stok + ")" });
                            }
                        }
                    }
                }
                cmbKitap.DisplayMember = "Baslik";
                cmbKitap.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OduncListesiYukle()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT o.Id, u.Ad || ' ' || u.Soyad as UyeAdi, k.Baslik, o.OduncAlmaTarihi, o.IadeTarihi, o.Durum
                                   FROM OduncVerme o
                                   INNER JOIN Uyeler u ON o.UyeId = u.Id
                                   INNER JOIN Kitaplar k ON o.KitapId = k.Id
                                   WHERE o.Durum = 'OduncAlindi'
                                   ORDER BY o.OduncAlmaTarihi DESC";

                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        using (var adapter = new SQLiteDataAdapter(cmd))
                        {
                            var dt = new System.Data.DataTable();
                            adapter.Fill(dt);
                            dgvOduncListe.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvOduncListe_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvOduncListe.SelectedRows.Count > 0)
            {
                seciliOduncId = Convert.ToInt32(dgvOduncListe.SelectedRows[0].Cells["Id"].Value);
            }
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (cmbUye.SelectedItem == null || cmbKitap.SelectedItem == null)
            {
                MessageBox.Show("Lütfen üye ve kitap seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int uyeId = ((dynamic)cmbUye.SelectedItem).Id;
                int kitapId = ((dynamic)cmbKitap.SelectedItem).Id;

                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Stok kontrolü
                    using (var cmd = new SQLiteCommand("SELECT StokAdedi FROM Kitaplar WHERE Id=@Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", kitapId);
                        int stok = Convert.ToInt32(cmd.ExecuteScalar());
                        if (stok <= 0)
                        {
                            MessageBox.Show("Bu kitabın stokta yeterli adedi yok!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Ödünç verme kaydı
                    using (var cmd = new SQLiteCommand("INSERT INTO OduncVerme (UyeId, KitapId, OduncAlmaTarihi, Durum) VALUES (@UyeId, @KitapId, @Tarih, 'OduncAlindi')", conn))
                    {
                        cmd.Parameters.AddWithValue("@UyeId", uyeId);
                        cmd.Parameters.AddWithValue("@KitapId", kitapId);
                        cmd.Parameters.AddWithValue("@Tarih", dtpOduncAlmaTarihi.Value.ToString("yyyy-MM-dd"));
                        cmd.ExecuteNonQuery();
                    }

                    // Stok azaltma
                    using (var cmd = new SQLiteCommand("UPDATE Kitaplar SET StokAdedi = StokAdedi - 1 WHERE Id=@Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", kitapId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Kitap ödünç verildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KitaplariYukle();
                OduncListesiYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnIadeEt_Click(object? sender, EventArgs e)
        {
            if (seciliOduncId == 0)
            {
                MessageBox.Show("Lütfen iade edilecek bir kayıt seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Kitap ID'sini al
                    int kitapId = 0;
                    using (var cmd = new SQLiteCommand("SELECT KitapId FROM OduncVerme WHERE Id=@Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", seciliOduncId);
                        kitapId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // İade işlemi
                    using (var cmd = new SQLiteCommand("UPDATE OduncVerme SET IadeTarihi=@Tarih, Durum='IadeEdildi' WHERE Id=@Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Tarih", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@Id", seciliOduncId);
                        cmd.ExecuteNonQuery();
                    }

                    // Stok artırma
                    using (var cmd = new SQLiteCommand("UPDATE Kitaplar SET StokAdedi = StokAdedi + 1 WHERE Id=@Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", kitapId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Kitap iade edildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KitaplariYukle();
                OduncListesiYukle();
                seciliOduncId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

