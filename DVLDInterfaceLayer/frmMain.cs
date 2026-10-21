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
    public partial class frmMain : Form
    {
        int UserID;

        clsUser User;
        public frmMain()
        {
            InitializeComponent();

        }

        private void frmMain_Resize(object sender, EventArgs e)
        {
            pictureBox1.Left = (this.ClientSize.Width - pictureBox1.Width) / 2;

            pictureBox1.Top = (this.ClientSize.Height - pictureBox1.Height) / 2;

            btnClose.Left = this.ClientSize.Width - btnClose.Width;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            frmMain_Resize(null, null);
        }

        private void btnManagePeople_Click(object sender, EventArgs e)
        {
            Form frm = new frmManagePeople();

            frm.ShowDialog();
        }

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            Form frm = new frmManageUsers();

            frm.ShowDialog();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAccountSettings_Click(object sender, EventArgs e)
        {
            cmsAcountSettings.Show(btnAccountSettings, 0, btnAccountSettings.Height);
        }

        private void currentUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
           Form frm = new frmUserDetails(clsGlobal.CurrentUser.UserID);
           frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmChangePassword(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure You Want to Sign Out?", "Confirm",
               MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();

            }
        }

        private void manageTestsTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm =new frmManageTestTypes();
            frm.ShowDialog();
        }

        private void btnApplications_Click(object sender, EventArgs e)
        {
            cmsApplications.Show(btnApplications, 0, btnApplications.Height);
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmManageApplicationTypes();
            frm.ShowDialog();
        }

        private void releaseDetaineDriverLicenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmRealeaseLicense();

            frm.ShowDialog();
        }

        private void localDrivingLicenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User = clsUser.FindbyID(clsGlobal.CurrentUser.UserID);
            Form frm = new frmNewLocalDrivingLicenceApplication(-1);
            frm.ShowDialog();
        }

        private void localDrivingLivenceApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmManageLocalDrivingLicense();
            frm.ShowDialog();

        }

        private void btnDrivers_Click(object sender, EventArgs e)
        {
            Form frm = new frmManageDrivers();
            frm.ShowDialog();
        }

        private void internationalDrivingLicenceApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmManageInternationalLicenses();
            frm.ShowDialog();
        }

        private void internationalDrivingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmIssueIntLicense();

            frm.ShowDialog();
        }

        private void renewDrivingLicenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmRenewLocalLicense();

            frm.ShowDialog();
        }

        private void replacementForLostOrDamagedLicenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmReplacement();

            frm.ShowDialog();
        }

        private void managedDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmManageDetainedLicenses();

            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmDetainLicenses();

            frm.ShowDialog();
        }

        private void releaseLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmRealeaseLicense();

            frm.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmManageLocalDrivingLicense();

            frm.ShowDialog();
        }
    }
}
