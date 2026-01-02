using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    public static class ModernStyleHelper
    {
        // Modern renk paleti
        public static Color PrimaryColor = Color.FromArgb(74, 144, 226);
        public static Color SecondaryColor = Color.FromArgb(52, 152, 219);
        public static Color SuccessColor = Color.FromArgb(46, 204, 113);
        public static Color DangerColor = Color.FromArgb(231, 76, 60);
        public static Color WarningColor = Color.FromArgb(241, 196, 15);
        public static Color BackgroundColor = Color.FromArgb(245, 247, 250);
        public static Color CardColor = Color.White;
        public static Color TextPrimary = Color.FromArgb(44, 62, 80);
        public static Color TextSecondary = Color.FromArgb(127, 140, 141);
        public static Color BorderColor = Color.FromArgb(236, 240, 241);

        // Modern fontlar
        public static Font TitleFont = new Font("Segoe UI", 24, FontStyle.Bold);
        public static Font HeadingFont = new Font("Segoe UI", 14, FontStyle.Bold);
        public static Font BodyFont = new Font("Segoe UI", 10);
        public static Font LabelFont = new Font("Segoe UI", 10, FontStyle.Regular);

        public static void ApplyModernButtonStyle(Button button, Color bgColor, bool isPrimary = false)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = bgColor;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Padding = new Padding(15, 8, 15, 8);
            
            if (isPrimary)
            {
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(
                    Math.Min(255, bgColor.R + 20),
                    Math.Min(255, bgColor.G + 20),
                    Math.Min(255, bgColor.B + 20)
                );
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(
                    Math.Max(0, bgColor.R - 20),
                    Math.Max(0, bgColor.G - 20),
                    Math.Max(0, bgColor.B - 20)
                );
            }
        }

        public static void ApplyModernTextBoxStyle(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = CardColor;
            textBox.ForeColor = TextPrimary;
            textBox.Font = BodyFont;
        }

        public static void ApplyModernLabelStyle(Label label, bool isHeading = false)
        {
            label.ForeColor = TextPrimary; // Her zaman koyu renk kullan
            label.Font = isHeading ? new Font("Segoe UI", 10, FontStyle.Bold) : new Font("Segoe UI", 10, FontStyle.Regular);
            label.BackColor = Color.Transparent;
            // AutoSize varsayılan olarak true, ama gerektiğinde false yapılabilir
        }

        public static void ApplyModernPanelStyle(Panel panel, bool withShadow = false)
        {
            panel.BackColor = CardColor;
            panel.BorderStyle = BorderStyle.None;
            if (withShadow)
            {
                panel.Paint += (s, e) =>
                {
                    using (var brush = new SolidBrush(BorderColor))
                    {
                        e.Graphics.FillRectangle(brush, 0, 0, panel.Width, panel.Height);
                    }
                    using (var brush = new SolidBrush(CardColor))
                    {
                        e.Graphics.FillRectangle(brush, 0, 0, panel.Width - 2, panel.Height - 2);
                    }
                };
            }
        }

        public static void ApplyModernDataGridViewStyle(DataGridView dgv)
        {
            dgv.BackgroundColor = BackgroundColor;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.DefaultCellStyle.BackColor = CardColor;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.Font = BodyFont;
            dgv.DefaultCellStyle.SelectionBackColor = PrimaryColor;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding = new Padding(10, 5, 10, 5);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 8, 10, 8);
            dgv.EnableHeadersVisualStyles = false;
        }

        public static void ApplyModernComboBoxStyle(ComboBox comboBox)
        {
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.BackColor = CardColor;
            comboBox.ForeColor = TextPrimary;
            comboBox.Font = BodyFont;
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox.DrawMode = DrawMode.Normal;
        }

        public static void ApplyModernDateTimePickerStyle(DateTimePicker dateTimePicker)
        {
            dateTimePicker.Font = BodyFont;
            dateTimePicker.ForeColor = TextPrimary;
            dateTimePicker.BackColor = CardColor;
            dateTimePicker.CalendarForeColor = TextPrimary;
            dateTimePicker.CalendarTitleBackColor = PrimaryColor;
            dateTimePicker.CalendarTitleForeColor = Color.White;
        }
    }
}

