using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BuisnessLayer;

namespace DVLDInterfaceLayer
{
    public partial class frmChangePassword : Form
    {
        private clsUser _User;
        public frmChangePassword(int UserID)
        {

            InitializeComponent();

            _User = clsUser.FindbyID(UserID);

            ctrlShowUserDetails1.LoadUserDetails(UserID);

        }

        private void tbCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbCurrentPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbCurrentPassword, "Current Password is required");
            }

            if (tbCurrentPassword.Text != _User.Password)
            {
                e.Cancel = true;
                errorProvider1.SetError(tbCurrentPassword, "Wrong Password , Please Enter The Correct One  ");
            }

            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbCurrentPassword, "");

            }
        }

        private void tbNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbNewPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbNewPassword, "New Password is required");
            }

            if (tbNewPassword.Text == _User.Password)
            {
                e.Cancel = true;
                errorProvider1.SetError(tbNewPassword, " Please Enter a New Password  ");
            }

            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbNewPassword, "");

            }
        }

        private void tbConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbConfirmPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(tbConfirmPassword, "Confirm Password is required");
            }

            if (tbConfirmPassword.Text != tbNewPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(tbConfirmPassword, "Wrong Password , Please Confirm The Previous One  ");
            }

            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbConfirmPassword, "");

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.ValidateChildren();

            string NewPassword = tbNewPassword.Text;
            DialogResult result = MessageBox.Show(
             "Are you sure of These Information?",
             "Confirm Saving",
             MessageBoxButtons.YesNo,
             MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (_User.ChangePassword(_User.UserID, NewPassword))
                {
                    MessageBox.Show( "Password Changed Succesfully","Confirm Changing",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
            }

        }
    }
}
