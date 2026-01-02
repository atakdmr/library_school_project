using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public partial class KitapListeForm : Form
    {
        private DataGridView dgvKitaplar = null!;
        private TextBox txtAra = null!;
        private Button btnAra = null!, btnYeni = null!, btnDuzenle = null!, btnSil = null!;

        public KitapListeForm()
        {
            InitializeComponent();
            KitaplariYukle();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "📋 Kitap Listesi";
            this.Size = new System.Drawing.Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = ModernStyleHelper.BackgroundColor;

            // Başlık paneli
            Panel headerPanel = new Panel();
            headerPanel.Size = new System.Drawing.Size(1000, 70);
            headerPanel.Location = new System.Drawing.Point(0, 0);
            headerPanel.BackColor = ModernStyleHelper.PrimaryColor;
            this.Controls.Add(headerPanel);

            Label headerLabel = new Label();
            headerLabel.Text = "📋 Kitap Listesi";
            headerLabel.Font = ModernStyleHelper.HeadingFont;
            headerLabel.ForeColor = Color.White;
            headerLabel.AutoSize = true;
            headerLabel.Location = new System.Drawing.Point(20, 20);
            headerPanel.Controls.Add(headerLabel);

            // Arama paneli
            Panel searchPanel = new Panel();
            searchPanel.Size = new System.Drawing.Size(960, 60);
            searchPanel.Location = new System.Drawing.Point(20, 80);
            searchPanel.BackColor = ModernStyleHelper.CardColor;
            ModernStyleHelper.ApplyModernPanelStyle(searchPanel, true);
            this.Controls.Add(searchPanel);

            Label lblAra = new Label();
            lblAra.Text = "🔍 Ara:";
            lblAra.Location = new System.Drawing.Point(15, 20);
            lblAra.Size = new System.Drawing.Size(60, 25);
            lblAra.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblAra, true);
            searchPanel.Controls.Add(lblAra);

            txtAra = new TextBox();
            txtAra.Location = new System.Drawing.Point(85, 18);
            txtAra.Size = new System.Drawing.Size(250, 30);
            ModernStyleHelper.ApplyModernTextBoxStyle(txtAra);
            searchPanel.Controls.Add(txtAra);

            btnAra = new Button();
            btnAra.Text = "🔍 Ara";
            btnAra.Location = new System.Drawing.Point(350, 17);
            btnAra.Size = new System.Drawing.Size(100, 32);
            ModernStyleHelper.ApplyModernButtonStyle(btnAra, ModernStyleHelper.PrimaryColor, true);
            btnAra.Click += BtnAra_Click;
            searchPanel.Controls.Add(btnAra);

            btnYeni = new Button();
            btnYeni.Text = "➕ Yeni Kitap";
            btnYeni.Location = new System.Drawing.Point(650, 17);
            btnYeni.Size = new System.Drawing.Size(120, 32);
            ModernStyleHelper.ApplyModernButtonStyle(btnYeni, ModernStyleHelper.SuccessColor, true);
            btnYeni.Click += BtnYeni_Click;
            searchPanel.Controls.Add(btnYeni);

            btnDuzenle = new Button();
            btnDuzenle.Text = "✏️ Düzenle";
            btnDuzenle.Location = new System.Drawing.Point(780, 17);
            btnDuzenle.Size = new System.Drawing.Size(100, 32);
            ModernStyleHelper.ApplyModernButtonStyle(btnDuzenle, ModernStyleHelper.SecondaryColor, true);
            btnDuzenle.Click += BtnDuzenle_Click;
            searchPanel.Controls.Add(btnDuzenle);

            btnSil = new Button();
            btnSil.Text = "🗑️ Sil";
            btnSil.Location = new System.Drawing.Point(890, 17);
            btnSil.Size = new System.Drawing.Size(80, 32);
            ModernStyleHelper.ApplyModernButtonStyle(btnSil, ModernStyleHelper.DangerColor, true);
            btnSil.Click += BtnSil_Click;
            searchPanel.Controls.Add(btnSil);

            // DataGridView
            dgvKitaplar = new DataGridView();
            dgvKitaplar.Location = new System.Drawing.Point(20, 150);
            dgvKitaplar.Size = new System.Drawing.Size(960, 420);
            ModernStyleHelper.ApplyModernDataGridViewStyle(dgvKitaplar);
            this.Controls.Add(dgvKitaplar);

            this.ResumeLayout(false);
        }

        private void KitaplariYukle(string arama = "")
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT Id, ISBN, Baslik, Yazar, YayinYili, Yayinevi, Kategori, StokAdedi, Durum FROM Kitaplar WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(arama))
                    {
                        sql += " AND (Baslik LIKE @Arama OR Yazar LIKE @Arama OR ISBN LIKE @Arama)";
                    }

                    sql += " ORDER BY Baslik";

                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(arama))
                        {
                            cmd.Parameters.AddWithValue("@Arama", "%" + arama + "%");
                        }

                        using (var adapter = new SQLiteDataAdapter(cmd))
                        {
                            var dt = new System.Data.DataTable();
                            adapter.Fill(dt);
                            dgvKitaplar.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAra_Click(object? sender, EventArgs e)
        {
            KitaplariYukle(txtAra.Text);
        }

        private void BtnYeni_Click(object? sender, EventArgs e)
        {
            new KitapYonetimForm().ShowDialog();
            KitaplariYukle();
        }

        private void BtnDuzenle_Click(object? sender, EventArgs e)
        {
            if (dgvKitaplar.SelectedRows.Count > 0)
            {
                var row = dgvKitaplar.SelectedRows[0];
                var form = new KitapYonetimForm();
                form.KitapYukle(
                    Convert.ToInt32(row.Cells["Id"].Value),
                    row.Cells["ISBN"].Value?.ToString() ?? "",
                    row.Cells["Baslik"].Value?.ToString() ?? "",
                    row.Cells["Yazar"].Value?.ToString() ?? "",
                    row.Cells["YayinYili"].Value != DBNull.Value ? (int?)Convert.ToInt32(row.Cells["YayinYili"].Value) : null,
                    row.Cells["Yayinevi"].Value?.ToString() ?? "",
                    row.Cells["Kategori"].Value?.ToString() ?? "",
                    Convert.ToInt32(row.Cells["StokAdedi"].Value)
                );
                form.ShowDialog();
                KitaplariYukle();
            }
            else
            {
                MessageBox.Show("Lütfen düzenlemek için bir kitap seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (dgvKitaplar.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bu kitabı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(dgvKitaplar.SelectedRows[0].Cells["Id"].Value);
                        using (var conn = DatabaseHelper.GetConnection())
                        {
                            conn.Open();
                            using (var cmd = new SQLiteCommand("DELETE FROM Kitaplar WHERE Id=@Id", conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        MessageBox.Show("Kitap silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        KitaplariYukle();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir kitap seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

