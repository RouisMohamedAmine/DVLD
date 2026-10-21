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
    public partial class ctrlApplicationDetails : UserControl
    {
        private int _LocalLicenseAppID;
        clsLocalDrivingLicenceApp LocalLicense;
        clsApplications Application;

        public ctrlApplicationDetails()
        {
            InitializeComponent();

        }

        public void LoadInfo(int LocaLicenseAppID)
        {
            _LocalLicenseAppID = LocaLicenseAppID;
            LoadAppData(LocaLicenseAppID);
        }

        private void LoadAppData(int LocalLicenseID)
        {
             LocalLicense =
                clsLocalDrivingLicenceApp.FindByID(LocalLicenseID);

            if (LocalLicense == null)
                return;

             Application =
                clsApplications.FindApplicationByID(LocalLicense.ApplicationID);

            if (Application == null)
                return;

            clsLocalLicenses License = clsLocalLicenses.FindByAppID(LocalLicense.ApplicationID);

            if (License != null)
                lblShowLicenseInfo.Enabled = true;

            lblID.Text = LocalLicense.ID.ToString();

            lblLicenseClass.Text =
                LocalLicense.LicenceClasse.Name;

            lblpassedTests.Text = DVLD_BuisnessLayer.clsTests.PassedTests(LocalLicenseID).ToString();

            lblAppID.Text =
                Application.AppID.ToString();

            lblStatus.Text =
                ((enApplicationStatus)Application.AppStatus).ToString();

            lblFees.Text =
                Application.PaidFees.ToString("0.00");

            lblType.Text = Application.AppType.Title;

            lblApplicant.Text =
                Application.Person.FirstName + " " +
                Application.Person.SecondName + " " +
                Application.Person.ThirdName + " " +
                Application.Person.LastName;

            lblDate.Text =
                Application.AppDate.ToShortDateString();

            lblStatusDate.Text =
                Application.LastStatusDate.ToShortDateString();

            lblUser.Text =
                Application.User.UserName;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmPersonDetails(Application.ApplicantPersonID);
            frm.ShowDialog();
        }

        private void lblShowLicenseInfo_Click(object sender, EventArgs e)
        {
            clsLocalLicenses localDrivingLicence = clsLocalLicenses.FindByAppID(Application.AppID);

            if (localDrivingLicence == null)
                return;

            Form frm = new frmLicenseInfo(localDrivingLicence.ID);
            frm.ShowDialog();
        }
    }
}
