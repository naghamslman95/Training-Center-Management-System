using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TrainingCenter_Business;

namespace Training_Center_Management_System
{
    public partial class frmInstructorReport : Form
    {
        private clsInstructor _Instructor;
        public frmInstructorReport()
        {
            InitializeComponent();
        }
        private bool _FillInstructorsComboBox()
        {
            DataTable DT = clsInstructor.GetAllInstructors();
            if (DT.Rows.Count == 0)
                return false;
            else
            {
                cbInstructors.DisplayMember = "FullName";
                cbInstructors.ValueMember = "InstructorID";
                cbInstructors.DataSource = DT;
                return true;
            }

        }
        private void frmInstructorReport_Load(object sender, EventArgs e)
        {
            if (!_FillInstructorsComboBox())
            {
                return;
            }
        }
        private void _FillInstructorReport(clsInstructor Instructor)
        {
            double ActiveEnrollments = clsEnrollment.ActiveEnrollmentsPerInstructor(Instructor.InstructorID);
            double TotalSeats = clsCourse.GetTotalSeatsPerInstructorCourses(Instructor.InstructorID);

            lblCourses.Text = clsInstructor.CoursesCountPerInstructor(Instructor.InstructorID).ToString();
            lblActiveEnrollments.Text = ActiveEnrollments.ToString();
            lblRevenue.Text = clsPayment.GetTotalPaidByInstructorID(Instructor.InstructorID).ToString("N2");
            if (TotalSeats == 0)
                lblSeatUtilization.Text = "N/A";
            else
                lblSeatUtilization.Text = (ActiveEnrollments/TotalSeats *100).ToString("N0") + "%";
        }
        private void cbInstructors_SelectedIndexChanged(object sender, EventArgs e)
        {
            _Instructor = clsInstructor.FindByInstructorID(Convert.ToInt32(cbInstructors.SelectedValue));
            if (_Instructor != null)
                _FillInstructorReport(_Instructor);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
