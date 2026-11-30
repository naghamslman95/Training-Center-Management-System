using System;
using System.Windows.Forms;

namespace Training_Center_Management_System
{
    public partial class frmCourseDetails : Form
    {
        private int _CourseID;
        public frmCourseDetails(int courseID)
        {
            InitializeComponent();
            _CourseID = courseID;
            clsTheme.ApplyTheme(this);
        }

        private void frmCourseDetails_Load(object sender, EventArgs e)
        {
            if (!ucCourseInfo1.LoadCourseInfo(_CourseID))
            {
                MessageBox.Show("Course is not found!");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
