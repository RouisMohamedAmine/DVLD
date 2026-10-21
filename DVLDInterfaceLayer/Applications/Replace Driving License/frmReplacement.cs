using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BuisnessLayer;
using static DVLD_BuisnessLayer.clsLocalLicenses;

namespace DVLDInterfaceLayer
{
    public partial class frmReplacement : Form
    {
        private clsApplicationTypes AppType;
        public frmReplacement()
        {
            InitializeComponent();

            this.Replace += (AppID, LicenseID) =>
            {
                ctrlReplacementAppInfo1.LoadApplicationInfo(
                    _LocalLicense,
                    AppType,
                    clsGlobal.CurrentUser.UserName,
                    AppID,
                    NewLicense.ID);
            };

            rbDamaged.Checked = true;

            UpdateReplacementType();

            cbFindLicense.SelectedIndex = 0;
        }

        enum enFindMode
        {
            ID = 0,
            AppID = 1
        };

        enFindMode enFind = enFindMode.ID;

        private clsLocalLicenses _LocalLicense;

        private void btnSearch_Click(object sender, EventArgs e)
        {
            _LocalLicense = null;

            btnReplace.Enabled = false;

            switch (enFind)
            {
                case enFindMode.ID:

                    if (!int.TryParse(tbFindLicense.Text, out int LicenseID))
                    {
                        MessageBox.Show(
                            "Please enter a valid License ID.",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        ctrlLicenseInfo1.ClearLicenseData();
                        ctrlReplacementAppInfo1.ClearApplicationInfo();

                        return;
                    }

                    _LocalLicense = clsLocalLicenses.FindByID(LicenseID);

                    if (_LocalLicense == null)
                    {
                        MessageBox.Show(
                            "Local License With ID: " + tbFindLicense.Text +
                            " Does not Exist in The System",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        ctrlLicenseInfo1.ClearLicenseData();
                        ctrlReplacementAppInfo1.ClearApplicationInfo();

                        return;
                    }

                    break;


                case enFindMode.AppID:

                    if (!int.TryParse(tbFindLicense.Text, out int AppID))
                    {
                        MessageBox.Show(
                            "Please enter a valid Application ID.",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        ctrlLicenseInfo1.ClearLicenseData();
                        ctrlReplacementAppInfo1.ClearApplicationInfo();

                        return;
                    }

                    _LocalLicense = clsLocalLicenses.FindByAppID(AppID);

                    if (_LocalLicense == null)
                    {
                        MessageBox.Show(
                            "Local License With Application ID: " +
                            tbFindLicense.Text +
                            " Does not Exist in The System",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        ctrlLicenseInfo1.ClearLicenseData();
                        ctrlReplacementAppInfo1.ClearApplicationInfo();

                        return;
                    }

                    break;
            }

            ctrlLicenseInfo1.LoadLicenseData(_LocalLicense.ID);

            if (!_LocalLicense.IsActive)
            {
                MessageBox.Show(
                    "This License is not Active.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                ctrlReplacementAppInfo1.ClearApplicationInfo();

                return;
            }

            ctrlReplacementAppInfo1.LoadApplicationInfo(_LocalLicense, AppType, clsGlobal.CurrentUser.UserName);

            btnReplace.Enabled = true;
            lblLicensesHistory.Enabled = true;
        }

        private void UpdateReplacementType()
        {
            if (rbDamaged.Checked)
            {
                this.Text = "Replacement For Damaged";
                lblReplacement.Text = "Replacement For Damaged License";

                AppType = clsApplicationTypes.FindbyID(4);
            }

            else if (rbLost.Checked)
            {
                this.Text = "Replacement For Lost";
                lblReplacement.Text = "Replacement For Lost License";

                AppType = clsApplicationTypes.FindbyID(3);
            }

        }
        private void rbDamaged_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDamaged.Checked)
            {
                this.Text = "Replacement For Damaged";
                lblReplacement.Text = "Replacement For Damaged License";

                AppType = clsApplicationTypes.FindbyID(4);
            }
        }

        private void rbLost_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLost.Checked)
            {
                this.Text = "Replacement For Lost";
                lblReplacement.Text = "Replacement For Lost License";

                AppType = clsApplicationTypes.FindbyID(3);
            }

        }

        public event Action<int, int> Replace;

        clsApplications Application;

        clsLocalLicenses NewLicense;
        private void btnReplace_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                     "Are you sure of these information?",
                     "Confirm Replacement",
                     MessageBoxButtons.YesNo,
                     MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            Application = new clsApplications();

            Application.ApplicantPersonID = _LocalLicense.Driver.PersonID;
            Application.AppDate = DateTime.Now;
            Application.AppTypeID = AppType.ID;
            Application.AppStatus = 1;
            Application.PaidFees = AppType.Fees;
            Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (!Application.Save())
            {
                MessageBox.Show("Failed to create application.");

                btnReplace.Enabled = false;

                return;
            }

            if (!_LocalLicense.DeactivateLicense())

                return;

            NewLicense = new clsLocalLicenses();

            NewLicense.AppID = Application.AppID;
            NewLicense.DriverID = _LocalLicense.DriverID;

            NewLicense.LicenseClassID = _LocalLicense.LicenseClassID;

            NewLicense.IssueDate = _LocalLicense.IssueDate;

            NewLicense.IssueReason = rbLost.Checked ? (int)enIssueReason.ReplacementForLost 
                : (int)enIssueReason.ReplacementForDamaged;

            NewLicense.ExpirationDate = NewLicense.IssueDate.AddYears(10);

            NewLicense.PaidFees = AppType.Fees;

            NewLicense.IsActive = true;

            NewLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (!NewLicense.Save())
            {
                MessageBox.Show("Failed to Replace Local license.");

                return;
            }

            Replace?.Invoke(Application.AppID, NewLicense.ID);

            lblLicenseInfo.Enabled = true;


            MessageBox.Show("Replaced Successfully with License ID : " + NewLicense.ID, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnReplace.Enabled = false;
            Findpanel.Enabled = false;
        }

        private void lblLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmLicenseInfo(NewLicense.ID);
            frm.ShowDialog();
        }

        private void lblLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmLicensecHestory(_LocalLicense.DriverID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
