using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Training_Center_Management_System
{
    public class clsMenuColorTable : ProfessionalColorTable
    {
        // الـ hover على البند
        public override Color MenuItemSelected => clsTheme.MenuHover;
        public override Color MenuItemSelectedGradientBegin => clsTheme.MenuHover;
        public override Color MenuItemSelectedGradientEnd => clsTheme.MenuHover;
        public override Color MenuItemBorder => clsTheme.MenuHover;

        // البند الرئيسي لما قائمته مفتوحة
        public override Color MenuItemPressedGradientBegin => clsTheme.Primary;
        public override Color MenuItemPressedGradientMiddle => clsTheme.Primary;
        public override Color MenuItemPressedGradientEnd => clsTheme.Primary;

        // الشريط الفاتح جنب البنود الفرعية
        public override Color ImageMarginGradientBegin => clsTheme.Primary;
        public override Color ImageMarginGradientMiddle => clsTheme.Primary;
        public override Color ImageMarginGradientEnd => clsTheme.Primary;

        // خلفية وحدود القائمة المنسدلة
        public override Color ToolStripDropDownBackground => clsTheme.Primary;
        public override Color MenuBorder => clsTheme.Primary;
    }
}
