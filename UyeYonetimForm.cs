using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public partial class UyeYonetimForm : Form
    {
        private TextBox txtTCKimlik = null!, txtAd = null!, txtSoyad = null!, txtTelefon = null!, txtEmail = null!, txtAdres = null!;
        private Button btnKaydet = null!, btnTemizle = null!;
        private int uyeId = 0;

        public UyeYonetimForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "👥 Üye Yönetimi";
            this.Size = new System.Drawing.Size(550, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = ModernStyleHelper.BackgroundColor;

            // Başlık paneli
            Panel headerPanel = new Panel();
            headerPanel.Size = new System.Drawing.Size(550, 60);
            headerPanel.Location = new System.Drawing.Point(0, 0);
            headerPanel.BackColor = ModernStyleHelper.SecondaryColor;
            this.Controls.Add(headerPanel);

            Label headerLabel = new Label();
            headerLabel.Text = "👥 Üye Bilgileri";
            headerLabel.Font = ModernStyleHelper.HeadingFont;
            headerLabel.ForeColor = Color.White;
            headerLabel.AutoSize = true;
            headerLabel.Location = new System.Drawing.Point(20, 18);
            headerPanel.Controls.Add(headerLabel);

            int yPos = 90;
            int labelWidth = 130;
            int textBoxWidth = 350;
            int spacing = 40;

            // TC Kimlik
            Label lblTCKimlik = new Label();
            lblTCKimlik.Text = "TC Kimlik:";
            lblTCKimlik.Location = new System.Drawing.Point(30, yPos);
            lblTCKimlik.Size = new System.Drawing.Size(labelWidth, 25);
            lblTCKimlik.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblTCKimlik, true);
            this.Controls.Add(lblTCKimlik);

            txtTCKimlik = new TextBox();
            txtTCKimlik.Location = new System.Drawing.Point(170, yPos);
            txtTCKimlik.Size = new System.Drawing.Size(textBoxWidth, 30);
            ModernStyleHelper.ApplyModernTextBoxStyle(txtTCKimlik);
            this.Controls.Add(txtTCKimlik);
            yPos += spacing;

            // Ad
            Label lblAd = new Label();
            lblAd.Text = "Ad:";
            lblAd.Location = new System.Drawing.Point(30, yPos);
            lblAd.Size = new System.Drawing.Size(labelWidth, 25);
            lblAd.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblAd, true);
            this.Controls.Add(lblAd);

            txtAd = new TextBox();
            txtAd.Location = new System.Drawing.Point(170, yPos);
            txtAd.Size = new System.Drawing.Size(textBoxWidth, 30);
            ModernStyleHelper.ApplyModernTextBoxStyle(txtAd);
            this.Controls.Add(txtAd);
            yPos += spacing;

            // Soyad
            Label lblSoyad = new Label();
            lblSoyad.Text = "Soyad:";
            lblSoyad.Location = new System.Drawing.Point(30, yPos);
            lblSoyad.Size = new System.Drawing.Size(labelWidth, 25);
            lblSoyad.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblSoyad, true);
            this.Controls.Add(lblSoyad);

            txtSoyad = new TextBox();
            txtSoyad.Location = new System.Drawing.Point(170, yPos);
            txtSoyad.Size = new System.Drawing.Size(textBoxWidth, 30);
            ModernStyleHelper.ApplyModernTextBoxStyle(txtSoyad);
            this.Controls.Add(txtSoyad);
            yPos += spacing;

            // Telefon
            Label lblTelefon = new Label();
            lblTelefon.Text = "Telefon:";
            lblTelefon.Location = new System.Drawing.Point(30, yPos);
            lblTelefon.Size = new System.Drawing.Size(labelWidth, 25);
            lblTelefon.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblTelefon, true);
            this.Controls.Add(lblTelefon);

            txtTelefon = new TextBox();
            txtTelefon.Location = new System.Drawing.Point(170, yPos);
            txtTelefon.Size = new System.Drawing.Size(textBoxWidth, 30);
            ModernStyleHelper.ApplyModernTextBoxStyle(txtTelefon);
            this.Controls.Add(txtTelefon);
            yPos += spacing;

            // Email
            Label lblEmail = new Label();
            lblEmail.Text = "Email:";
            lblEmail.Location = new System.Drawing.Point(30, yPos);
            lblEmail.Size = new System.Drawing.Size(labelWidth, 25);
            lblEmail.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblEmail, true);
            this.Controls.Add(lblEmail);

            txtEmail = new TextBox();
            txtEmail.Location = new System.Drawing.Point(170, yPos);
            txtEmail.Size = new System.Drawing.Size(textBoxWidth, 30);
            ModernStyleHelper.ApplyModernTextBoxStyle(txtEmail);
            this.Controls.Add(txtEmail);
            yPos += spacing;

            // Adres
            Label lblAdres = new Label();
            lblAdres.Text = "Adres:";
            lblAdres.Location = new System.Drawing.Point(30, yPos);
            lblAdres.Size = new System.Drawing.Size(labelWidth, 25);
            lblAdres.AutoSize = false;
            ModernStyleHelper.ApplyModernLabelStyle(lblAdres, true);
            this.Controls.Add(lblAdres);

            txtAdres = new TextBox();
            txtAdres.Location = new System.Drawing.Point(170, yPos);
            txtAdres.Size = new System.Drawing.Size(textBoxWidth, 60);
            txtAdres.Multiline = true;
            ModernStyleHelper.ApplyModernTextBoxStyle(txtAdres);
            this.Controls.Add(txtAdres);
            yPos += 90;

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
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve Soyad alanları zorunludur!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql;

                    if (uyeId == 0)
                    {
                        sql = @"INSERT INTO Uyeler (TCKimlik, Ad, Soyad, Telefon, Email, Adres, KayitTarihi, Durum) 
                                VALUES (@TCKimlik, @Ad, @Soyad, @Telefon, @Email, @Adres, @KayitTarihi, 'Aktif')";
                    }
                    else
                    {
                        sql = @"UPDATE Uyeler SET TCKimlik=@TCKimlik, Ad=@Ad, Soyad=@Soyad, Telefon=@Telefon, 
                                Email=@Email, Adres=@Adres WHERE Id=@Id";
                    }

                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TCKimlik", txtTCKimlik.Text ?? "");
                        cmd.Parameters.AddWithValue("@Ad", txtAd.Text);
                        cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text);
                        cmd.Parameters.AddWithValue("@Telefon", txtTelefon.Text ?? "");
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text ?? "");
                        cmd.Parameters.AddWithValue("@Adres", txtAdres.Text ?? "");
                        if (uyeId == 0)
                        {
                            cmd.Parameters.AddWithValue("@KayitTarihi", DateTime.Now.ToString("yyyy-MM-dd"));
                        }
                        if (uyeId > 0) cmd.Parameters.AddWithValue("@Id", uyeId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Üye başarıyla kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnTemizle_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs? e)
        {
            txtTCKimlik.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            txtAdres.Clear();
            uyeId = 0;
            btnKaydet.Text = "💾 Kaydet";
        }

        public void UyeYukle(int id, string tcKimlik, string ad, string soyad, string telefon, string email, string adres)
        {
            uyeId = id;
            txtTCKimlik.Text = tcKimlik;
            txtAd.Text = ad;
            txtSoyad.Text = soyad;
            txtTelefon.Text = telefon;
            txtEmail.Text = email;
            txtAdres.Text = adres;
            btnKaydet.Text = "💾 Güncelle";
        }
    }
}

