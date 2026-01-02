using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public partial class OduncListeForm : Form
    {
        private DataGridView dgvOduncListe = null!;
        private ComboBox cmbDurum = null!;

        public OduncListeForm()
        {
            InitializeComponent();
            OduncListesiYukle();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "📋 Ödünç Verme Listesi";
            this.Size = new System.Drawing.Size(1100, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = ModernStyleHelper.BackgroundColor;

            // Başlık paneli
            Panel headerPanel = new Panel();
            headerPanel.Size = new System.Drawing.Size(1100, 70);
            headerPanel.Location = new System.Drawing.Point(0, 0);
            headerPanel.BackColor = ModernStyleHelper.SuccessColor;
            this.Controls.Add(headerPanel);

            Label headerLabel = new Label();
            headerLabel.Text = "📋 Ödünç Verme Listesi";
            headerLabel.Font = ModernStyleHelper.HeadingFont;
            headerLabel.ForeColor = Color.White;
            headerLabel.AutoSize = true;
            headerLabel.Location = new System.Drawing.Point(20, 20);
            headerPanel.Controls.Add(headerLabel);

            // Filtre paneli
            Panel filterPanel = new Panel();
            filterPanel.Size = new System.Drawing.Size(1060, 60);
            filterPanel.Location = new System.Drawing.Point(20, 80);
            filterPanel.BackColor = ModernStyleHelper.CardColor;
            ModernStyleHelper.ApplyModernPanelStyle(filterPanel, true);
            this.Controls.Add(filterPanel);

            // Durum filtresi
            Label lblDurum = new Label();
            lblDurum.Text = "🔍 Durum:";
            lblDurum.Location = new System.Drawing.Point(15, 20);
            lblDurum.Size = new System.Drawing.Size(80, 25);
            lblDurum.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblDurum, true);
            filterPanel.Controls.Add(lblDurum);

            cmbDurum = new ComboBox();
            cmbDurum.Location = new System.Drawing.Point(105, 18);
            cmbDurum.Size = new System.Drawing.Size(200, 30);
            cmbDurum.Items.Add("Tümü");
            cmbDurum.Items.Add("Ödünç Alındı");
            cmbDurum.Items.Add("İade Edildi");
            cmbDurum.SelectedIndex = 0;
            ModernStyleHelper.ApplyModernComboBoxStyle(cmbDurum);
            cmbDurum.SelectedIndexChanged += CmbDurum_SelectedIndexChanged;
            filterPanel.Controls.Add(cmbDurum);

            // DataGridView
            dgvOduncListe = new DataGridView();
            dgvOduncListe.Location = new System.Drawing.Point(20, 150);
            dgvOduncListe.Size = new System.Drawing.Size(1060, 420);
            ModernStyleHelper.ApplyModernDataGridViewStyle(dgvOduncListe);
            this.Controls.Add(dgvOduncListe);

            this.ResumeLayout(false);
        }

        private void OduncListesiYukle(string durum = "")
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
                                   WHERE 1=1";

                    if (durum == "Ödünç Alındı")
                    {
                        sql += " AND o.Durum = 'OduncAlindi'";
                    }
                    else if (durum == "İade Edildi")
                    {
                        sql += " AND o.Durum = 'IadeEdildi'";
                    }

                    sql += " ORDER BY o.OduncAlmaTarihi DESC";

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

        private void CmbDurum_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string durum = cmbDurum.SelectedItem?.ToString() ?? "";
            if (durum == "Tümü") durum = "";
            OduncListesiYukle(durum);
        }
    }
}

