using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public partial class KitapYonetimForm : Form
    {
        private TextBox txtISBN = null!, txtBaslik = null!, txtYazar = null!, txtYayinYili = null!, txtYayinevi = null!, txtKategori = null!, txtStokAdedi = null!;
        private Button btnKaydet = null!, btnTemizle = null!;
        private int kitapId = 0;

        public KitapYonetimForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "📖 Kitap Yönetimi";
            this.Size = new System.Drawing.Size(550, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = ModernStyleHelper.BackgroundColor;

            // Başlık paneli
            Panel headerPanel = new Panel();
            headerPanel.Size = new System.Drawing.Size(550, 60);
            headerPanel.Location = new System.Drawing.Point(0, 0);
            headerPanel.BackColor = ModernStyleHelper.PrimaryColor;
            this.Controls.Add(headerPanel);

            Label headerLabel = new Label();
            headerLabel.Text = "📖 Kitap Bilgileri";
            headerLabel.Font = ModernStyleHelper.HeadingFont;
            headerLabel.ForeColor = Color.White;
            headerLabel.AutoSize = true;
            headerLabel.Location = new System.Drawing.Point(20, 18);
            headerPanel.Controls.Add(headerLabel);

            int yPos = 90;
            int labelWidth = 130;
            int textBoxWidth = 350;
            int spacing = 40;

            // ISBN
            Label lblISBN = new Label();
            lblISBN.Text = "ISBN:";
            lblISBN.Location = new System.Drawing.Point(30, yPos);
            lblISBN.Size = new System.Drawing.Size(labelWidth, 25);
            lblISBN.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblISBN, true);
            this.Controls.Add(lblISBN);

            txtISBN = new TextBox();
            txtISBN.Location = new System.Drawing.Point(170, yPos);
            txtISBN.Size = new System.Drawing.Size(textBoxWidth, 30);
            ModernStyleHelper.ApplyModernTextBoxStyle(txtISBN);
            this.Controls.Add(txtISBN);
            yPos += spacing;

            // Başlık
            Label lblBaslik = new Label();
            lblBaslik.Text = "Başlık:";
            lblBaslik.Location = new System.Drawing.Point(30, yPos);
            lblBaslik.Size = new System.Drawing.Size(labelWidth, 25);
            lblBaslik.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblBaslik, true);
            this.Controls.Add(lblBaslik);

            txtBaslik = new TextBox();
            txtBaslik.Location = new System.Drawing.Point(170, yPos);
            txtBaslik.Size = new System.Drawing.Size(textBoxWidth, 30);
            ModernStyleHelper.ApplyModernTextBoxStyle(txtBaslik);
            this.Controls.Add(txtBaslik);
            yPos += spacing;

            // Yazar
            Label lblYazar = new Label();
            lblYazar.Text = "Yazar:";
            lblYazar.Location = new System.Drawing.Point(30, yPos);
            lblYazar.Size = new System.Drawing.Size(labelWidth, 25);
            lblYazar.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblYazar, true);
            this.Controls.Add(lblYazar);

            txtYazar = new TextBox();
            txtYazar.Location = new System.Drawing.Point(170, yPos);
            txtYazar.Size = new System.Drawing.Size(textBoxWidth, 30);
            ModernStyleHelper.ApplyModernTextBoxStyle(txtYazar);
            this.Controls.Add(txtYazar);
            yPos += spacing;

            // Yayın Yılı
            Label lblYayinYili = new Label();
            lblYayinYili.Text = "Yayın Yılı:";
            lblYayinYili.Location = new System.Drawing.Point(30, yPos);
            lblYayinYili.Size = new System.Drawing.Size(labelWidth, 25);
            lblYayinYili.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblYayinYili, true);
            this.Controls.Add(lblYayinYili);

            txtYayinYili = new TextBox();
            txtYayinYili.Location = new System.Drawing.Point(170, yPos);
            txtYayinYili.Size = new System.Drawing.Size(textBoxWidth, 30);
            ModernStyleHelper.ApplyModernTextBoxStyle(txtYayinYili);
            this.Controls.Add(txtYayinYili);
            yPos += spacing;

            // Yayınevi
            Label lblYayinevi = new Label();
            lblYayinevi.Text = "Yayınevi:";
            lblYayinevi.Location = new System.Drawing.Point(30, yPos);
            lblYayinevi.Size = new System.Drawing.Size(labelWidth, 25);
            lblYayinevi.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblYayinevi, true);
            this.Controls.Add(lblYayinevi);

            txtYayinevi = new TextBox();
            txtYayinevi.Location = new System.Drawing.Point(170, yPos);
            txtYayinevi.Size = new System.Drawing.Size(textBoxWidth, 30);
            ModernStyleHelper.ApplyModernTextBoxStyle(txtYayinevi);
            this.Controls.Add(txtYayinevi);
            yPos += spacing;

            // Kategori
            Label lblKategori = new Label();
            lblKategori.Text = "Kategori:";
            lblKategori.Location = new System.Drawing.Point(30, yPos);
            lblKategori.Size = new System.Drawing.Size(labelWidth, 25);
            lblKategori.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblKategori, true);
            this.Controls.Add(lblKategori);

            txtKategori = new TextBox();
            txtKategori.Location = new System.Drawing.Point(170, yPos);
            txtKategori.Size = new System.Drawing.Size(textBoxWidth, 30);
            ModernStyleHelper.ApplyModernTextBoxStyle(txtKategori);
            this.Controls.Add(txtKategori);
            yPos += spacing;

            // Stok Adedi
            Label lblStokAdedi = new Label();
            lblStokAdedi.Text = "Stok Adedi:";
            lblStokAdedi.Location = new System.Drawing.Point(30, yPos);
            lblStokAdedi.Size = new System.Drawing.Size(labelWidth, 25);
            lblStokAdedi.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblStokAdedi, true);
            this.Controls.Add(lblStokAdedi);

            txtStokAdedi = new TextBox();
            txtStokAdedi.Location = new System.Drawing.Point(170, yPos);
            txtStokAdedi.Size = new System.Drawing.Size(textBoxWidth, 30);
            ModernStyleHelper.ApplyModernTextBoxStyle(txtStokAdedi);
            this.Controls.Add(txtStokAdedi);
            yPos += 60;

            // Butonlar
            btnKaydet = new Button();
            btnKaydet.Text = "💾 Kaydet";
            btnKaydet.Location = new System.Drawing.Point(170, yPos);
            btnKaydet.Size = new System.Drawing.Size(140, 40);
            ModernStyleHelper.ApplyModernButtonStyle(btnKaydet, ModernStyleHelper.SuccessColor, true);
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);

            btnTemizle = new Button();
            btnTemizle.Text = "🔄 Temizle";
            btnTemizle.Location = new System.Drawing.Point(330, yPos);
            btnTemizle.Size = new System.Drawing.Size(140, 40);
            ModernStyleHelper.ApplyModernButtonStyle(btnTemizle, ModernStyleHelper.TextSecondary, false);
            btnTemizle.Click += BtnTemizle_Click;
            this.Controls.Add(btnTemizle);

            this.ResumeLayout(false);
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text) || string.IsNullOrWhiteSpace(txtYazar.Text))
            {
                MessageBox.Show("Başlık ve Yazar alanları zorunludur!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql;

                    if (kitapId == 0)
                    {
                        sql = @"INSERT INTO Kitaplar (ISBN, Baslik, Yazar, YayinYili, Yayinevi, Kategori, StokAdedi, Durum) 
                                VALUES (@ISBN, @Baslik, @Yazar, @YayinYili, @Yayinevi, @Kategori, @StokAdedi, 'Mevcut')";
                    }
                    else
                    {
                        sql = @"UPDATE Kitaplar SET ISBN=@ISBN, Baslik=@Baslik, Yazar=@Yazar, YayinYili=@YayinYili, 
                                Yayinevi=@Yayinevi, Kategori=@Kategori, StokAdedi=@StokAdedi WHERE Id=@Id";
                    }

                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ISBN", txtISBN.Text ?? "");
                        cmd.Parameters.AddWithValue("@Baslik", txtBaslik.Text);
                        cmd.Parameters.AddWithValue("@Yazar", txtYazar.Text);
                        cmd.Parameters.AddWithValue("@YayinYili", int.TryParse(txtYayinYili.Text, out int yil) ? yil : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Yayinevi", txtYayinevi.Text ?? "");
                        cmd.Parameters.AddWithValue("@Kategori", txtKategori.Text ?? "");
                        cmd.Parameters.AddWithValue("@StokAdedi", int.TryParse(txtStokAdedi.Text, out int stok) ? stok : 0);
                        if (kitapId > 0) cmd.Parameters.AddWithValue("@Id", kitapId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Kitap başarıyla kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnTemizle_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs? e)
        {
            txtISBN.Clear();
            txtBaslik.Clear();
            txtYazar.Clear();
            txtYayinYili.Clear();
            txtYayinevi.Clear();
            txtKategori.Clear();
            txtStokAdedi.Clear();
            kitapId = 0;
            btnKaydet.Text = "💾 Kaydet";
        }

        public void KitapYukle(int id, string isbn, string baslik, string yazar, int? yayinYili, string yayinevi, string kategori, int stokAdedi)
        {
            kitapId = id;
            txtISBN.Text = isbn;
            txtBaslik.Text = baslik;
            txtYazar.Text = yazar;
            txtYayinYili.Text = yayinYili?.ToString() ?? string.Empty;
            txtYayinevi.Text = yayinevi ?? string.Empty;
            txtKategori.Text = kategori ?? string.Empty;
            txtStokAdedi.Text = stokAdedi.ToString();
            btnKaydet.Text = "💾 Güncelle";
        }
    }
}

