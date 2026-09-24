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
    public partial class ctrlReplacementAppInfo : UserControl
    {
        public ctrlReplacementAppInfo()
        {
            InitializeComponent();
        }

        public void LoadApplicationInfo(clsLocalLicenses OldLicense, clsApplicationTypes AppType,
                                         string CreatedBy, int AppID = -1, int NewLicenseID = -1)
        {
            lblAppID.Text = AppID == -1 ? "[N/A]" : AppID.ToString();

            lblAppDate.Text = DateTime.Now.ToString();

            lblAppFees.Text = AppType.Fees.ToString();

            lblRLicenseID.Text = NewLicenseID == -1 ? "[N/A]" : NewLicenseID.ToString();

            lblOldicenseID.Text = OldLicense.ID.ToString();

            lblCreatedBy.Text = CreatedBy;
        }

        public void ClearApplicationInfo()
        {
            lblAppID.Text = "[N/A]";

            lblAppDate.Text = "[N/A]";

            lblAppFees.Text = "[N/A]";

            lblRLicenseID.Text = "[N/A]";

            lblOldicenseID.Text = "[N/A]";

            lblCreatedBy.Text = "[N/A]";
        }
    }
}
