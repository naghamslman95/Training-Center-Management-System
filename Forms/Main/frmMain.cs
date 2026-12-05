using System;
using System.Drawing;
using System.Windows.Forms;
using TrainingCenter_Business;

namespace Training_Center_Management_System
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            clsTheme.ApplyTheme(this);
            ApplyThemeOnMenuStrip();
            ApplyMenuPadding();
            AddIconsToMenu();
            clsTheme.ApplyCardTheme(pnlStudentsCard, lblStudentsCount, lblStudentsTitle);
            clsTheme.ApplyCardTheme(pnlCoursesCard, lblCoursesCount, lblCoursesTitle);
            clsTheme.ApplyCardTheme(pnlInstructorsCard, lblInstructorsCount, lblInstructorsTitle);
            clsTheme.ApplyCardTheme(pnlActiveEnrollmentsCard, lblActiveEnrollmentsCount, lblActiveEnrollmentsTitle);
            FillCards();
            this.DoubleBuffered = true;
        }
        private void ApplyThemeOnMenuStrip()
        {
            menuStrip1.BackColor = clsTheme.Primary;
            menuStrip1.ForeColor = Color.White;
            menuStrip1.Renderer = new ToolStripProfessionalRenderer(new clsMenuColorTable());
            foreach (ToolStripItem item in menuStrip1.Items)
                _ApplyToMenuItem(item, clsTheme.MenuFont);
        }
        private void _ApplyToMenuItem(ToolStripItem item, Font font)
        {
            item.BackColor = clsTheme.Primary;
            item.ForeColor = Color.White;
            item.Font = font;

            if (item is ToolStripMenuItem menuItem)
            {
                foreach (ToolStripItem subItem in menuItem.DropDownItems)
                    _ApplyToMenuItem(subItem, clsTheme.MainFont);
            }
        }
        private void ApplyMenuPadding()
        {
            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                item.Padding = new Padding(9, 11, 9, 11);
            }
        }
        private void AddIconsToMenu()
        {
            peopleToolStripMenuItem.Image = Properties.Resources.icoPeople;
            usersToolStripMenuItem.Image = Properties.Resources.icoUsers;
            studentsToolStripMenuItem.Image = Properties.Resources.icoStudents;
            instructorsToolStripMenuItem.Image = Properties.Resources.icoInstructors;
            coursesToolStripMenuItem.Image = Properties.Resources.icoCourses;
            enrollmentsToolStripMenuItem.Image = Properties.Resources.icoEnrollment;
            paymentsToolStripMenuItem.Image = Properties.Resources.icoPayments;
            reportsToolStripMenuItem.Image = Properties.Resources.icoReports;
            accountSettingsToolStripMenuItem.Image = Properties.Resources.icoSettings;
            monthlyReportToolStripMenuItem.Image = Properties.Resources.icoMonthlyReport;
            courseStatisticsToolStripMenuItem.Image = Properties.Resources.icoCourseStatistics;
            instructorReportToolStripMenuItem.Image = Properties.Resources.icoInstructors;
            currentUserInfoToolStripMenuItem.Image = Properties.Resources.icoInfo;
            changePasswordToolStripMenuItem.Image = Properties.Resources.icoPasswordUser;
            logoutToolStripMenuItem.Image = Properties.Resources.icoLogout;
        }
        private void FillCards()
        {
            lblStudentsCount.Text = clsStudent.GetAllStudents().Rows.Count.ToString();
            lblCoursesCount.Text = clsCourse.GetAllCourses().Rows.Count.ToString();
            lblInstructorsCount.Text = clsInstructor.GetAllInstructors().Rows.Count.ToString();
            lblActiveEnrollmentsCount.Text = clsEnrollment.GetActiveEnrollmentsCount().ToString();
        }
        private void monthlyReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!_IsAdmin())
            {
                MessageBox.Show("Only admins can access reports");
                return;
            }
            frmMonthlyReport frm = new frmMonthlyReport();
            frm.ShowDialog();
        }
       
        private void instructorReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!_IsAdmin())
            {
                MessageBox.Show("Only admins can access reports");
                return;
            }
            frmInstructorReport frm = new frmInstructorReport();
            frm.ShowDialog();
        }
      
        private void courseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!_IsAdmin())
            {
                MessageBox.Show("Only admins can access reports");
                return;
            }
            frmCourseStatistics frm = new frmCourseStatistics();
            frm.ShowDialog();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            usersToolStripMenuItem.Visible = (clsGlobal.CurrentUser.Role == clsUser.enRole.Admin);
            reportsToolStripMenuItem.Visible = (clsGlobal.CurrentUser.Role == clsUser.enRole.Admin);
            lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            lblUser.Text = clsGlobal.CurrentUser.UserName;
        }

        private void coursesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCourses frm = new frmCourses();
            frm.ShowDialog();
            FillCards();
        }

        private void studentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStudentsList frm = new frmStudentsList();
            frm.ShowDialog();
            FillCards();
        }

        private void instructorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInstructors frm = new frmInstructors();
            frm.ShowDialog();
            FillCards();
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPeople frm = new frmPeople();
            frm.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!_IsAdmin())
            {
                MessageBox.Show("Only admins can get to users list");
                return;
            }
            frmUsers frm = new frmUsers();
            frm.ShowDialog();
        }

        private void enrollmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEnrollments frm = new frmEnrollments();
            frm.ShowDialog();
            FillCards();
        }

        private void paymentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPayments frm = new frmPayments();
            frm.ShowDialog();
            FillCards();
        }

        private bool _IsAdmin()
        {
            return (clsGlobal.CurrentUser.Role == clsUser.enRole.Admin);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserDetails frm = new frmUserDetails(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var Result = MessageBox.Show("Are you sure you want to logout?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword();
            frm.ShowDialog();
        }

    }
}
