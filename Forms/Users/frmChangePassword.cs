using System;
using System.ComponentModel;
using System.Windows.Forms;
using TrainingCenter_Business;
using System.Drawing;

namespace Training_Center_Management_System
{
    public partial class frmChangePassword : Form
    {
        public frmChangePassword()
        {
            InitializeComponent();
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            var Result = MessageBox.Show("Are you sure you want to close? any unsaved information will be lost.",
                         "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Result == DialogResult.Yes)
            {
                this.Close();
            }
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

            if (txtConfirmPassword.Text != txtNewPassword.Text)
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
            try 
            {
                if (!this.ValidateChildren())
                {
                    MessageBox.Show("Some fields are not valid");
                    return;
                }
                clsUser User = clsUser.Login(clsGlobal.CurrentUser.UserName, txtOldPassword.Text);

                if (User == null)
                {
                    txtOldPassword.Focus();
                    MessageBox.Show("Invalid Password.", "Wrong Credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (User.ChangePassword(txtNewPassword.Text))
                {
                    MessageBox.Show("Password changed successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                }

                else
                    MessageBox.Show("Error: Password was not changed successfully", "Fail", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch(Exception)
            {
                MessageBox.Show("Something went wrong. Please try again or contact the administrator.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

    }
}
