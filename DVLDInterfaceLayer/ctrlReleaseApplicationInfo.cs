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
    public partial class ctrlReleaseApplicationInfo : UserControl
    {
        public ctrlReleaseApplicationInfo()
        {
            InitializeComponent();
        }

        public void LoadApplicationInfo( int DetainID, DateTime DetainDate, clsApplicationTypes AppType, double FineFees, int LicenseID,
                                         string CreatedBy, int ReleaseApplicationID = -1)
        {
            lblID.Text = DetainID.ToString();
            lblDetainDate.Text = DetainDate.ToString();
            lblAppFees.Text = AppType.Fees.ToString();
            lblFineFees.Text = FineFees.ToString();
            lblLicenseID.Text = LicenseID.ToString();
            lblCreatedBy.Text = CreatedBy;
            lblTotalFees.Text = (AppType.Fees + FineFees).ToString();
            lblAppID.Text =
                ReleaseApplicationID == -1
                    ? "[N/A]"
                    : ReleaseApplicationID.ToString();
        }

        public void ClearApplicationInfo()
        {
            lblID.Text = "[N/A]";
            lblDetainDate.Text = "[N/A]";
            lblAppFees.Text = "[N/A]";
            lblFineFees.Text = "[N/A]";
            lblLicenseID.Text = "[N/A]";
            lblCreatedBy.Text = "[N/A]";
            lblTotalFees.Text = "[N/A]";
            lblAppID.Text = "[N/A]";
        }
    }
}
