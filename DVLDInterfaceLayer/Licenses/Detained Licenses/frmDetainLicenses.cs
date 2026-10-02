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
    public partial class frmDetainLicenses : Form
    {
        public frmDetainLicenses()
        {
            InitializeComponent();

            this.Detain += (DetainID) =>
            {
                ctrlDetainInfo1.LoadApplicationInfo(
                    _LocalLicense,
                    clsGlobal.CurrentUser.UserName,
                    DetainLicense.DetainID);
            };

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

            btnDetain.Enabled = false;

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

                        lblLicensesHistory.Enabled = false;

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

                        lblLicensesHistory.Enabled = false;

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

                        lblLicensesHistory.Enabled = false;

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

                        lblLicensesHistory.Enabled = false;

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

                return;
            }

            if (clsDetainLicenses.IsLicenseDetained(_LocalLicense.ID))
            {
                MessageBox.Show(
                    "This License is already detained.choose another one",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            btnDetain.Enabled = true;
            lblLicensesHistory.Enabled = true;

            ctrlDetainInfo1.LoadApplicationInfo(_LocalLicense, clsGlobal.CurrentUser.UserName);
        }

        public event Action<int> Detain;

        clsDetainLicenses DetainLicense;
        private void btnDetain_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                     "Are you sure of these information?",
                     "Confirm Detain",
                     MessageBoxButtons.YesNo,
                     MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            DetainLicense = new clsDetainLicenses();

            DetainLicense.LicenseID = _LocalLicense.ID;

            DetainLicense.DetainDate = DateTime.Now;

            DetainLicense.FineFees = ctrlDetainInfo1.FineFees;

            DetainLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (!DetainLicense.Detain())
            {
                MessageBox.Show("Failed to Detain license.");

                return;
            }

            Detain?.Invoke(DetainLicense.DetainID);

            lblLicenseInfo.Enabled = true;


            MessageBox.Show("Detained Successfully with Ditain ID : " + DetainLicense.DetainID, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnDetain.Enabled = false;
            Findpanel.Enabled = false;

        }

        private void lblLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmLicenseInfo(_LocalLicense.ID);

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
