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
    public partial class frmManageDrivers : Form
    {
        public frmManageDrivers()
        {
            InitializeComponent();
        }

        private DataTable _dtDrivers;

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManageDrivers_Load(object sender, EventArgs e)
        {
            _dtDrivers = DVLD_BuisnessLayer.clsDrivers.GetAllDrivers();

            dvgDrivers.DataSource = _dtDrivers;

            cbFilter.SelectedIndex = 0;

            lblPeopleRecords.Text = _dtDrivers.Rows.Count.ToString();
        }

        private void ApplyFilter()
        {
            string FilterColumn = "";

            switch (cbFilter.Text)
            {
                case "Driver ID":
                    FilterColumn = "Driver ID";
                    break;

                case "Person ID":
                    FilterColumn = "Person ID";
                    break;

                case "National No.":
                    FilterColumn = "NationalNo";
                    break;

                case "Full Name":
                    FilterColumn = "Full Name";
                    break;
            }

            if (FilterColumn == "")
            {
                _dtDrivers.DefaultView.RowFilter = "";
            }
            else if (FilterColumn == "Driver ID" ||
                     FilterColumn == "Person ID")
            {
                if (int.TryParse(tbFilter.Text, out int ID))
                    _dtDrivers.DefaultView.RowFilter =
                        $"[{FilterColumn}] = {ID}";
                else
                    _dtDrivers.DefaultView.RowFilter = "";
            }
            else
            {
                _dtDrivers.DefaultView.RowFilter = $"[{FilterColumn}] LIKE '%{tbFilter.Text.Replace("'", "''")}%'";
            }

            dvgDrivers.DataSource = _dtDrivers.DefaultView;

            lblPeopleRecords.Text = _dtDrivers.DefaultView.Count.ToString();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbFilter.SelectedIndex == 0)
                tbFilter.Visible = false;
            else
                tbFilter.Visible = true;

                tbFilter.Clear();

            ApplyFilter();
        }

        private void tbFilter_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void dvgDrivers_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dvgDrivers.ClearSelection();

                dvgDrivers.Rows[e.RowIndex].Selected = true;

                dvgDrivers.CurrentCell = dvgDrivers.Rows[e.RowIndex].Cells[0];

            }
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmPersonDetails(Convert.ToInt32(dvgDrivers.CurrentRow.Cells[1].Value));

            frm.ShowDialog();
        }

        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmLicensecHestory(Convert.ToInt32(dvgDrivers.CurrentRow.Cells[0].Value));

            frm.ShowDialog();
        }
    }
}
