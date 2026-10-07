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
    public partial class frmManageUsers : Form
    {
        public frmManageUsers()
        {
            InitializeComponent();

            cbUsersFilter.SelectedIndex = 0;

            tbUsersFilter.Visible = false;
            cbIsActive.Visible = false;

            lblUsersRecords.Text = dataGridView2.RowCount.ToString();
        }

        enum enFilterMode
        {
            UserID = 0, PersonID = 1, UserName = 2, FullName = 3, IsActive = 4
        };

        enFilterMode enFilter = enFilterMode.UserID;

        private void UsersRefresh()
        {
            dataGridView2.DataSource = DVLD_BuisnessLayer.clsUser.GetAllUsers();
            lblUsersRecords.Text = dataGridView2.RowCount.ToString();
        }

        private void ShowTextFilter()
        {
            tbUsersFilter.Visible = true;
            cbIsActive.Visible = false;
        }

        private void ShowIsActiveFilter()
        {
            tbUsersFilter.Visible = false;
            cbIsActive.Visible = true;
        }

        private void HideAllFilters()
        {
            tbUsersFilter.Visible = false;
            cbIsActive.Visible = false;
        }

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            dataGridView2.DataSource = DVLD_BuisnessLayer.clsUser.GetAllUsers();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbUsersFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbUsersFilter.SelectedIndex)
            {
                case 0:

                    UsersRefresh();

                    HideAllFilters();

                    break;

                case 1:

                    enFilter = enFilterMode.UserID;

                    ShowTextFilter();

                    break;

                case 2:

                    enFilter = enFilterMode.PersonID;

                    ShowTextFilter();

                    break;

                case 3:

                    enFilter = enFilterMode.UserName;

                    ShowTextFilter();

                    break;

                case 4:

                    enFilter = enFilterMode.FullName;

                    ShowTextFilter();

                    break;

                case 5:

                    enFilter = enFilterMode.IsActive;

                    ShowIsActiveFilter();

                    break;
            }
        }

        private void tbUsersFilter_TextChanged(object sender, EventArgs e)
        {
            switch (enFilter)
            {
                case enFilterMode.UserID:

                if (int.TryParse(tbUsersFilter.Text, out int UserID))
                    dataGridView2.DataSource = clsUser.FilterbyUserID(UserID);

                break;

            case enFilterMode.PersonID:

                if (int.TryParse(tbUsersFilter.Text, out int PersonID))
                    dataGridView2.DataSource = clsUser.FilterbyPersonID(PersonID);

                break;

            case enFilterMode.UserName:

                dataGridView2.DataSource = clsUser.FilterbyUserName(tbUsersFilter.Text);
                break;

            case enFilterMode.FullName:

                dataGridView2.DataSource = clsUser.FilterbyFullName(tbUsersFilter.Text);
                break;

            }
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbIsActive.SelectedIndex == 0)
            {
                UsersRefresh();
            }
            else
                dataGridView2.DataSource = clsUser.FilterbyIsActive(cbIsActive.Text);
        }

        private void dataGridView2_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dataGridView2.ClearSelection();

                dataGridView2.Rows[e.RowIndex].Selected = true;

                dataGridView2.CurrentCell = dataGridView2.Rows[e.RowIndex].Cells[0];

            }
        }
        private void deletePersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this User?", "Confirm Delete",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);


            if (result == DialogResult.Yes)
            {
                if (DVLD_BuisnessLayer.clsUser.Delete(Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value)))
                    MessageBox.Show("User deleted Succesfully", "Succesfull", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("This User Could Not be deleted,it may be linked to other records in the System ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                UsersRefresh();
            }

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmUserDetails(Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value));

            frm.ShowDialog();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmChangePassword(Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value));

            frm.ShowDialog();

        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddEditUser(-1);
            frm.ShowDialog();

            UsersRefresh();

        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddEditUser(-1);
            frm.ShowDialog();

            UsersRefresh();
        }

        private void editPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddEditUser(Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value));

            frm.ShowDialog();

            UsersRefresh();
        }

        private void frmManageUsers_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure You Want to Close?", "Confirm",
               MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;

            }
        }
    }
}
