using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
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
            clsUser User = clsUser.FindByUsernameAndPassword(tbUserName.Text.Trim(), tbPassword.Text.Trim());

            if (User != null)
            {
                if (cbRememberMe.Checked)
                {
                    Registry.SetValue(clsGlobal.keyPath, "Username", tbUserName.Text.Trim());
                    Registry.SetValue(clsGlobal.keyPath, "Password", tbPassword.Text);
                }

                else
                {
                    using(RegistryKey key = Registry.CurrentUser.OpenSubKey("Software\\DVLD_RememberMe", true))
                    {
                        if (key != null)
                        {
                            key.DeleteValue("Username", false);
                            key.DeleteValue("Password", false);
                        }
                    }

                }

                if (!User.IsActive)
                {

                    tbUserName.Focus();
                    MessageBox.Show("Your account is not Active, Contact Admin.", "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                clsGlobal.CurrentUser = User;

                Form frm = new frmMain();
                frm.ShowDialog();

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

        private void frmLogin_Load(object sender, EventArgs e)
        {
            string UserName = Registry.GetValue(clsGlobal.keyPath, "Username", null) as string;
            string Password = Registry.GetValue(clsGlobal.keyPath, "Password", null) as string;


            if (UserName != null && Password != null)
            {
                tbUserName.Text = UserName;
                tbPassword.Text = Password;
                cbRememberMe.Checked = true;
            }
            else
                cbRememberMe.Checked = false;
        }
    }
}
