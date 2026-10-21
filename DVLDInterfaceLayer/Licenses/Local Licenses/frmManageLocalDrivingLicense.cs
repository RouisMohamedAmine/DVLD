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
using static DVLD_BuisnessLayer.clsApplications;

namespace DVLDInterfaceLayer
{
    public partial class frmManageLocalDrivingLicense : Form
    {
        public frmManageLocalDrivingLicense()
        {
            InitializeComponent();


            cbFilter.SelectedIndex = 0;

            tbFilter.Visible = false;
            cbStatus.Visible = false;

        }

        enum enFilterMode
        {
            ID = 0, NationalNO = 1, FN = 2, Status = 3
        };

        enFilterMode enFilter = enFilterMode.ID;

        private void frmManageLocalDrivingLicense_Load(object sender, EventArgs e)
        {
            dgvLocalLicenseApps.DataSource = DVLD_BuisnessLayer.clsLocalDrivingLicenceApp.GetAllLocalLicenses();

            dgvLocalLicenseApps.Columns[0].FillWeight = 60;
            dgvLocalLicenseApps.Columns[1].FillWeight = 230;
            dgvLocalLicenseApps.Columns[2].FillWeight = 60;
            dgvLocalLicenseApps.Columns[3].FillWeight = 230;
            dgvLocalLicenseApps.Columns[4].FillWeight = 120;
            dgvLocalLicenseApps.Columns[5].FillWeight = 50;
            dgvLocalLicenseApps.Columns[6].FillWeight = 100;

            lblPeopleRecords.Text = dgvLocalLicenseApps.RowCount.ToString();

        }

        private void RefreshTable()
        {
            dgvLocalLicenseApps.DataSource = DVLD_BuisnessLayer.clsLocalDrivingLicenceApp.GetAllLocalLicenses();

            lblPeopleRecords.Text = dgvLocalLicenseApps.RowCount.ToString();

        }


        private void btnAddDriverLicense_Click(object sender, EventArgs e)
        {

            frmNewLocalDrivingLicenceApplication frm = new frmNewLocalDrivingLicenceApplication(-1);

            frm.NewLocalLicenseSave += RefreshTable;

            frm.ShowDialog();


        }

        private void ShowTextFilter()
        {
            tbFilter.Visible = true;
            cbStatus.Visible = false;
        }

        private void ShowStatusFilter()
        {
            tbFilter.Visible = false;
            cbStatus.Visible = true;
        }

        private void HideAllFilters()
        {
            tbFilter.Visible = false;
            cbStatus.Visible = false;
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbFilter.SelectedIndex)
            {
                case 0:

                    RefreshTable();

                    HideAllFilters();

                    break;

                case 1:

                    enFilter = enFilterMode.ID;

                    ShowTextFilter();

                    break;

                case 2:

                    enFilter = enFilterMode.NationalNO;

                    ShowTextFilter();

                    break;

                case 3:

                    enFilter = enFilterMode.FN;

                    ShowTextFilter();

                    break;

                case 4:

                    enFilter = enFilterMode.Status;

                    ShowStatusFilter();

                    break;
            }

        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvLocalLicenseApps.DataSource = clsLocalDrivingLicenceApp.FilterbyStatus(cbStatus.Text);
        }

        private void tbFilter_TextChanged(object sender, EventArgs e)
        {
            switch (enFilter)
            {
                case enFilterMode.ID:

                    if (int.TryParse(tbFilter.Text, out int ID))
                        dgvLocalLicenseApps.DataSource = clsLocalDrivingLicenceApp.FilterbyID(ID);

                    break;

                case enFilterMode.NationalNO:

                    dgvLocalLicenseApps.DataSource = clsLocalDrivingLicenceApp.FilterbyNationalNumber(tbFilter.Text);
                    break;

                case enFilterMode.FN:

                    dgvLocalLicenseApps.DataSource = clsLocalDrivingLicenceApp.FilterbyFullName(tbFilter.Text);
                    break;
            }
        }

        private void dgvLocalLicenseApps_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvLocalLicenseApps.ClearSelection();

                dgvLocalLicenseApps.Rows[e.RowIndex].Selected = true;

                dgvLocalLicenseApps.CurrentCell = dgvLocalLicenseApps.Rows[e.RowIndex].Cells[0];

                UpdateApplicationActions();

            }
        }

        private void editLicenseAppToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsUser User = clsUser.FindbyID(clsGlobal.CurrentUser.UserID);

            frmNewLocalDrivingLicenceApplication frm = new frmNewLocalDrivingLicenceApplication(Convert.ToInt32(dgvLocalLicenseApps.CurrentRow.Cells[0].Value));

            frm.NewLocalLicenseSave += RefreshTable;

            frm.ShowDialog();
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to Cancel this Application?", "Confirm Canceling",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            clsLocalDrivingLicenceApp LocalDrivingLicence;

            if (result == DialogResult.Yes)
            {
                LocalDrivingLicence = clsLocalDrivingLicenceApp.FindByID((Convert.ToInt32(dgvLocalLicenseApps.CurrentRow.Cells[0].Value)));

                if (DVLD_BuisnessLayer.clsApplications.CancelApplication(LocalDrivingLicence.ApplicationID))
                {
                    MessageBox.Show("Application Canceled Succesfully", "Succesfull", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }

            RefreshTable();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmShowApplicationDetails(Convert.ToInt32(dgvLocalLicenseApps.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }

        private void deletePersonToolStripMenuItem_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to delete this Application?", "Confirm Delete",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            clsLocalDrivingLicenceApp LocalDrivingLicence;

            if (result == DialogResult.Yes)
            {
                LocalDrivingLicence = clsLocalDrivingLicenceApp.FindByID((Convert.ToInt32(dgvLocalLicenseApps.CurrentRow.Cells[0].Value)));

                if (DVLD_BuisnessLayer.clsLocalDrivingLicenceApp.DeleteLocalLicenseApp(LocalDrivingLicence.ID))
                {
                    if (DVLD_BuisnessLayer.clsApplications.DeleteApplication(LocalDrivingLicence.ApplicationID))
                    {
                        MessageBox.Show("Application deleted Succesfully", "Succesfull", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
                else
                    MessageBox.Show("This Application Could Not be deleted,it may be linked to other records in the System ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            RefreshTable();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManageLocalDrivingLicense_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure You Want to Close?", "Confirm",
               MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;

            }
        }

        private void UpdateTestsState()
        {
            int LocalDrivingLicenseID = Convert.ToInt32(dgvLocalLicenseApps.CurrentRow.Cells[0].Value);

            ScheduleTestsToolStripMenuItem.Enabled = true;
            scheduleVisionTestToolStripMenuItem.Enabled = true;
            scheduleWritenTestToolStripMenuItem.Enabled = true;
            scheduleStreetTestToolStripMenuItem.Enabled = true;

            IssueDLToolStripMenuItem.Enabled = false;
            showLicensesToolStripMenuItem.Enabled = false;



            if (DVLD_BuisnessLayer.clsTests.IsTestPassed(LocalDrivingLicenseID, 3))
            {
                ScheduleTestsToolStripMenuItem.Enabled = false;
                IssueDLToolStripMenuItem.Enabled = true;
            }

            else if (DVLD_BuisnessLayer.clsTests.IsTestPassed(LocalDrivingLicenseID,2))
            {
                scheduleVisionTestToolStripMenuItem.Enabled = false;
                scheduleWritenTestToolStripMenuItem.Enabled = false;
                scheduleStreetTestToolStripMenuItem.Enabled = true;

            }

            else if (DVLD_BuisnessLayer.clsTests.IsTestPassed(LocalDrivingLicenseID, 1))
            {
                scheduleVisionTestToolStripMenuItem.Enabled = false;
                scheduleWritenTestToolStripMenuItem.Enabled = true;
                scheduleStreetTestToolStripMenuItem.Enabled = false;
            }

            else
            {
                scheduleVisionTestToolStripMenuItem.Enabled = true;
                scheduleWritenTestToolStripMenuItem.Enabled = false;
                scheduleStreetTestToolStripMenuItem.Enabled = false;
            }

        }

        private void ResetApplicationActions()
        {
            showDetailsToolStripMenuItem.Enabled = true;
            editLicenseAppToolStripMenuItem.Enabled = true;
            cancelApplicationToolStripMenuItem.Enabled = true;
            deletePersonToolStripMenuItem.Enabled = true;
            ScheduleTestsToolStripMenuItem.Enabled = true;
            IssueDLToolStripMenuItem.Enabled = true;
            showLicensesToolStripMenuItem.Enabled = true;
            showPersonLicenseHistoryToolStripMenuItem.Enabled = true;

        }
        private void UpdateApplicationActions()
        {
            ResetApplicationActions();
            UpdateTestsState();

            int LocalDrivingLicenseID = Convert.ToInt32(dgvLocalLicenseApps.CurrentRow.Cells[0].Value);

            clsLocalDrivingLicenceApp LocalDrivingLicenseApp = clsLocalDrivingLicenceApp.FindByID(LocalDrivingLicenseID);

            if (LocalDrivingLicenseApp == null)
                return;

            if ((enApplicationStatus)LocalDrivingLicenseApp.Application.AppStatus == enApplicationStatus.Cancelled)
            {
                editLicenseAppToolStripMenuItem.Enabled = false;
                cancelApplicationToolStripMenuItem.Enabled = false;
                ScheduleTestsToolStripMenuItem.Enabled = false;
                IssueDLToolStripMenuItem.Enabled = false;
                showLicensesToolStripMenuItem.Enabled = false;

                return;
            }

            else if ((enApplicationStatus) LocalDrivingLicenseApp.Application.AppStatus == enApplicationStatus.Completed)
            {
                editLicenseAppToolStripMenuItem.Enabled = false;
                cancelApplicationToolStripMenuItem.Enabled = false;
                deletePersonToolStripMenuItem.Enabled = false;
                ScheduleTestsToolStripMenuItem.Enabled = false;
                IssueDLToolStripMenuItem.Enabled = false;
                showLicensesToolStripMenuItem.Enabled = true;

                return;
            }

        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        { 

            int LocalDrivingLicenseID = Convert.ToInt32(dgvLocalLicenseApps.CurrentRow.Cells[0].Value);

            frmTestAppointment frm = new frmTestAppointment(LocalDrivingLicenseID,1, clsGlobal.CurrentUser.UserID);

            frm.AppointmentsUpdated += RefreshTable;

            frm.ShowDialog();


        }

        private void scheduleWritenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseID = Convert.ToInt32(dgvLocalLicenseApps.CurrentRow.Cells[0].Value);

            frmTestAppointment frm = new frmTestAppointment(LocalDrivingLicenseID, 2 , clsGlobal.CurrentUser.UserID);

            frm.AppointmentsUpdated += RefreshTable;

            frm.ShowDialog();


        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseID = Convert.ToInt32(dgvLocalLicenseApps.CurrentRow.Cells[0].Value);

            frmTestAppointment frm = new frmTestAppointment(LocalDrivingLicenseID, 3, clsGlobal.CurrentUser.UserID);

            frm.AppointmentsUpdated += RefreshTable;

            frm.ShowDialog();

        }

        private void IssueDLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseID = Convert.ToInt32(dgvLocalLicenseApps.CurrentRow.Cells[0].Value);

            frmIssueFirstTime frm = new frmIssueFirstTime(LocalDrivingLicenseID);

            frm.Issued += RefreshTable;

            frm.ShowDialog();
        }

        private void ScheduleTestsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void showLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenceApp localDrivingLicenceApp = clsLocalDrivingLicenceApp.FindByID(Convert.ToInt32(dgvLocalLicenseApps.CurrentRow.Cells[0].Value));

            clsLocalLicenses License = clsLocalLicenses.FindByAppID(localDrivingLicenceApp.ApplicationID);

            Form frm = new frmLicenseInfo(License.ID);
            frm.ShowDialog();

        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenceApp localDrivingLicenceApp =
                clsLocalDrivingLicenceApp.FindByID(
                    Convert.ToInt32(dgvLocalLicenseApps.CurrentRow.Cells[0].Value));

            clsLocalLicenses LocalLicense =
                clsLocalLicenses.FindByAppID(
                    localDrivingLicenceApp.ApplicationID);

            if (LocalLicense == null)
                MessageBox.Show("Tis Person does not have any Licence History  ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return;

            frmLicensecHestory frm =
                new frmLicensecHestory(LocalLicense.DriverID);

            frm.ShowDialog();
        }

    }
    }
