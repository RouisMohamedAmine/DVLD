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
    public partial class frmShowApplicationDetails : Form
    {

        public frmShowApplicationDetails(int LocalDrivingLicenseID)
        {
            InitializeComponent();

            ctrlApplicationDetails1.LoadInfo(LocalDrivingLicenseID);
        }
    }
}
