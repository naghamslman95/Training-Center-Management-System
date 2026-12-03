using System;
using System.Windows.Forms;
using System.Drawing;

namespace Training_Center_Management_System
{
    public partial class frmEnrollmentDetails : Form
    {
        private int _EnrollmentID;
        public frmEnrollmentDetails(int EnrollmentID)
        {
            InitializeComponent();
            _EnrollmentID = EnrollmentID;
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
        private void frmEnrollmentDetails_Load(object sender, EventArgs e)
        {
            if (!ucEnrollmentInfo1.LoadEnrollmentInfo(_EnrollmentID))
            {
                MessageBox.Show("Enrollment is not found!");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
