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
    public partial class ctrlIntAppInfo : UserControl
    {
        public ctrlIntAppInfo()
        {
            InitializeComponent();
        }

        public void LoadApplicationInfo( int LocalLicenseID, clsApplicationTypes AppType, string CreatedBy, int AppID = -1, int InternationalLicenseID = -1)
        {
            lblILAppID.Text =
                AppID == -1 ? "[N/A]" : AppID.ToString();

            lblAppDate.Text = DateTime.Now.ToString();
            lblIssueDate.Text = DateTime.Now.ToString();
            lblFees.Text = AppType.Fees.ToString();

            lblIntLicenseID.Text =
                InternationalLicenseID == -1
                    ? "[N/A]"
                    : InternationalLicenseID.ToString();

            lblLocalLicenseID.Text = LocalLicenseID.ToString();
            lblExDate.Text = DateTime.Now.AddYears(1).ToString();
            lblCreatedBy.Text = CreatedBy;
        }

        public void ClearApplicationInfo()
        {
            lblILAppID.Text = "[N/A]";
            lblAppDate.Text = "[N/A]";
            lblIssueDate.Text = "[N/A]";
            lblFees.Text = "[N/A]";
            lblIntLicenseID.Text = "[N/A]";
            lblLocalLicenseID.Text = "[N/A]";
            lblExDate.Text = "[N/A]";
            lblCreatedBy.Text = "[N/A]";
        }
    }
}
