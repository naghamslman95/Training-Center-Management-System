using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using System.Drawing;
using TrainingCenter_Business;

namespace Training_Center_Management_System
{
    public partial class frmCourses : Form
    {
        private DataTable DTCourses;
        private int SelectedCourseID()
        {
            if (dgvCourses.CurrentRow == null)
                return -1;
            else
                return (int)dgvCourses.CurrentRow.Cells["CourseID"].Value;
        }
        public frmCourses()
        {
            InitializeComponent();
            clsTheme.ApplyTheme(this);
            btnAdd.BackColor = clsTheme.Accent;
            btnAdd.Image = Properties.Resources.icoPlus;
            btnAdd.ImageAlign = ContentAlignment.MiddleCenter;
            btnAdd.TextAlign = ContentAlignment.MiddleCenter;
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            addNewCourseToolStripMenuItem.Image = Properties.Resources.icoPlus_Colored;
            showDetailsToolStripMenuItem.Image = Properties.Resources.icoInfo_Colored;
            deleteToolStripMenuItem.Image = Properties.Resources.icoDelete_Colored;
            editToolStripMenuItem.Image = Properties.Resources.icoEdit_Colored;
            ShowEnrollmentsToolStripMenuItem.Image = Properties.Resources.icoEnrollments_Colored;
        }
        private void _RefreshCoursesList()
        {
            DTCourses = clsCourse.GetAllCourses();
            dgvCourses.DataSource = DTCourses;
            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvCourses.Columns["Title"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            _UpdateRecordCount();
            cbFilter.Text = "None";
        }
        private void _UpdateRecordCount()
        {
            lblRecords.Text = dgvCourses.Rows.Count.ToString();
        }
        private void frmCourses_Load(object sender, EventArgs e)
        {
            _RefreshCoursesList();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            DTCourses.DefaultView.RowFilter = "";
            _UpdateRecordCount();

            txtFilter.Visible = cbFilter.Text != "None";
            if (txtFilter.Visible)
            {
                txtFilter.Text = "";
                txtFilter.Focus();
            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if (cbFilter.Text == "None" || txtFilter.Text == "")
            {
                DTCourses.DefaultView.RowFilter = "";
                _UpdateRecordCount();
                return;
            }
            string FilterColumn = cbFilter.Text;
            if (cbFilter.Text == "CourseID" || cbFilter.Text == "InstructorID" || cbFilter.Text == "Duration"
                || cbFilter.Text == "TotalSeats")
            {
                if (!int.TryParse(txtFilter.Text.Trim(), out int ID))
                {
                    DTCourses.DefaultView.RowFilter = "";
                    _UpdateRecordCount();
                    return;
                }
                DTCourses.DefaultView.RowFilter = $"[{FilterColumn}] = {txtFilter.Text.Trim()}";
            }
            else if (cbFilter.Text == "Price")
            {
                if (decimal.TryParse(txtFilter.Text.Trim(), NumberStyles.Number,
                    CultureInfo.InvariantCulture, out decimal price))
                {
                    DTCourses.DefaultView.RowFilter = $"[{FilterColumn}] = {price.ToString(CultureInfo.InvariantCulture)}";
                }
                else
                {
                    DTCourses.DefaultView.RowFilter = "";
                }
            }
            else
            {
                string Value = txtFilter.Text.Trim().Replace("'", "''");
                DTCourses.DefaultView.RowFilter = $"[{FilterColumn}] Like '{Value}%'";
            }

            _UpdateRecordCount();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "CourseID" || cbFilter.Text == "InstructorID" || cbFilter.Text == "Duration"
                || cbFilter.Text == "TotalSeats")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
            else if (cbFilter.Text == "Price")
            {
                if (txtFilter.Text.Contains("."))
                    e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
                else
                    e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '.';
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddEditCourse frm = new frmAddEditCourse();
            frm.ShowDialog();
            _RefreshCoursesList();
        }

        private void addNewInstructorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditCourse frm = new frmAddEditCourse();
            frm.ShowDialog();
            _RefreshCoursesList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SelectedCourseID() != -1)
            {
                frmAddEditCourse frm = new frmAddEditCourse(SelectedCourseID());
                if (frm.ShowDialog() == DialogResult.OK)
                    _RefreshCoursesList();
            }
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SelectedCourseID() != -1)
            {
                frmCourseDetails frm = new frmCourseDetails(SelectedCourseID());
                frm.ShowDialog();
            }
        }

        private void dgvCourses_DoubleClick(object sender, EventArgs e)
        {
            if (SelectedCourseID() != -1)
            {
                frmCourseDetails frm = new frmCourseDetails(SelectedCourseID());
                frm.ShowDialog();
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int CourseID = SelectedCourseID();
            if (CourseID != -1)
            {
                if (clsCourse.HasEnrollments(CourseID))
                {
                    MessageBox.Show("Cannot delete this course because there are enrollments linked to it");
                    return;
                }
                if (MessageBox.Show("Are you sure you want to delete course [" + dgvCourses.CurrentRow.Cells["Title"].Value + "]?",
            "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsCourse.DeleteCourse(CourseID))
                    {
                        MessageBox.Show("Course is deleted successfully");
                        _RefreshCoursesList();
                    }
                    else
                        MessageBox.Show("Failed to delete course");
                }
            }
        }

        private void dgvCourses_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                dgvCourses.CurrentCell = dgvCourses.Rows[e.RowIndex].Cells["CourseID"];
        }

        private void ShowEnrollmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SelectedCourseID()!=-1)
            {
                frmCourseEnrollments frm = new frmCourseEnrollments(SelectedCourseID());
                frm.ShowDialog();
            }
        }
    }
}
