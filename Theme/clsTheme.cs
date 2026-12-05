using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Training_Center_Management_System
{
    public static class clsTheme
    {
        public static readonly Color Primary = ColorTranslator.FromHtml("#006B6B");
        public static readonly Color TextColor = ColorTranslator.FromHtml("#2C3E50");
        public static readonly Color Background = ColorTranslator.FromHtml("#F4F9F9");
        public static readonly Color Danger = ColorTranslator.FromHtml("#C0392B");
        public static readonly Color SelectionBackColor = ColorTranslator.FromHtml("#B2DFDB");
        public static readonly Color AlternateRow = ColorTranslator.FromHtml("#E6F2F2");
        public static readonly Color Accent = Color.FromArgb(218, 86, 30);
        public static readonly Color DisabledBack = Color.FromArgb(213, 220, 220);

        public static readonly Font MenuFont = new Font("Segoe UI", 11, FontStyle.Regular);
        public static readonly Font MainFont = new Font("Segoe UI", 9, FontStyle.Regular);
        public static readonly Font TitleFont = new Font("Segoe UI", 16, FontStyle.Bold);
        public static readonly Font ButtonFont = new Font("Segoe UI", 9, FontStyle.Bold);
        public static readonly Font DashboardNumberFont = new Font("Segoe UI", 28, FontStyle.Bold);
       
        private static readonly Dictionary<Button, Color> _enabledColors = new Dictionary<Button, Color>();

        private static void _Button_EnabledChanged(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (!btn.Enabled)
            {
                _enabledColors[btn] = btn.BackColor;
                btn.BackColor = DisabledBack;
            }
            else if (_enabledColors.TryGetValue(btn, out Color original))
            {
                btn.BackColor = original;
                _enabledColors.Remove(btn);
            }
        }

        public static readonly Color MenuHover = ColorTranslator.FromHtml("#008B8B");
        public static void ApplyTheme(Form frm)
        {
            frm.Icon = Properties.Resources.logoIcon;
            frm.BackColor = clsTheme.Background;
            frm.Font = clsTheme.MainFont;
            frm.ForeColor = clsTheme.TextColor;

            _ApplyToChildren(frm);
        }

        private static void _ApplyToChildren(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Button)
                {
                    ctrl.BackColor = clsTheme.Primary;
                    ctrl.ForeColor = Color.White;
                    ctrl.Font = ButtonFont;
                    ctrl.EnabledChanged += _Button_EnabledChanged;
                    if (!ctrl.Enabled) _Button_EnabledChanged(ctrl, EventArgs.Empty);
                }
                else if (ctrl is Label && ctrl.Name == "lblTitle")
                {
                    ctrl.ForeColor = clsTheme.Primary;
                    ctrl.Font = clsTheme.TitleFont;
                }
                else if (ctrl is DataGridView dgv)
                {
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = clsTheme.Primary;
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = clsTheme.AlternateRow;
                    dgv.DefaultCellStyle.SelectionBackColor = clsTheme.SelectionBackColor;
                    dgv.DefaultCellStyle.SelectionForeColor = clsTheme.TextColor;
                    dgv.BackgroundColor = clsTheme.Background;
                }
                _ApplyToChildren(ctrl);
            }
        }

        public static void ApplyCardTheme(Panel card, Label lblCount, Label lblTitle)
        {
            card.BackColor = Color.White;

            lblCount.BackColor = card.BackColor;
            lblCount.ForeColor = Primary;
            lblCount.Font = DashboardNumberFont;

            lblTitle.BackColor = card.BackColor;
            lblTitle.ForeColor = TextColor;
            lblTitle.Font = MenuFont;
        }
    
    }
}
