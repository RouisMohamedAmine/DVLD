using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLDInterfaceLayer
{
    public partial class frmintLicenseInfo : Form
    {
        private int _IntLicenseID;
        public frmintLicenseInfo(int IntLicenseID)
        {
            InitializeComponent();

            _IntLicenseID = IntLicenseID;

        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmintLicenseInfo_Load(object sender, EventArgs e)
        {
            ctrlintLicenseInfo1.LoadLicenseData(_IntLicenseID);
        }
    }
}
