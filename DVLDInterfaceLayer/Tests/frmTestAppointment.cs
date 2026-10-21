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
    public partial class frmTestAppointment : Form
    {
        private int _LocalDrivingLicenseID;

        private int _TestTypeID;

        private int _CreatedUserID;
        public frmTestAppointment(int LocalDrivingLicenseID,int TestTypeID,int CreatedUserID)
        {
            InitializeComponent();

            _LocalDrivingLicenseID = LocalDrivingLicenseID;
            _TestTypeID = TestTypeID;
            _CreatedUserID = CreatedUserID;

            ctrlApplicationDetails1.LoadInfo(LocalDrivingLicenseID);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex < tabControl1.TabCount - 1)
                tabControl1.SelectedIndex++;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void VisionTestSetup()
        {
            this.Text = "Vision Test Appointments";
            lblTestAppointments.Text = "Vision Test Appointments";
            pbAppointment.Image = Properties.Resources.eye__1_;
            dvgAppointments.DataSource = DVLD_BuisnessLayer.clsTestAppointments.GetAppointmentsByLocalLicenseIDAndTestTypeID(_LocalDrivingLicenseID,_TestTypeID);

        }

        private void WrittenTestSetup()
        {
            this.Text = "Written Test Appointments";
            lblTestAppointments.Text = "Written Test Appointments";
            pbAppointment.Image = Properties.Resources.pen__1___1_;
            dvgAppointments.DataSource = DVLD_BuisnessLayer.clsTestAppointments.GetAppointmentsByLocalLicenseIDAndTestTypeID(_LocalDrivingLicenseID, _TestTypeID);


        }

        private void StrretTestSetup()
        {
            this.Text = "Street Test Appointments";
            lblTestAppointments.Text = "Street Test Appointments";
            pbAppointment.Image = Properties.Resources.sports_car__1___1_;
            dvgAppointments.DataSource = DVLD_BuisnessLayer.clsTestAppointments.GetAppointmentsByLocalLicenseIDAndTestTypeID(_LocalDrivingLicenseID, _TestTypeID);

        }

        private void DVGSetup()
        {
            dvgAppointments.AutoGenerateColumns = true;

            dvgAppointments.Columns["TestAppointmentID"].HeaderText = "Test Appointment ID";

            dvgAppointments.Columns["AppointmentDate"].HeaderText = "Appointment Date";

            dvgAppointments.Columns["PaidFees"].HeaderText = "Paid Fees";

            dvgAppointments.Columns["IsLocked"].HeaderText = "Is Locked";

            lblPeopleRecords.Text = dvgAppointments.RowCount.ToString();

        }



        private void SetupFormByTestType()
        {
            switch (_TestTypeID)
            {

                case 1:
                    VisionTestSetup();
                    break;

                case 2:
                    WrittenTestSetup(); 
                    break;

                case 3:
                    StrretTestSetup();
                    break;
            }
        }

        private void CheckTestAppointmentStatus()
        {
            if (dvgAppointments.CurrentRow == null)
                return;

            int TestAppointmentID =
                Convert.ToInt32(dvgAppointments.CurrentRow.Cells[0].Value);

            clsTestAppointments Appointment =
                clsTestAppointments.FindAppointmentByID(TestAppointmentID);

            if (Appointment == null)
                return;

            TakeTestToolStripMenuItem.Enabled = !Appointment.IsLocked;
        }
        private void frmTestAppointment_Load(object sender, EventArgs e)
        {
            SetupFormByTestType();
            DVGSetup();
        }

       public event Action AppointmentsUpdated;
        private void LoadAppointments()
        {
            dvgAppointments.DataSource =
                clsTestAppointments.GetAppointmentsByLocalLicenseIDAndTestTypeID(
                    _LocalDrivingLicenseID,
                    _TestTypeID);

            lblPeopleRecords.Text = dvgAppointments.RowCount.ToString();

            AppointmentsUpdated?.Invoke();

        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            if (clsTestAppointments.IsThereActiveAppointment(
                _LocalDrivingLicenseID, _TestTypeID))
            {
                MessageBox.Show(
                    "Person Already have active appointment for this Test, You cannot add a new Appointment",
                    "Cannot Add",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (clsTests.IsTestPassed(_LocalDrivingLicenseID, _TestTypeID))
            {
                MessageBox.Show(
                    "Person Already Pass this test, you cannot Add a new Appointment",
                    "Cannot Add",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            bool IsRetake = clsTests.IsTestFailed(
                _LocalDrivingLicenseID, _TestTypeID);

            Form frm = new frmScheduleTest(
                -1,
                _LocalDrivingLicenseID,
                _TestTypeID,
                _CreatedUserID,
                IsRetake);

            frm.ShowDialog();
            LoadAppointments();
        }

        private void dvgAppointments_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dvgAppointments.ClearSelection();

                dvgAppointments.Rows[e.RowIndex].Selected = true;

                dvgAppointments.CurrentCell = dvgAppointments.Rows[e.RowIndex].Cells[0];

                CheckTestAppointmentStatus();

            }
        }

        private void RescheduleTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int AppointmentID = Convert.ToInt32(dvgAppointments.CurrentRow.Cells[0].Value);

            bool IsRetake = clsTests.IsTestFailed(
                _LocalDrivingLicenseID, _TestTypeID);

            Form frm = new frmScheduleTest(
                AppointmentID,
                _LocalDrivingLicenseID,
                _TestTypeID,
                _CreatedUserID,
                IsRetake);

            frm.ShowDialog();

            LoadAppointments();

        }

        private void TakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppointmentID = Convert.ToInt32(dvgAppointments.CurrentRow.Cells[0].Value);

            frmTakeTest frm = new frmTakeTest(AppointmentID,_LocalDrivingLicenseID,_TestTypeID, _CreatedUserID);

            frm.TestSaved += LoadAppointments;
            frm.ShowDialog();

        }
    }
}
