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
    public partial class ctrlDetainInfo : UserControl
    {
        public ctrlDetainInfo()
        {
            InitializeComponent();
        }
        public double FineFees
        {
            get
            {
                return double.TryParse(tbFees.Text, out double fees)
                    ? fees
                    : 0;
            }
        }
        public void LoadApplicationInfo(clsLocalLicenses License,string CreatedBy , int DetainID = -1)
        {
            lblID.Text = DetainID == -1 ? "[N/A]" : DetainID.ToString();

            lblDetainDate.Text = DateTime.Now.ToString();

            lblLicenseID.Text = License.ID.ToString();

            lblCreatedBy.Text = CreatedBy.ToString();
        }

        public void ClearInfo()
        {
            lblID.Text = "[N/A]";
            lblDetainDate.Text = "[N/A]";
            lblLicenseID.Text = "[N/A]";
            lblCreatedBy.Text = "[N/A]";
        }
    }
}
