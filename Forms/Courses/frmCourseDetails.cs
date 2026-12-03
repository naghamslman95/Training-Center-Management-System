using System;
using System.Windows.Forms;
using System.Drawing;

namespace Training_Center_Management_System
{
    public partial class frmCourseDetails : Form
    {
        private int _CourseID;
        public frmCourseDetails(int courseID)
        {
            InitializeComponent();
            _CourseID = courseID;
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
