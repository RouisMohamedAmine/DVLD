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
    public partial class frmLogin : Form
    {
        clsUser User;
        public frmLogin()
        {
            InitializeComponent();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pbShowPassword_Click(object sender, EventArgs e)
        {
            tbPassword.UseSystemPasswordChar = !tbPassword.UseSystemPasswordChar;
            
            if (tbPassword.UseSystemPasswordChar )

                pbShowPassword.Image = Properties.Resources.eye;

            else

            pbShowPassword.Image= Properties.Resources.hidden;

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            User = clsUser.FindbyUserName(tbUserName.Text);

            if (User != null && tbPassword.Text == User.Password)
            {
                clsGlobal.CurrentUser = User;

                this.Hide();

                Form frm = new frmMain(User.UserID);
                frm.ShowDialog();

                if(!cbRememberMe.Checked)
                {
                    tbUserName.Clear();
                    tbPassword.Clear();
                }

                this.Show();

            }  
            
            else
                MessageBox.Show("Invalid Information , Try Again","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);

        }

        private void tbUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbUserName.Text))
            {
                errorProvider1.SetError(tbUserName, "Username Is Required");
                btnLogin.Enabled = false;

            }

            else
            {
                errorProvider1.SetError(tbUserName, "");
                btnLogin.Enabled = true;
            }
        }

        private void tbPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(tbPassword.Text))
            {
                errorProvider1.SetError(tbPassword, "Password Is Required");
                btnLogin.Enabled = false;

            }

            else
            {
                errorProvider1.SetError(tbPassword, "");
                btnLogin.Enabled = true;
            }

        }

        private void tbUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                tbPassword.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void tbPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLogin.PerformClick();
            }
        }
    }
}
