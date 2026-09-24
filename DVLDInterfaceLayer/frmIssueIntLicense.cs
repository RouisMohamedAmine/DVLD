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
using static DVLD_BuisnessLayer.clsApplications;

namespace DVLDInterfaceLayer
{
    public partial class frmIssueIntLicense : Form
    {
        public frmIssueIntLicense()
        {
            InitializeComponent();

            this.Issued += (AppID, InternationalLicenseID) =>
            {
                ctrlIntAppInfo1.LoadApplicationInfo(
                    _LocalLicense.ID,
                    clsApplicationTypes.FindbyID(6),
                    clsGlobal.CurrentUser.UserName,
                    AppID,
                    InternationalLicenseID);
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

            // Reset operation state
            btnIssue.Enabled = false;
            lblLicensesHistory.Enabled = false;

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
                        ctrlIntAppInfo1.ClearApplicationInfo();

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
                        ctrlIntAppInfo1.ClearApplicationInfo();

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
                        ctrlIntAppInfo1.ClearApplicationInfo();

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
                        ctrlIntAppInfo1.ClearApplicationInfo();

                        return;
                    }

                    break;
            }


            // License exists → show its information
            ctrlLicenseInfo1.LoadLicenseData(_LocalLicense.ID);


            // License must be active
            if (!_LocalLicense.IsActive)
            {
                MessageBox.Show(
                    "This License is not Active.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                ctrlIntAppInfo1.ClearApplicationInfo();

                return;
            }


            // License must be Class 3
            if (_LocalLicense.LicenseClassID != 3)
            {
                MessageBox.Show(
                    "This License Class is not eligible.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                ctrlIntAppInfo1.ClearApplicationInfo();

                return;
            }


            // All conditions passed
            clsApplicationTypes Type =
                clsApplicationTypes.FindbyID(6);

            ctrlIntAppInfo1.LoadApplicationInfo(
                _LocalLicense.ID,
                Type,
                clsGlobal.CurrentUser.UserName);

            btnIssue.Enabled = true;
            lblLicensesHistory.Enabled = true;
        }

        private void lblLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmLicensecHestory(_LocalLicense.DriverID);
            frm.ShowDialog();

        }

        private void lblLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmintLicenseInfo(InternationalLicense.ID);
            frm.ShowDialog();
        }

        private void cbFindPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbFindLicense.SelectedIndex)
            {
                case 0:

                    enFind = enFindMode.ID;

                    break;

                case 1:

                    enFind = enFindMode.AppID;

                    break;
            }
        }

        private void frmIssueIntLicense_Load(object sender, EventArgs e)
        {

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

        clsApplications Application;

        clsInternationalLicenses InternationalLicense;

        public event Action <int,int> Issued;
        private void btnIssue_Click(object sender, EventArgs e)
        {

            if (clsInternationalLicenses.IsDriverHasValidLicense(_LocalLicense.DriverID))
            {
                MessageBox.Show("This driver already has a valid International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnIssue.Enabled = false;

                return;
            }

            clsApplicationTypes Type = clsApplicationTypes.FindbyID(6);

            Application = new clsApplications();

            Application.ApplicantPersonID = _LocalLicense.Driver.PersonID;
            Application.AppDate = DateTime.Now;
            Application.AppTypeID = 6;
            Application.AppStatus = 1;
            Application.PaidFees = Type.Fees;
            Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (!Application.Save())
            {
                MessageBox.Show("Failed to create application.");

                btnIssue.Enabled = false;

                return;
            }

            InternationalLicense = new clsInternationalLicenses();

            InternationalLicense.AppID = Application.AppID;
            InternationalLicense.DriverID = _LocalLicense.DriverID;
            InternationalLicense.IssuedUsingLocalLicensesID = _LocalLicense.ID;

            InternationalLicense.IssueDate = DateTime.Now;
            InternationalLicense.ExpirationDate = InternationalLicense.IssueDate.AddYears(1);

            InternationalLicense.IsActive = true;
            InternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (!InternationalLicense.Save())
            {
                MessageBox.Show("Failed to issue international license.");

                return;
            }

            lblLicenseInfo.Enabled = true;

            Issued?.Invoke(Application.AppID,InternationalLicense.ID);

            MessageBox.Show(" Issued Successfully with International License ID : " + InternationalLicense.ID, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnIssue.Enabled = false;
            Findpanel.Enabled = false;

        }
    }
    }
