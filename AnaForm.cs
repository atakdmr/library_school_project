using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
            DatabaseHelper.InitializeDatabase();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form özellikleri
            this.Text = "📚 Kütüphane Otomasyon Sistemi";
            this.Size = new System.Drawing.Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = ModernStyleHelper.BackgroundColor;

            // Modern menü çubuğu
            MenuStrip menuStrip = new MenuStrip();
            menuStrip.BackColor = ModernStyleHelper.PrimaryColor;
            menuStrip.ForeColor = Color.White;
            menuStrip.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            menuStrip.RenderMode = ToolStripRenderMode.Professional;
            menuStrip.Renderer = new ModernToolStripRenderer();

            // Kitaplar menüsü
            ToolStripMenuItem kitapMenu = new ToolStripMenuItem("📖 Kitaplar");
            ToolStripMenuItem kitapEkle = new ToolStripMenuItem("➕ Kitap Ekle", null, (s, e) => { new KitapYonetimForm().ShowDialog(); });
            ToolStripMenuItem kitapListe = new ToolStripMenuItem("📋 Kitap Listesi", null, (s, e) => { new KitapListeForm().ShowDialog(); });
            kitapMenu.DropDownItems.Add(kitapEkle);
            kitapMenu.DropDownItems.Add(kitapListe);

            // Üyeler menüsü
            ToolStripMenuItem uyeMenu = new ToolStripMenuItem("👥 Üyeler");
            ToolStripMenuItem uyeEkle = new ToolStripMenuItem("➕ Üye Ekle", null, (s, e) => { new UyeYonetimForm().ShowDialog(); });
            ToolStripMenuItem uyeListe = new ToolStripMenuItem("📋 Üye Listesi", null, (s, e) => { new UyeListeForm().ShowDialog(); });
            uyeMenu.DropDownItems.Add(uyeEkle);
            uyeMenu.DropDownItems.Add(uyeListe);

            // Ödünç Verme menüsü
            ToolStripMenuItem oduncMenu = new ToolStripMenuItem("🔄 Ödünç Verme");
            ToolStripMenuItem oduncVer = new ToolStripMenuItem("📤 Ödünç Ver", null, (s, e) => { new OduncVermeForm().ShowDialog(); });
            ToolStripMenuItem oduncListe = new ToolStripMenuItem("📋 Ödünç Listesi", null, (s, e) => { new OduncListeForm().ShowDialog(); });
            oduncMenu.DropDownItems.Add(oduncVer);
            oduncMenu.DropDownItems.Add(oduncListe);

            // Raporlar menüsü
            ToolStripMenuItem raporMenu = new ToolStripMenuItem("📊 Raporlar");
            ToolStripMenuItem genelRapor = new ToolStripMenuItem("📈 Genel Rapor", null, (s, e) => { new RaporForm().ShowDialog(); });
            raporMenu.DropDownItems.Add(genelRapor);

            // Çıkış menüsü
            ToolStripMenuItem cikisMenu = new ToolStripMenuItem("🚪 Çıkış", null, (s, e) => { Application.Exit(); });

            menuStrip.Items.Add(kitapMenu);
            menuStrip.Items.Add(uyeMenu);
            menuStrip.Items.Add(oduncMenu);
            menuStrip.Items.Add(raporMenu);
            menuStrip.Items.Add(cikisMenu);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // Modern başlık etiketi
            Label baslikLabel = new Label();
            baslikLabel.Text = "📚 Kütüphane Otomasyon Sistemi";
            baslikLabel.Font = ModernStyleHelper.TitleFont;
            baslikLabel.ForeColor = ModernStyleHelper.PrimaryColor;
            baslikLabel.AutoSize = true;
            baslikLabel.Location = new System.Drawing.Point(300, 120);
            this.Controls.Add(baslikLabel);

            // Alt başlık
            Label altBaslikLabel = new Label();
            altBaslikLabel.Text = "Hoş Geldiniz";
            altBaslikLabel.Font = ModernStyleHelper.BodyFont;
            altBaslikLabel.ForeColor = ModernStyleHelper.TextSecondary;
            altBaslikLabel.AutoSize = true;
            altBaslikLabel.Location = new System.Drawing.Point(420, 170);
            this.Controls.Add(altBaslikLabel);

            // Modern kart paneli
            Panel bilgiPanel = new Panel();
            bilgiPanel.Size = new System.Drawing.Size(700, 280);
            bilgiPanel.Location = new System.Drawing.Point(150, 220);
            ModernStyleHelper.ApplyModernPanelStyle(bilgiPanel, true);

            Label bilgiLabel = new Label();
            bilgiLabel.Text = "✨ Sistem Özellikleri\n\n" +
                             "📖 Kitap Yönetimi - Kitapları ekleyin, düzenleyin ve yönetin\n" +
                             "👥 Üye Yönetimi - Üye kayıtlarını takip edin\n" +
                             "🔄 Ödünç Verme/Geri Alma - Kitap ödünç işlemlerini yönetin\n" +
                             "📊 Raporlama - Detaylı istatistikler ve raporlar";
            bilgiLabel.Font = ModernStyleHelper.BodyFont;
            bilgiLabel.ForeColor = ModernStyleHelper.TextPrimary;
            bilgiLabel.BackColor = Color.Transparent;
            bilgiLabel.AutoSize = false;
            bilgiLabel.Size = new System.Drawing.Size(680, 260);
            bilgiLabel.Location = new System.Drawing.Point(20, 20);
            bilgiLabel.Padding = new Padding(10);
            bilgiPanel.Controls.Add(bilgiLabel);
            this.Controls.Add(bilgiPanel);

            // Hızlı erişim butonları
            int buttonX = 200;
            int buttonY = 530;
            int buttonSpacing = 180;

            Button btnKitap = CreateQuickAccessButton("📖 Kitaplar", buttonX, buttonY, ModernStyleHelper.PrimaryColor, () => new KitapListeForm().ShowDialog());
            this.Controls.Add(btnKitap);

            Button btnUye = CreateQuickAccessButton("👥 Üyeler", buttonX + buttonSpacing, buttonY, ModernStyleHelper.SecondaryColor, () => new UyeListeForm().ShowDialog());
            this.Controls.Add(btnUye);

            Button btnOdunc = CreateQuickAccessButton("🔄 Ödünç", buttonX + buttonSpacing * 2, buttonY, ModernStyleHelper.SuccessColor, () => new OduncVermeForm().ShowDialog());
            this.Controls.Add(btnOdunc);

            Button btnRapor = CreateQuickAccessButton("📊 Raporlar", buttonX + buttonSpacing * 3, buttonY, ModernStyleHelper.WarningColor, () => new RaporForm().ShowDialog());
            this.Controls.Add(btnRapor);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Button CreateQuickAccessButton(string text, int x, int y, Color color, Action onClick)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new System.Drawing.Point(x, y);
            btn.Size = new System.Drawing.Size(150, 50);
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            ModernStyleHelper.ApplyModernButtonStyle(btn, color, true);
            btn.Click += (s, e) => onClick();
            return btn;
        }
    }

    public class ModernToolStripRenderer : ToolStripProfessionalRenderer
    {
        public ModernToolStripRenderer() : base(new ModernColorTable()) { }
    }

    public class ModernColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => ModernStyleHelper.PrimaryColor;
        public override Color MenuItemSelectedGradientBegin => ModernStyleHelper.PrimaryColor;
        public override Color MenuItemSelectedGradientEnd => ModernStyleHelper.SecondaryColor;
        public override Color MenuItemBorder => ModernStyleHelper.BorderColor;
        public override Color MenuBorder => ModernStyleHelper.BorderColor;
        public override Color MenuItemPressedGradientBegin => ModernStyleHelper.SecondaryColor;
        public override Color MenuItemPressedGradientEnd => ModernStyleHelper.SecondaryColor;
    }
}

