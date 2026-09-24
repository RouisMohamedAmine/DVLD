using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BuisnessLayer;

namespace DVLDInterfaceLayer
{
    public partial class frmRealeaseLicense : Form
    {
        public frmRealeaseLicense()
        {
            InitializeComponent();

            this.Release += (AppID) =>
            {
                ctrlReleaseApplicationInfo1.LoadApplicationInfo(
                    DetainLicense.DetainID,
                    DetainLicense.DetainDate,
                    clsApplicationTypes.FindbyID(5),
                    DetainLicense.FineFees,
                    _LocalLicense.ID,
                    clsGlobal.CurrentUser.UserName,
                    AppID);
            };

            cbFindLicense.SelectedIndex = 0;
        }

        public void LoadFormInfo(int LicenseID)
        {
            cbFindLicense.SelectedIndex = 0;
            tbFindLicense.Text = LicenseID.ToString();
            Findpanel.Enabled = false;

            ctrlLicenseInfo1.LoadLicenseData(LicenseID);

            _LocalLicense = clsLocalLicenses.FindByID(LicenseID);

            DetainLicense =
                clsDetainLicenses.FindByLicenseID(LicenseID);

            ctrlReleaseApplicationInfo1.LoadApplicationInfo(
                DetainLicense.DetainID,
                DetainLicense.DetainDate,
                clsApplicationTypes.FindbyID(5),
                DetainLicense.FineFees,
                LicenseID,
                clsGlobal.CurrentUser.UserName);

            lblLicensesHistory.Enabled = true;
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

            btnRelease.Enabled = false;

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
                        ctrlReleaseApplicationInfo1.ClearApplicationInfo();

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
                        ctrlReleaseApplicationInfo1.ClearApplicationInfo();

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
                        ctrlReleaseApplicationInfo1.ClearApplicationInfo();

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
                        ctrlReleaseApplicationInfo1.ClearApplicationInfo();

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

                ctrlReleaseApplicationInfo1.ClearApplicationInfo();

                return;
            }

            if(!clsDetainLicenses.IsLicenseDetained(_LocalLicense.ID))
            {
                MessageBox.Show(
                              "This License is not Detained.Choose another one ",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);

                ctrlReleaseApplicationInfo1.ClearApplicationInfo();

                return;
            }

            if (clsDetainLicenses.IsLicenseReleased(_LocalLicense.ID))
            {
                MessageBox.Show(
                    "This License is already released.Choose another one " ,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                ctrlReleaseApplicationInfo1.ClearApplicationInfo();

                return;
            }

            clsApplicationTypes Type =
                clsApplicationTypes.FindbyID(5);

            DetainLicense = clsDetainLicenses.FindByLicenseID(_LocalLicense.ID);

           ctrlReleaseApplicationInfo1.LoadApplicationInfo(
                DetainLicense.DetainID,
                DetainLicense.DetainDate,
                clsApplicationTypes.FindbyID(5),
                DetainLicense.FineFees,
                 _LocalLicense.ID,
                clsGlobal.CurrentUser.UserName);

            btnRelease.Enabled = true;
            lblLicensesHistory.Enabled = true;
        }

        public event Action<int> Release;

        clsApplications Application;

        clsDetainLicenses DetainLicense;
        private void btnRelease_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
         "Are you sure of these information?",
         "Confirm Release",
         MessageBoxButtons.YesNo,
         MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            Application = new clsApplications();

            Application.ApplicantPersonID = _LocalLicense.Driver.PersonID;
            Application.AppDate = DateTime.Now;
            Application.AppTypeID = 5;
            Application.AppStatus = 1;
            Application.AppType = clsApplicationTypes.FindbyID(5);
            Application.PaidFees = Application.AppType.Fees;
            Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (!Application.Save())
            {
                MessageBox.Show("Failed to create application.");

                btnRelease.Enabled = false;

                return;
            }

            DetainLicense = clsDetainLicenses.FindActiveByLicenseID(_LocalLicense.ID);

            DetainLicense.IsReleased = true;
            DetainLicense.ReleaseDate = DateTime.Now;
            DetainLicense.ReleasedByUserID = clsGlobal.CurrentUser.UserID;
            DetainLicense.ReleaseApplicationID = Application.AppID;

            if (!DetainLicense.Release())
            {
                MessageBox.Show("Failed to Release Detain License.");

                btnRelease.Enabled = false;

                return;
            }

            Release?.Invoke(Application.AppID);

            lblLicenseInfo.Enabled = true;


            MessageBox.Show("Released Successfully ", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRelease.Enabled = false;
            Findpanel.Enabled = false;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmLicensecHestory(_LocalLicense.DriverID);

            frm.ShowDialog();
        }

        private void lblLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmLicenseInfo(_LocalLicense.ID);

            frm.ShowDialog();
        }
    }
}
