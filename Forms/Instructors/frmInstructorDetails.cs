using System;
using System.Windows.Forms;
using System.Drawing;

namespace Training_Center_Management_System
{
    public partial class frmInstructorDetails : Form
    {
        private int _InstructorID;
        public frmInstructorDetails(int instructorID)
        {
            InitializeComponent();
            _InstructorID = instructorID;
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
        private void frmInstructorDetails_Load(object sender, EventArgs e)
        {
            if (!ucInstructorInfo1.LoadInstructorInfo(_InstructorID))
            {
                MessageBox.Show("Instructor is not found!");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
