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
        private DataTable _dtDetained;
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

            _dtDetained = DVLD_BuisnessLayer.clsDetainLicenses.GetAllDetainedLicenses();

            dvgDetained.DataSource = _dtDetained;

            cbFilter.SelectedIndex = 0;

            lblPeopleRecords.Text = _dtDetained.Rows.Count.ToString();

            UpdateReleaseOption();
        }

        private void LoadFormData()
        {
            _dtDetained =
                DVLD_BuisnessLayer.clsDetainLicenses.GetAllDetainedLicenses();

            dvgDetained.DataSource = _dtDetained;

            ApplyFilter();

            lblPeopleRecords.Text =
                _dtDetained.DefaultView.Count.ToString();

            UpdateReleaseOption() ;
        }
        private void ApplyFilter()
        {
            string FilterColumn = "";

            switch (cbFilter.Text)
            {
                case "Detain ID":
                    FilterColumn = "DetainID";
                    break;

                case "Is Released":
                    FilterColumn = "IsReleased";
                    break;

                case "National No.":
                    FilterColumn = "NationalNo";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                case "Release Application ID":
                    FilterColumn = "ReleaseAppID";
                    break;
            }

            if (FilterColumn == "")
            {
                _dtDetained.DefaultView.RowFilter = "";
            }
            else if (FilterColumn == "IsReleased")
            {
                if (cbIsReleased.Text == "Yes")
                {
                    _dtDetained.DefaultView.RowFilter = "[IsReleased] = true";
                }
                else if (cbIsReleased.Text == "No")
                {
                    _dtDetained.DefaultView.RowFilter = "[IsReleased] = false";
                }
                else
                {
                    _dtDetained.DefaultView.RowFilter = "";
                }
            }
            else if (FilterColumn == "DetainID" ||
                     FilterColumn == "ReleaseAppID")
            {
                if (int.TryParse(tbFilter.Text, out int ID))
                {
                    _dtDetained.DefaultView.RowFilter =
                        $"[{FilterColumn}] = {ID}";
                }
                else
                {
                    _dtDetained.DefaultView.RowFilter = "";
                }
            }
            else
            {
                _dtDetained.DefaultView.RowFilter =
                    $"[{FilterColumn}] LIKE '%{tbFilter.Text.Replace("'", "''")}%'";
            }

            dvgDetained.DataSource = _dtDetained.DefaultView;

            lblPeopleRecords.Text =
                _dtDetained.DefaultView.Count.ToString();
        }



        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (cbFilter.Text == "None")
            {
                cbIsReleased.Visible = false;
                tbFilter.Visible = false;

                tbFilter.Clear();
            }
            else if (cbFilter.Text == "Is Released")
            {
                cbIsReleased.Visible = true;
                tbFilter.Visible = false;

                cbIsReleased.SelectedIndex = 0;
            }

            else
            {
                cbIsReleased.Visible = false;
                tbFilter.Visible = true;

                tbFilter.Clear();

            }

                ApplyFilter();
        }

        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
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

        private void tbFilter_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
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
