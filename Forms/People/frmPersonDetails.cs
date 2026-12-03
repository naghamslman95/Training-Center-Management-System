using System;
using System.Windows.Forms;
using System.Drawing;

namespace Training_Center_Management_System
{
    public partial class frmPersonDetails : Form
    {
        public frmPersonDetails(int PersonID)
        {
            InitializeComponent();
            _ApplyTheme();
            if (!ucPersonInfo1.LoadPersonInfo(PersonID))
                MessageBox.Show("Person with ID " + PersonID + " is not found!");
        }
        public frmPersonDetails(string NationalNo)
        {
            InitializeComponent();
            _ApplyTheme();
            if (!ucPersonInfo1.LoadPersonInfo(NationalNo))
                MessageBox.Show("Person with National No " + NationalNo + " is not found!");
        }
        private void _ApplyTheme()
        {
            clsTheme.ApplyTheme(this);
            btnClose.Image = Properties.Resources.icoClose;
            btnClose.ImageAlign = ContentAlignment.MiddleCenter;
            btnClose.TextAlign = ContentAlignment.MiddleCenter;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
