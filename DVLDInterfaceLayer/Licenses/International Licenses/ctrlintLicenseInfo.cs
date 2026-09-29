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
    public partial class ctrlintLicenseInfo : UserControl
    {
        public ctrlintLicenseInfo()
        {
            InitializeComponent();
        }

        public void LoadLicenseData(int licenseID)
        {

            clsInternationalLicenses license = clsInternationalLicenses.FindByID(licenseID);

            lblName.Text = license.Driver.Person.FullName();

            lblintLicenseID.Text = license.ID.ToString();

            lblLicenseID.Text = license.IssuedUsingLocalLicensesID.ToString();

            lblNationalNo.Text = license.Driver.Person.NationalNumber;

            lblGender.Text = license.Driver.Person.Gender ? "Female" : "Male";

            lblIssueDate.Text = license.IssueDate.ToString();

            lblAppID.Text = license.AppID.ToString();

            lblIsActive.Text = license.IsActive ? "Yes" : "No";

            lblDateofBirth.Text = license.Driver.Person.DateofBirth.ToString();

            lblDriverID.Text = license.DriverID.ToString();

            lblExpirationDate.Text = license.ExpirationDate.ToString();

            if (!string.IsNullOrEmpty(license.Driver.Person.ImagePath))
            {
                pbPersonImage.ImageLocation = license.Driver.Person.ImagePath;
            }

            else
            {
                pbPersonImage.Image = license.Driver.Person.Gender
             ? Properties.Resources.Female__2_
             : Properties.Resources.worker__1_;
            }
        }
        public void ClearLicenseData()
        {
            lblName.Text = "[N/A]";
            lblintLicenseID.Text = "[N/A]";
            lblLicenseID.Text = "[N/A]";
            lblNationalNo.Text = "[N/A]";
            lblGender.Text = "[N/A]";
            lblIssueDate.Text = "[N/A]";
            lblAppID.Text = "[N/A]";
            lblIsActive.Text = "[N/A]";
            lblDateofBirth.Text = "[N/A]";
            lblDriverID.Text = "[N/A]";
            lblExpirationDate.Text = "[N/A]";

            pbPersonImage.Image = null;
        }

        private void ctrlintLicenseInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
