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
    public partial class ctrlShowUserDetails : UserControl
    {
        public ctrlShowUserDetails()
        {
            InitializeComponent();
        }

        clsUser User;
        public void LoadUserDetails(int UserID)
        {
            User = DVLD_BuisnessLayer.clsUser.FindbyID(UserID);

            lblUserID.Text = UserID.ToString();
            lblUserName.Text = User.UserName;
            lblIsActive.Text = User.IsActive ? "Yes" : "No";

            ctrlShowDetails1.LoadPersonDetails(User.PersonID);

        }

        private void ctrlShowDetails1_Load(object sender, EventArgs e)
        {

        }

        private void lblEditPerson_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmAddEdit(User.PersonID);

            frm.ShowDialog();
        }
    }
}
