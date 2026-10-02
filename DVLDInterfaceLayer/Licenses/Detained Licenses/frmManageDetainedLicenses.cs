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
    public partial class frmManageDetainedLicenses : Form
    {
        clsDetainLicenses Detain;

        private DataView _dvDetained;
        public frmManageDetainedLicenses()
        {
            InitializeComponent();
        }

        private void UpdateReleaseOption()
        {
            if (dvgDetained.CurrentRow == null)
            {
                releaseDetainedLicenseToolStripMenuItem.Enabled = false;
                return;
            }

            bool IsReleased =
                Convert.ToBoolean(dvgDetained.CurrentRow.Cells[2].Value);

            releaseDetainedLicenseToolStripMenuItem.Enabled = !IsReleased;
        }
        private void frmManageDetainedLicenses_Load(object sender, EventArgs e)
        {

            _dvDetained = DVLD_BuisnessLayer.clsDetainLicenses.GetAllDetainedLicenses().DefaultView;

            dvgDetained.DataSource = _dvDetained;

            cbFilter.SelectedIndex = 0;

            lblPeopleRecords.Text = dvgDetained.Rows.Count.ToString();

            UpdateReleaseOption();
        }

        private void LoadFormData()
        {
            _dvDetained =
                DVLD_BuisnessLayer.clsDetainLicenses.GetAllDetainedLicenses().DefaultView;

            dvgDetained.DataSource = _dvDetained;

            lblPeopleRecords.Text =
                _dvDetained.Count.ToString();

            UpdateReleaseOption() ;
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.SelectedIndex == 0)
            {
                tbFilter.Visible = false;
                cbIsReleased.Visible = false;
                return;
            }
            else if (cbFilter.SelectedIndex == 2)
            {
                tbFilter.Clear();

                tbFilter.Visible = false;
                cbIsReleased.Visible = true;
                cbIsReleased.SelectedIndex = 0;
            }
            else
            {
                tbFilter.Visible = true;
                cbIsReleased.Visible = false;
            }
        }

        public void ApplyFilter(string Text, string FilterBy)
        {
            if (FilterBy == "NationalNo"|| FilterBy == "FullName")
            {
                _dvDetained.RowFilter = $"[{FilterBy}] LIKE '{Text}%'";
            }
            else
            {
                _dvDetained.RowFilter = $"[{FilterBy}] = {Text}";
            }
        }

        private void tbFilter_TextChanged(object sender, EventArgs e)
        {
            if (tbFilter.Text == "")
            {
                _dvDetained.RowFilter = "";
                return;
            }

            ApplyFilter(tbFilter.Text.ToString(), cbFilter.SelectedItem.ToString());
        }
        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
            string value = cbIsReleased.SelectedItem.ToString();

            if (value == "Yes")
                value = "True";
            else
                value = "False";

            ApplyFilter(value, cbFilter.SelectedItem.ToString());
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            frmDetainLicenses frm = new frmDetainLicenses();

            frm.Detain += Frm_Detain;

            frm.ShowDialog();
        }

        private void Frm_Detain(int LicenseID)
        {
            LoadFormData();
        }

        private void btnReleaseLicense_Click(object sender, EventArgs e)
        {
            frmRealeaseLicense frm = new frmRealeaseLicense();

            frm.Release += Frm_Release;

            frm.ShowDialog();
        }

        private void Frm_Release(int obj)
        {
            LoadFormData();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsLocalLicenses License = clsLocalLicenses.FindByID(Convert.ToInt32(dvgDetained.CurrentRow.Cells[1].Value));

            Form frm = new frmPersonDetails(License.Driver.PersonID);

            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmLicenseInfo(Convert.ToInt32(dvgDetained.CurrentRow.Cells[1].Value));

            frm.ShowDialog();
        }

        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsLocalLicenses License = clsLocalLicenses.FindByID(Convert.ToInt32(dvgDetained.CurrentRow.Cells[1].Value));

            Form frm = new frmLicensecHestory(License.DriverID);

            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRealeaseLicense frm = new frmRealeaseLicense();

            frm.LoadFormInfo(Convert.ToInt32(dvgDetained.CurrentRow.Cells[1].Value));

            frm.Release += Frm_Release;

            frm.ShowDialog();
        }

        private void dvgDetained_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dvgDetained.ClearSelection();

                dvgDetained.Rows[e.RowIndex].Selected = true;

                dvgDetained.CurrentCell = dvgDetained.Rows[e.RowIndex].Cells[0];

                UpdateReleaseOption();
            }
        }
    }
}
