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
    public partial class frmManageTestTypes : Form
    {
        public frmManageTestTypes()
        {
            InitializeComponent();
        }

        private void TestTypeRefresh()
        {
            dataGridView4.DataSource = DVLD_BuisnessLayer.clsTestTypes.GetAllTestTypes();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this .Close();
        }

        private void frmManageTestTypes_Load(object sender, EventArgs e)
        {
            dataGridView4.DataSource = DVLD_BuisnessLayer.clsTestTypes.GetAllTestTypes();

            lblRecords.Text = dataGridView4.RowCount.ToString();

            dataGridView4.Columns[0].FillWeight = 40;
            dataGridView4.Columns[1].FillWeight = 80;
            dataGridView4.Columns[2].FillWeight = 200;

        }

        private void dataGridView4_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dataGridView4.ClearSelection();

                dataGridView4.Rows[e.RowIndex].Selected = true;

                dataGridView4.CurrentCell = dataGridView4.Rows[e.RowIndex].Cells[0];

            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            int ID = Convert.ToInt32(dataGridView4.CurrentRow.Cells[0].Value);
            Form frm = new frmEditTestTypes(ID);
            frm.ShowDialog();

            TestTypeRefresh();
        }
    }
}
