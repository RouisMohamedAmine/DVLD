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
    public partial class ctrlAppNewLicenseInfo : UserControl
    {
        public ctrlAppNewLicenseInfo()
        {
            InitializeComponent();
        }

        public string LicenseNotes { get { return tbNotes.Text; } }
        public void LoadApplicationInfo(clsLocalLicenses OldLicense, clsApplicationTypes AppType,
                                         string CreatedBy, int AppID = -1, int NewLicenseID = -1)
        {
            lblAppID.Text =
                AppID == -1 ? "[N/A]" : AppID.ToString();

            lblAppDate.Text = DateTime.Now.ToString();

            lblIssueDate.Text = DateTime.Now.ToString();

            lblAppFees.Text = AppType.Fees.ToString();

            lblLFees.Text = OldLicense.LicenceClass.Fees.ToString();

            lblRLicenseID.Text = NewLicenseID == -1 ? "[N/A]" : NewLicenseID.ToString();

            lblOldicenseID.Text = OldLicense.ID.ToString();

            lblExDate.Text = DateTime.Now.AddYears(10).ToString();

            lblCreatedBy.Text = CreatedBy;

            lblTotalFees.Text = Convert.ToDouble(lblLFees.Text + lblAppFees.Text).ToString();
        }

        public void ClearApplicationInfo()
        {
            lblAppID.Text = "[N/A]";
            lblAppDate.Text = "[N/A]";
            lblIssueDate.Text = "[N/A]";
            lblAppFees.Text = "[N/A]";
            lblLFees.Text = "[N/A]";
            lblRLicenseID.Text = "[N/A]";
            lblOldicenseID.Text = "[N/A]";
            lblExDate.Text = "[N/A]";
            lblCreatedBy.Text = "[N/A]";
            lblTotalFees.Text = "[N/A]";
        }
        private void tbNotes_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
