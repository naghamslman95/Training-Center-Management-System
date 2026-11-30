using System;
using System.Windows.Forms;

namespace Training_Center_Management_System
{
    public partial class frmInstructorDetails : Form
    {
        private int _InstructorID;
        public frmInstructorDetails(int instructorID)
        {
            InitializeComponent();
            _InstructorID = instructorID;
            clsTheme.ApplyTheme(this);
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
