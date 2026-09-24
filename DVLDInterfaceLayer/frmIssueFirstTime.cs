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
    public partial class frmIssueFirstTime : Form
    {
        private int _LocalDrivingLicenseID;

        public frmIssueFirstTime(int LocalDrivingLicenseID)
        {
            InitializeComponent();

            _LocalDrivingLicenseID = LocalDrivingLicenseID;

            ctrlApplicationDetails1.LoadInfo(LocalDrivingLicenseID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public event Action Issued;
        private void btnSave_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenceApp LocalLicenseApp = clsLocalDrivingLicenceApp.FindByID(_LocalDrivingLicenseID);

            if (LocalLicenseApp == null)
                return;

            clsDrivers Driver = clsDrivers.FindByPersonID(LocalLicenseApp.Application.ApplicantPersonID);

            if (Driver == null)
            {
                Driver = new clsDrivers();

                Driver.PersonID = LocalLicenseApp.Application.ApplicantPersonID;
                Driver.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                Driver.CreatedDate = DateTime.Now;

                if (!Driver.Save())
                {
                    MessageBox.Show("Failed to Add a Driver ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            clsLocalLicenses License = new clsLocalLicenses();

            License.AppID = LocalLicenseApp.ApplicationID;
            License.DriverID = Driver.ID;
            License.LicenseClassID = LocalLicenseApp.LicenseClassID;
            License.LicenceClass = clsLicenceClasses.FindClassByID(License.LicenseClassID);
            License.IssueDate = DateTime.Now;
            License.ExpirationDate = License.IssueDate.AddYears(License.LicenceClass.DefaultValidityLength);
            License.Notes = tbNotes.Text;
            License.PaidFees = License.LicenceClass.Fees;
            License.IsActive = true;
            License.IssueReason = (int)clsLocalLicenses.enIssueReason.FirstTime;
            License.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (License.Save())
            {
                if (clsApplications.UpdateStatus(LocalLicenseApp.ApplicationID, (int)enApplicationStatus.Completed))

                    MessageBox.Show("License Issued Successfully with License ID : " + License.ID, "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Issued?.Invoke();

                btnSave.Enabled = false;
            }
            else
                MessageBox.Show("Failed Issue ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
