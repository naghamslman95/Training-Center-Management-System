using System;
using System.Windows.Forms;
using System.Drawing;

namespace Training_Center_Management_System
{
    public partial class frmStudentDetails : Form
    {
        private int _StudentID;
        public frmStudentDetails(int StudentID)
        {
            InitializeComponent();
            _StudentID = StudentID;
            _ApplyTheme();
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

        private void frmStudentDetails_Load(object sender, EventArgs e)
        {
            if (!ucStudentInfo1.LoadStudentInfo(_StudentID))
            {
                MessageBox.Show("Student is not found!");
            }
        }
    }
}
