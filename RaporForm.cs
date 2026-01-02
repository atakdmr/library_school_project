using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public partial class RaporForm : Form
    {
        private Label lblToplamKitap = null!, lblToplamUye = null!, lblOduncAlinan = null!, lblIadeEdilen = null!;
        private DataGridView dgvRapor = null!;

        public RaporForm()
        {
            InitializeComponent();
            RaporlariYukle();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "📊 Genel Rapor";
            this.Size = new System.Drawing.Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = ModernStyleHelper.BackgroundColor;

            // Başlık paneli
            Panel headerPanel = new Panel();
            headerPanel.Size = new System.Drawing.Size(900, 70);
            headerPanel.Location = new System.Drawing.Point(0, 0);
            headerPanel.BackColor = ModernStyleHelper.WarningColor;
            this.Controls.Add(headerPanel);

            Label headerLabel = new Label();
            headerLabel.Text = "📊 Genel Rapor";
            headerLabel.Font = ModernStyleHelper.HeadingFont;
            headerLabel.ForeColor = Color.White;
            headerLabel.AutoSize = true;
            headerLabel.Location = new System.Drawing.Point(20, 20);
            headerPanel.Controls.Add(headerLabel);

            int yPos = 90;

            // İstatistikler
            Panel istatistikPanel = new Panel();
            istatistikPanel.Location = new System.Drawing.Point(20, yPos);
            istatistikPanel.Size = new System.Drawing.Size(860, 120);
            ModernStyleHelper.ApplyModernPanelStyle(istatistikPanel, true);
            this.Controls.Add(istatistikPanel);

            lblToplamKitap = new Label();
            lblToplamKitap.Location = new System.Drawing.Point(30, 20);
            lblToplamKitap.Size = new System.Drawing.Size(300, 30);
            lblToplamKitap.Font = ModernStyleHelper.HeadingFont;
            lblToplamKitap.ForeColor = ModernStyleHelper.PrimaryColor;
            lblToplamKitap.BackColor = Color.Transparent;
            lblToplamKitap.AutoSize = false;
            istatistikPanel.Controls.Add(lblToplamKitap);

            lblToplamUye = new Label();
            lblToplamUye.Location = new System.Drawing.Point(30, 55);
            lblToplamUye.Size = new System.Drawing.Size(300, 30);
            lblToplamUye.Font = ModernStyleHelper.HeadingFont;
            lblToplamUye.ForeColor = ModernStyleHelper.SecondaryColor;
            lblToplamUye.BackColor = Color.Transparent;
            lblToplamUye.AutoSize = false;
            istatistikPanel.Controls.Add(lblToplamUye);

            lblOduncAlinan = new Label();
            lblOduncAlinan.Location = new System.Drawing.Point(450, 20);
            lblOduncAlinan.Size = new System.Drawing.Size(300, 30);
            lblOduncAlinan.Font = ModernStyleHelper.HeadingFont;
            lblOduncAlinan.ForeColor = ModernStyleHelper.SuccessColor;
            lblOduncAlinan.BackColor = Color.Transparent;
            lblOduncAlinan.AutoSize = false;
            istatistikPanel.Controls.Add(lblOduncAlinan);

            lblIadeEdilen = new Label();
            lblIadeEdilen.Location = new System.Drawing.Point(450, 55);
            lblIadeEdilen.Size = new System.Drawing.Size(300, 30);
            lblIadeEdilen.Font = ModernStyleHelper.HeadingFont;
            lblIadeEdilen.ForeColor = ModernStyleHelper.DangerColor;
            lblIadeEdilen.BackColor = Color.Transparent;
            lblIadeEdilen.AutoSize = false;
            istatistikPanel.Controls.Add(lblIadeEdilen);

            yPos += 140;

            // Detaylı rapor
            Label lblDetay = new Label();
            lblDetay.Text = "📈 En Çok Ödünç Verilen Kitaplar:";
            lblDetay.Location = new System.Drawing.Point(20, yPos);
            lblDetay.Size = new System.Drawing.Size(400, 30);
            ModernStyleHelper.ApplyModernLabelStyle(lblDetay, true);
            lblDetay.Font = ModernStyleHelper.HeadingFont;
            this.Controls.Add(lblDetay);
            yPos += 35;

            dgvRapor = new DataGridView();
            dgvRapor.Location = new System.Drawing.Point(20, yPos);
            dgvRapor.Size = new System.Drawing.Size(860, 380);
            ModernStyleHelper.ApplyModernDataGridViewStyle(dgvRapor);
            this.Controls.Add(dgvRapor);

            this.ResumeLayout(false);
        }

        private void RaporlariYukle()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Toplam kitap sayısı
                    using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Kitaplar", conn))
                    {
                        int toplamKitap = Convert.ToInt32(cmd.ExecuteScalar());
                        lblToplamKitap.Text = "📖 Toplam Kitap: " + toplamKitap;
                    }

                    // Toplam üye sayısı
                    using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Uyeler WHERE Durum='Aktif'", conn))
                    {
                        int toplamUye = Convert.ToInt32(cmd.ExecuteScalar());
                        lblToplamUye.Text = "👥 Toplam Üye: " + toplamUye;
                    }

                    // Ödünç alınan kitap sayısı
                    using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM OduncVerme WHERE Durum='OduncAlindi'", conn))
                    {
                        int oduncAlinan = Convert.ToInt32(cmd.ExecuteScalar());
                        lblOduncAlinan.Text = "📤 Ödünç Alınan: " + oduncAlinan;
                    }

                    // İade edilen kitap sayısı
                    using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM OduncVerme WHERE Durum='IadeEdildi'", conn))
                    {
                        int iadeEdilen = Convert.ToInt32(cmd.ExecuteScalar());
                        lblIadeEdilen.Text = "📥 İade Edilen: " + iadeEdilen;
                    }

                    // En çok ödünç verilen kitaplar
                    string sql = @"SELECT k.Baslik, k.Yazar, COUNT(o.Id) as OduncSayisi
                                   FROM Kitaplar k
                                   LEFT JOIN OduncVerme o ON k.Id = o.KitapId
                                   GROUP BY k.Id, k.Baslik, k.Yazar
                                   ORDER BY OduncSayisi DESC
                                   LIMIT 10";

                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        using (var adapter = new SQLiteDataAdapter(cmd))
                        {
                            var dt = new System.Data.DataTable();
                            adapter.Fill(dt);
                            dgvRapor.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

