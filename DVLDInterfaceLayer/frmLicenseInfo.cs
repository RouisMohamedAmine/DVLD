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
    public partial class frmLicenseInfo : Form
    {
        private int _LicenseID;
        public frmLicenseInfo(int LicenseID)
        {
            InitializeComponent();

           _LicenseID = LicenseID;

        }
        private void frmLicenseInfo_Load(object sender, EventArgs e)
        {
           ctrlLicenseInfo1.LoadLicenseData(_LicenseID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
