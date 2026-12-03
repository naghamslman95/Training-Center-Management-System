using System;
using System.Windows.Forms;
using TrainingCenter_Business;
using System.Drawing;

namespace Training_Center_Management_System
{
    public partial class frmMonthlyReport : Form
    {
        public frmMonthlyReport()
        {
            InitializeComponent();
            _ApplyTheme();
        }
        private void _ApplyTheme()
        {
            clsTheme.ApplyTheme(this);
            btnClose.Image = Properties.Resources.icoClose;
            btnClose.ImageAlign = ContentAlignment.MiddleCenter;
            btnClose.TextAlign = ContentAlignment.MiddleCenter;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;

            btnShow.BackColor = clsTheme.Accent;
            btnShow.Image = Properties.Resources.icoEye;
            btnShow.ImageAlign = ContentAlignment.MiddleCenter;
            btnShow.TextAlign = ContentAlignment.MiddleCenter;
            btnShow.TextImageRelation = TextImageRelation.ImageBeforeText;
        }
        private void frmMonthlyReport_Load(object sender, EventArgs e)
        {
            cbMonths.SelectedIndex = DateTime.Now.Month -1;
            nudYears.Minimum = 2000;
            nudYears.Maximum = DateTime.Now.Year;
            nudYears.Value = DateTime.Now.Year;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            DateTime Start = new DateTime(Convert.ToInt32(nudYears.Value), cbMonths.SelectedIndex+1, 1);
            DateTime NextMonthStart = Start.AddMonths(1);
            lblNewEnrollments.Text = clsEnrollment.GetEnrollmentsPerMonth(Start, NextMonthStart).ToString();
            lblActive.Text = clsEnrollment.GetEnrollmentStatusCountPerMonth(Start, NextMonthStart, clsEnrollment.enEnrollmentStatus.Active).ToString();
            lblCancelled.Text = clsEnrollment.GetEnrollmentStatusCountPerMonth(Start, NextMonthStart, clsEnrollment.enEnrollmentStatus.Cancelled).ToString();
            lblCompleted.Text = clsEnrollment.GetEnrollmentStatusCountPerMonth(Start, NextMonthStart, clsEnrollment.enEnrollmentStatus.Completed).ToString();

            lblCollectedRevenue.Text = clsPayment.GetCollectedRevenuePerMonth(Start, NextMonthStart).ToString("N2");
            lblOutstanding.Text = clsEnrollment.GetOutstandingPerMonth(Start, NextMonthStart).ToString("N2");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
