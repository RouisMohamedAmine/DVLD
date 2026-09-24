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
using static System.Net.Mime.MediaTypeNames;
using static DVLD_BuisnessLayer.clsLocalLicenses;

namespace DVLDInterfaceLayer
{
    public partial class ctrlLicenseInfo : UserControl
    {
        public ctrlLicenseInfo()
        {
            InitializeComponent();
        }

        public void LoadLicenseData(int LicenseID)
{
         clsLocalLicenses license =
             clsLocalLicenses.FindByID(LicenseID);
        
         if (license == null)
         {
             ClearLicenseData();
             return;
         }
        
         lblClass.Text = license.LicenceClass.Name;
         lblName.Text = license.Driver.Person.FullName();
         lblLicenseID.Text = license.ID.ToString();
         lblNationalNo.Text = license.Driver.Person.NationalNumber;
         lblGender.Text = license.Driver.Person.Gender ? "Female" : "Male";
         lblIssueDate.Text = license.IssueDate.ToString();
         lblIssueReason.Text =
             ((enIssueReason)license.IssueReason).ToString();
         lblNotes.Text = license.Notes.ToString();
         lblIsActive.Text = license.IsActive ? "Yes" : "No";
         lblDateofBirth.Text = license.Driver.Person.DateofBirth.ToString();
         lblDriverID.Text = license.DriverID.ToString();
         lblExpirationDate.Text = license.ExpirationDate.ToString();
         lblIsDetained.Text =
             clsDetainLicenses.IsLicenseDetained(license.ID)
                 ? "Yes"
                 : "No";
        
         if (!string.IsNullOrEmpty(license.Driver.Person.ImagePath))
         {
             pbPersonImage.ImageLocation =
                 license.Driver.Person.ImagePath;
         }
         else
         {
             pbPersonImage.Image =
                 license.Driver.Person.Gender
                     ? Properties.Resources.Female__2_
                     : Properties.Resources.worker__1_;
         }
}
        public void ClearLicenseData()
        {

            lblClass.Text = "[N/A]";
            lblName.Text = "[N/A]";
            lblLicenseID.Text = "[N/A]";
            lblNationalNo.Text = "[N/A]";
            lblGender.Text = "[N/A]";
            lblIssueDate.Text = "[N/A]";
            lblIssueReason.Text = "[N/A]";
            lblNotes.Text = "[N/A]";
            lblIsActive.Text = "[N/A]";
            lblDateofBirth.Text = "[N/A]";
            lblDriverID.Text = "[N/A]";
            lblExpirationDate.Text = "[N/A]";
            lblIsDetained.Text = "[N/A]";

            pbPersonImage.Image = null;
        }
    }
}
