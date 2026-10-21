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
using static DVLD_BuisnessLayer.clsLocalLicenses;

namespace DVLDInterfaceLayer
{
    public partial class frmRenewLocalLicense : Form
    {
        public frmRenewLocalLicense()
        {
            InitializeComponent();

            this.Renew += (AppID, LicenseID) =>
            {
                ctrlAppNewLicenseInfo1.LoadApplicationInfo(
                    _LocalLicense,
                    clsApplicationTypes.FindbyID(2),
                    clsGlobal.CurrentUser.UserName,
                    AppID,
                    NewLicense.ID);
            };

            cbFindLicense.SelectedIndex = 0;
        }


        private void btnNext_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex < tabControl1.TabCount - 1)
                tabControl1.SelectedIndex++;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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

            btnRenew.Enabled = false;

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
                        ctrlAppNewLicenseInfo1.ClearApplicationInfo();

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
                        ctrlAppNewLicenseInfo1.ClearApplicationInfo();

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
                        ctrlAppNewLicenseInfo1.ClearApplicationInfo();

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
                        ctrlAppNewLicenseInfo1.ClearApplicationInfo();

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

                ctrlAppNewLicenseInfo1.ClearApplicationInfo();

                return;
            }

            if (!_LocalLicense.IsLicenseExpired())
            {
                MessageBox.Show(
                    "This License is not expired yet. It will expire on: " +
                    _LocalLicense.ExpirationDate,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                ctrlAppNewLicenseInfo1.ClearApplicationInfo();

                return;
            }

            clsApplicationTypes Type =
                clsApplicationTypes.FindbyID(2);

            ctrlAppNewLicenseInfo1.LoadApplicationInfo(
                _LocalLicense,
                Type,
                clsGlobal.CurrentUser.UserName);

            btnRenew.Enabled = true;
            lblLicensesHistory.Enabled = true;
        }

        public event Action<int, int> Renew;

        clsApplications Application;

        clsLocalLicenses NewLicense;
        private void btnRenew_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure of these information?",
                "Confirm Renew",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            clsApplicationTypes Type = clsApplicationTypes.FindbyID(2);

            Application = new clsApplications();

            Application.ApplicantPersonID = _LocalLicense.Driver.PersonID;
            Application.AppDate = DateTime.Now;
            Application.AppTypeID = 2;
            Application.AppStatus = 1;
            Application.PaidFees = Type.Fees;
            Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (!Application.Save())
            {
                MessageBox.Show("Failed to create application.");

                btnRenew.Enabled = false;

                return;
            }

            if (!_LocalLicense.DeactivateLicense())
                
                return;

            NewLicense = new clsLocalLicenses();

            NewLicense.AppID = Application.AppID;
            NewLicense.DriverID = _LocalLicense.DriverID;

            NewLicense.LicenseClassID = _LocalLicense.LicenseClassID;

            NewLicense.IssueDate = DateTime.Now;

            NewLicense.IssueReason = (int)enIssueReason.Renew;
            NewLicense.ExpirationDate = NewLicense.IssueDate.AddYears(10);

            NewLicense.Notes = ctrlAppNewLicenseInfo1.LicenseNotes;

            NewLicense.PaidFees = Type.Fees;

            NewLicense.IsActive = true;

            NewLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (!NewLicense.Save())
            {
                MessageBox.Show("Failed to Renew Local license.");

                return;
            }

            Renew?.Invoke(Application.AppID,NewLicense.ID);

            lblLicenseInfo.Enabled = true;


            MessageBox.Show("Renewed Successfully with License ID : " + NewLicense.ID, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRenew.Enabled = false;
            Findpanel.Enabled = false;

        }

        private void lblLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmLicensecHestory(_LocalLicense.DriverID);
            frm.ShowDialog();
        }

        private void lblLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmLicenseInfo(NewLicense.ID);
            frm.ShowDialog();
        }

        private void tabLocalLicenseinfo_Click(object sender, EventArgs e)
        {

        }
    }
    }
