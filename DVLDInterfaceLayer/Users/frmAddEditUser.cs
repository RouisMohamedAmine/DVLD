using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BuisnessLayer;

namespace DVLDInterfaceLayer
{
    public partial class frmAddEditUser : Form
    {
        private clsUser _User;

        int UserID;

        public enum enMode { AddNew = 0, Update = 1 };
        enMode _Mode;

        bool _IsSaved = false;

        public frmAddEditUser(int UserID)
        {
            InitializeComponent();

            this.UserID = UserID;

            if (UserID == -1)

                _Mode = enMode.AddNew;

            else
            {
                _Mode = enMode.Update;
            }

            lblEditPerson.Enabled = false;

            ctrlUserPersonalInfo1.OnSearchCompleted += SearchUser;

        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SearchUser()
        {
            lblEditPerson.Enabled = true;
            btnNext.Enabled = true;

            if (ctrlUserPersonalInfo1.SelectedPersonID == -1)
            {
                btnSave.Enabled = false;
                lblEditPerson.Enabled = false;
                btnNext.Enabled = false;
            }

            else if (ctrlUserPersonalInfo1.IsHasUser)
            {
                MessageBox.Show(
                    "This person already has a user account.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                btnNext.Enabled = false;
                btnSave.Enabled = false;

                return;

            }

            else

                btnSave.Enabled = true;
        }

        private void lblEditPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmAddEdit(ctrlUserPersonalInfo1.SelectedPersonID);
            frm.ShowDialog();

        }

        public void LoadUserData(clsUser User)
        {
            lblUserID.Text = User.UserID.ToString();
            tbUserName.Text = User.UserName;

            if (User.IsActive == true)
                cbIsActive.Checked = true;
            else
                cbIsActive.Checked = false;
        }

        public void FillUserObject(ref clsUser User)
        {
            User.PersonID = ctrlUserPersonalInfo1.SelectedPersonID;
            User.UserName = tbUserName.Text;
            User.Password = tbPassword.Text;
            User.IsActive = cbIsActive.Checked;
        }

        private void frmAddEditUser_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.AddNew)
            {
                lblModeName.Text = "Add New User";

                ctrlUserPersonalInfo1.PanelEnabled();

                _User = new clsUser();

            }
            else
            {
                lblModeName.Text = "Edit User";
                _User = clsUser.FindbyID(UserID);

                ctrlUserPersonalInfo1.PanelDesabled();

                lblEditPerson.Enabled = true;

                ctrlUserPersonalInfo1.LoadPersonDetails(_User.PersonID);
                LoadUserData(_User);

                lblPassword.Visible = false;
                lblConfirmPassword.Visible = false;

                tbPassword.Visible = false;
                tbConfirmPassword.Visible = false;

                pbShowPassword.Visible = false;
                pbShowConfirmPassword.Visible = false;


            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure of these information?",
                "Confirm Saving",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            if (string.IsNullOrWhiteSpace(tbUserName.Text))
            {
                MessageBox.Show("Username is required.");
                tbUserName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(tbPassword.Text))
            {
                MessageBox.Show("Password is required.");
                tbPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(tbConfirmPassword.Text))
            {
                MessageBox.Show("Confirm Password is required.");
                tbConfirmPassword.Focus();
                return;
            }

            if (tbPassword.Text != tbConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
                tbConfirmPassword.Focus();
                return;
            }

            FillUserObject(ref _User);

            if (_User.SaveUser())
            {
                _IsSaved = true;

                lblUserID.Text = _User.UserID.ToString();

                _Mode = enMode.Update;

                MessageBox.Show(
                    "User saved successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

               
            }
            else
            {
                MessageBox.Show(
                    "Failed to save user.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void tbUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbUserName.Text))
                errorProvider1.SetError(tbUserName, "Username is required");
            else
                errorProvider1.SetError(tbUserName, "");
        }

        private void tbPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbPassword.Text))
            {
                errorProvider1.SetError(tbPassword, " Password is required");
            }

            else
            {
                errorProvider1.SetError(tbPassword, "");
            }

        }

        private void tbConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbConfirmPassword.Text))
            {
                errorProvider1.SetError(tbConfirmPassword, "Password is required");
            }

            if (tbConfirmPassword.Text != tbPassword.Text)
            {
                errorProvider1.SetError(tbConfirmPassword, " Please Enter a New Password  ");
            }

            else
            {
                errorProvider1.SetError(tbConfirmPassword, "");

            }

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex < tabControl1.TabCount - 1)
                tabControl1.SelectedIndex++;

            tbUserName.Focus();
            

        }

        private void frmAddEditUser_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_IsSaved)
            {
                DialogResult result = MessageBox.Show(
                    "There are unsaved changes. Are you sure you want to close?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                    e.Cancel = true;
            }
        }

        private void ctrlUserPersonalInfo1_Load(object sender, EventArgs e)
        {

        }

        private void pbShowPassword_Click(object sender, EventArgs e)
        {
            tbPassword.UseSystemPasswordChar = !tbPassword.UseSystemPasswordChar;

            if (tbPassword.UseSystemPasswordChar)

                pbShowPassword.Image = Properties.Resources.eye;

            else

                pbShowPassword.Image = Properties.Resources.hidden;
        }

        private void pbShowConfirmPassword_Click(object sender, EventArgs e)
        {
            tbPassword.UseSystemPasswordChar = !tbPassword.UseSystemPasswordChar;

            if (tbPassword.UseSystemPasswordChar)

                pbShowPassword.Image = Properties.Resources.eye;

            else

                pbShowPassword.Image = Properties.Resources.hidden;
        }
    }
}
