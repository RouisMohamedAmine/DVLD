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
    public partial class frmManageInternationalLicenses : Form
    {
        private DataTable _dtIntLicenses;
        public frmManageInternationalLicenses()
        {
            InitializeComponent();
        }

        private void frmManageInternationalLicenses_Load(object sender, EventArgs e)
        {
            _dtIntLicenses = DVLD_BuisnessLayer.clsInternationalLicenses.GetAllInternationalLicenses();

            dvgInternationalDL.DataSource = _dtIntLicenses;

            cbFilter.SelectedIndex = 0;

           lblLicensesRecords .Text = _dtIntLicenses.Rows.Count.ToString();
        }

        private void LoadData()
        {
            _dtIntLicenses = DVLD_BuisnessLayer.clsInternationalLicenses.GetAllInternationalLicenses();
        }

        private void ApplyFilter()
        {
            string FilterColumn = "";

            switch (cbFilter.Text)
            {
                case "Int. License ID":
                    FilterColumn = "Int.License ID";
                    break;

                case "Application ID":
                    FilterColumn = "Application ID";
                    break;

                case "Driver ID":
                    FilterColumn = "DriverID";
                    break;

                case "Local License ID":
                    FilterColumn = "L.License ID";
                    break;
            }

            if (FilterColumn == "")
            {
                _dtIntLicenses.DefaultView.RowFilter = "";
            }
            else
            {
                if (int.TryParse(tbFilter.Text, out int ID))
                {
                    _dtIntLicenses.DefaultView.RowFilter =
                        $"[{FilterColumn}] = {ID}";
                }
                else
                {
                    _dtIntLicenses.DefaultView.RowFilter = "";
                }
            }

            dvgInternationalDL.DataSource =
                _dtIntLicenses.DefaultView;
        }

        private void dvgInternationalDL_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dvgInternationalDL.ClearSelection();

                dvgInternationalDL.Rows[e.RowIndex].Selected = true;

                dvgInternationalDL.CurrentCell = dvgInternationalDL.Rows[e.RowIndex].Cells[0];

            }
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int IntLicenseID = Convert.ToInt32(dvgInternationalDL.CurrentRow.Cells[0].Value);

            clsInternationalLicenses IntLicense = clsInternationalLicenses.FindByID(IntLicenseID);

            Form frm = new frmPersonDetails(IntLicense.Application.ApplicantPersonID);

            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int IntLicenseID = Convert.ToInt32(dvgInternationalDL.CurrentRow.Cells[0].Value);

            Form frm = new frmintLicenseInfo(IntLicenseID);
            frm.ShowDialog();

        }

        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int IntLicenseID = Convert.ToInt32(dvgInternationalDL.CurrentRow.Cells[0].Value);

            clsInternationalLicenses IntLicense = clsInternationalLicenses.FindByID(IntLicenseID);

            Form frm = new frmLicensecHestory(IntLicense.DriverID);

            frm.ShowDialog();

        }


        private void Frm_Issued(int AppID, int InternationalLicenseID)
        {
            LoadData();
        }
        private void btnAddDriverLicense_Click(object sender, EventArgs e)
        {
            frmIssueIntLicense frm = new frmIssueIntLicense();

            frm.ShowDialog();
        }
    }
}
