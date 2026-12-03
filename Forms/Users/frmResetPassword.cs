using System;
using System.ComponentModel;
using System.Windows.Forms;
using TrainingCenter_Business;
using System.Drawing;

namespace Training_Center_Management_System
{
    public partial class frmResetPassword : Form
    {
        private int _UserID;
        private clsUser _User;
        public frmResetPassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            _ApplyTheme();
        }
        private void _ApplyTheme()
        {
            clsTheme.ApplyTheme(this);
            btnSave.BackColor = clsTheme.Accent;
            btnSave.Image = Properties.Resources.icoSave;
            btnSave.ImageAlign = ContentAlignment.MiddleCenter;
            btnSave.TextAlign = ContentAlignment.MiddleCenter;
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.Image = Properties.Resources.icoClose;
            btnClose.ImageAlign = ContentAlignment.MiddleCenter;
            btnClose.TextAlign = ContentAlignment.MiddleCenter;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
        }
        private void frmResetPassword_Load(object sender, EventArgs e)
        {
            if (!ucUserInfo1.LoadUserInfo(_UserID))
            {
                MessageBox.Show("User is not found!");
                this.Close();
                return;
            }
            _User = ucUserInfo1.SelectedUserInfo;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            var Result = MessageBox.Show("Are you sure you want to close? any unsaved information will be lost.",
                          "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void _ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This Field Is Required");
            }
            else
                errorProvider1.SetError(Temp, null);
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtConfirmPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "This Field Is Required");
                return;
            }
            else
                errorProvider1.SetError(txtConfirmPassword, null);

            if (txtConfirmPassword.Text != txtPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Please confirm password");
                return;
            }
            else
                errorProvider1.SetError(txtConfirmPassword, null);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid");
                return;
            }
            if (_User.ChangePassword(txtPassword.Text.Trim()))
            {
                MessageBox.Show("Password changed successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
            }

            else
                MessageBox.Show("Error:Data was not Saved Successfully", "Fail", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
