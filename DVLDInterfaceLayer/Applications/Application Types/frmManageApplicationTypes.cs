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
    public partial class frmManageApplicationTypes : Form
    {
        public frmManageApplicationTypes()
        {
            InitializeComponent();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AppTypeRefresh()
        {
            dataGridView3.DataSource = DVLD_BuisnessLayer.clsApplicationTypes.GetAllAppTypes();
        }

        private void frmManageApplicationTypes_Load(object sender, EventArgs e)
        {
            dataGridView3.DataSource = DVLD_BuisnessLayer.clsApplicationTypes.GetAllAppTypes();

            dataGridView3.Columns[0].FillWeight = 60;
            dataGridView3.Columns[1].FillWeight = 200;
            dataGridView3.Columns[2].FillWeight = 60;

            lblRecords.Text = dataGridView3.RowCount.ToString();
        }

        private void dataGridView3_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dataGridView3.ClearSelection();

                dataGridView3.Rows[e.RowIndex].Selected = true;

                dataGridView3.CurrentCell = dataGridView3.Rows[e.RowIndex].Cells[0];

            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            int ID = Convert.ToInt32(dataGridView3.CurrentRow.Cells[0].Value);
            Form frm = new frmEditApplicationType(ID);
            frm.ShowDialog();

            AppTypeRefresh();
        }
    }
}
