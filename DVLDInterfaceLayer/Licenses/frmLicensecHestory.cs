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
    public partial class frmLicensecHestory : Form
    {
        private int _DriverID;
        public frmLicensecHestory(int DriverID)
        {
            InitializeComponent();
            
            _DriverID = DriverID;

            ctrlPersonalInfo1.PanelDesabled();

            clsDrivers Driver =clsDrivers.FindDriverByID(DriverID);

            if (Driver == null)
                return;

            ctrlPersonalInfo1.LoadPersonDetails(Driver.PersonID);

        }

        private void frmLicensecHestory_Load(object sender, EventArgs e)
        {

            dvgLocalLicenses.DataSource =
                clsLocalLicenses.GetAllLocalLicenses(_DriverID);

            dvgInterLicenses.DataSource = 
                clsInternationalLicenses.GetAllInternationalLicensesByDriverID(_DriverID);

            dvgLocalLicenses.Columns["DriverID"].Visible = false;

            lblLocalLicensesRecords.Text = dvgLocalLicenses.RowCount.ToString();

            lblIntLicensesRecords.Text = dvgInterLicenses.RowCount.ToString();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click_1(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex < tabControl1.TabCount - 1)
                tabControl1.SelectedIndex++;
        }

        private void NextLicenseType_Click(object sender, EventArgs e)
        {
            if (tabControl2.SelectedIndex < tabControl1.TabCount - 1)
                tabControl2.SelectedIndex++;
        }
    }
    }
