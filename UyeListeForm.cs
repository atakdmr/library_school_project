using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public partial class UyeListeForm : Form
    {
        private DataGridView dgvUyeler = null!;
        private TextBox txtAra = null!;
        private Button btnAra = null!, btnYeni = null!, btnDuzenle = null!, btnSil = null!;

        public UyeListeForm()
        {
            InitializeComponent();
            UyeleriYukle();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "👥 Üye Listesi";
            this.Size = new System.Drawing.Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = ModernStyleHelper.BackgroundColor;

            // Başlık paneli
            Panel headerPanel = new Panel();
            headerPanel.Size = new System.Drawing.Size(1000, 70);
            headerPanel.Location = new System.Drawing.Point(0, 0);
            headerPanel.BackColor = ModernStyleHelper.SecondaryColor;
            this.Controls.Add(headerPanel);

            Label headerLabel = new Label();
            headerLabel.Text = "👥 Üye Listesi";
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
            btnYeni.Text = "➕ Yeni Üye";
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
            dgvUyeler = new DataGridView();
            dgvUyeler.Location = new System.Drawing.Point(20, 150);
            dgvUyeler.Size = new System.Drawing.Size(960, 420);
            ModernStyleHelper.ApplyModernDataGridViewStyle(dgvUyeler);
            this.Controls.Add(dgvUyeler);

            this.ResumeLayout(false);
        }

        private void UyeleriYukle(string arama = "")
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT Id, TCKimlik, Ad, Soyad, Telefon, Email, Adres, KayitTarihi, Durum FROM Uyeler WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(arama))
                    {
                        sql += " AND (Ad LIKE @Arama OR Soyad LIKE @Arama OR TCKimlik LIKE @Arama)";
                    }

                    sql += " ORDER BY Ad, Soyad";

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
                            dgvUyeler.DataSource = dt;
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
            UyeleriYukle(txtAra.Text);
        }

        private void BtnYeni_Click(object? sender, EventArgs e)
        {
            new UyeYonetimForm().ShowDialog();
            UyeleriYukle();
        }

        private void BtnDuzenle_Click(object? sender, EventArgs e)
        {
            if (dgvUyeler.SelectedRows.Count > 0)
            {
                var row = dgvUyeler.SelectedRows[0];
                var form = new UyeYonetimForm();
                form.UyeYukle(
                    Convert.ToInt32(row.Cells["Id"].Value),
                    row.Cells["TCKimlik"].Value?.ToString() ?? "",
                    row.Cells["Ad"].Value?.ToString() ?? "",
                    row.Cells["Soyad"].Value?.ToString() ?? "",
                    row.Cells["Telefon"].Value?.ToString() ?? "",
                    row.Cells["Email"].Value?.ToString() ?? "",
                    row.Cells["Adres"].Value?.ToString() ?? ""
                );
                form.ShowDialog();
                UyeleriYukle();
            }
            else
            {
                MessageBox.Show("Lütfen düzenlemek için bir üye seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (dgvUyeler.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bu üyeyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(dgvUyeler.SelectedRows[0].Cells["Id"].Value);
                        using (var conn = DatabaseHelper.GetConnection())
                        {
                            conn.Open();
                            using (var cmd = new SQLiteCommand("DELETE FROM Uyeler WHERE Id=@Id", conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        MessageBox.Show("Üye silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        UyeleriYukle();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir üye seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

