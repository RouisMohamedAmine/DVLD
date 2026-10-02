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
        private DataView _dvIntLicenses;
        public frmManageInternationalLicenses()
        {
            InitializeComponent();
        }

        private void frmManageInternationalLicenses_Load(object sender, EventArgs e)
        {
            _dvIntLicenses = DVLD_BuisnessLayer.clsInternationalLicenses.GetAllInternationalLicenses().DefaultView;

            dvgInternationalDL.DataSource = _dvIntLicenses;

            cbFilter.SelectedIndex = 0;

            lblLicensesRecords .Text = dvgInternationalDL.Rows.Count.ToString();

        }

        private void LoadData()
        {
            _dvIntLicenses = DVLD_BuisnessLayer.clsInternationalLicenses.GetAllInternationalLicenses().DefaultView;

            dvgInternationalDL.DataSource = _dvIntLicenses;

            lblLicensesRecords.Text = dvgInternationalDL.Rows.Count.ToString();

        }

        public void ApplyFilter(string Text, string FilterBy)
        {
            _dvIntLicenses.RowFilter = "[" + FilterBy + "]=" + Text;
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.SelectedIndex == 0)
            {
                tbFilter.Visible = false;

                return;
            }

            else
                tbFilter.Visible = true;
        }

        private void tbFilter_TextChanged(object sender, EventArgs e)
        {
            if (tbFilter.Text == "")
            {
                _dvIntLicenses.RowFilter = "";
                return;
            }

            ApplyFilter(tbFilter.Text.ToString(), cbFilter.SelectedItem.ToString());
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
