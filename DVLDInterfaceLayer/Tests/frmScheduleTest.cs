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
    public partial class frmScheduleTest : Form
    {
        private int _TestAppointmentID;
        private int _TestTypeID;
        private int _LocalDrivingLicenseID;
        private int _CreatedByUserID;

        private bool IsRetake;

        enum enMode { AddNew = 0,Update = 1,Retake = 2};
        private enMode _Mode;
        public frmScheduleTest(int TestAppointmentID, int LocalDrivingLicenseID,int TestTypeID,int CreatedByUserID,bool IsRetake)
        {
            InitializeComponent();

            _TestAppointmentID = TestAppointmentID;
            _LocalDrivingLicenseID = LocalDrivingLicenseID;
            _TestTypeID = TestTypeID;
            _CreatedByUserID = CreatedByUserID;

            this.IsRetake = IsRetake;

            if (_TestAppointmentID != -1)
                _Mode = enMode.Update;
            else if (IsRetake)
                _Mode = enMode.Retake;
            else
                _Mode = enMode.AddNew;

        }

        private string TestTitle;
        private void VisionTestSetup(clsTestTypes Type,clsApplicationTypes Retake)
        {
            TestTitle = " Vision Test";
            pbAppointment.Image = Properties.Resources.eye__1_;

            lblFees.Text = Type.Fees.ToString();

            lblTotalFees.Text = (Retake.Fees + Type.Fees).ToString();

        }

        private void WrittenTestSetup(clsTestTypes Type, clsApplicationTypes Retake)
        {
            TestTitle = "Written Test";
            pbAppointment.Image = Properties.Resources.pen__1___1_;

            lblFees.Text = Type.Fees.ToString();

            lblTotalFees.Text = (Retake.Fees + Type.Fees).ToString();
        }

        private void StrretTestSetup(clsTestTypes Type, clsApplicationTypes Retake)
        {
            TestTitle = " Street Test";
            pbAppointment.Image = Properties.Resources.sports_car__1___1_;


            lblFees.Text = Type.Fees.ToString();

            lblTotalFees.Text = (Retake.Fees + Type.Fees).ToString();

        }

        private void LoadData()
        {
            lblID.Text = _LocalDrivingLicenseID.ToString();

            clsLocalDrivingLicenceApp LocalLicense = clsLocalDrivingLicenceApp.FindByID(_LocalDrivingLicenseID);

            if (LocalLicense == null)
                return;

            lblClass.Text = LocalLicense.LicenceClasse.Name;

            clsPerson Person = clsPerson.FindbyID(LocalLicense.Application.ApplicantPersonID);

            if (Person == null)
                return;

            lblName.Text = Person.FullName();

            lblTrial.Text = clsTests.GetTrails(_LocalDrivingLicenseID, _TestTypeID).ToString();

        }

        private void SetupFormByTestType()
        {
            clsTestTypes Type = clsTestTypes.FindbyID(_TestTypeID);

            clsApplicationTypes Retake = clsApplicationTypes.FindbyID(7);

            lblRAppFees.Text = Retake.Fees.ToString();

            if (Type == null)
                return;

            switch (_TestTypeID)
            {

                case 1:
                    VisionTestSetup(Type,Retake);
                    break;

                case 2:
                    WrittenTestSetup(Type,Retake);
                    break;

                case 3:
                    StrretTestSetup(Type,Retake);
                    break;
            }
        }

        private void SetupFormByMode()
        {
            dtpDate.MinDate = DateTime.Today;

            switch (_Mode)
            {
                case enMode.AddNew:

                    lblFormTitle.Text = "Schedule " + TestTitle;
                    dtpDate.Value = DateTime.Now;


                    break;

                case enMode.Update:
                    lblFormTitle.Text = "Reschedule " + TestTitle;

                    clsTestAppointments Appointment = clsTestAppointments.FindAppointmentByID(_TestAppointmentID);


                    if (Appointment == null)
                    {
                        MessageBox.Show("Appointment not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (IsRetake == true)
                    {
                        lblRTestAppID.Text = Appointment.TestAppointmentAppID.ToString();
                        gbRetakeTest.Enabled = true;
                    }


                    if (Appointment.IsLocked)
                    {
                        lblRescheduleValidation.Visible = true;

                        dtpDate.Value = Appointment.AppointemtDate;

                        dtpDate.Enabled = false;
                        btnSave.Enabled = false;

                        return;
                    }

                        dtpDate.Value = Appointment.AppointemtDate;

                    break;

                case enMode.Retake:

                    IsRetake = true;
                    lblFormTitle.Text = "Schedule Retake" + TestTitle;
                    gbRetakeTest.Enabled = true;
                    return;


            }
        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            SetupFormByTestType();
            LoadData();
            SetupFormByMode();
        }

        private bool _IsSaved = false;
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Are you sure you want to save this appointment?",
                "Confirm Saving",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            clsTestAppointments Appointment;

            if (_Mode == enMode.AddNew)
            {
                Appointment = new clsTestAppointments();

                Appointment.LocalLicenseID = _LocalDrivingLicenseID;
                Appointment.TestTypeID = _TestTypeID;
                Appointment.AppointemtDate = dtpDate.Value;
                Appointment.PaidFees = Convert.ToDouble(lblFees.Text);
                Appointment.CreatedByUserID = _CreatedByUserID;
                Appointment.IsLocked = false;
                Appointment.TestAppointmentAppID = null;
            }
            else if (_Mode == enMode.Retake) 
            {
                Appointment = new clsTestAppointments();

                Appointment.LocalLicenseID = _LocalDrivingLicenseID;
                Appointment.TestTypeID = _TestTypeID;
                Appointment.AppointemtDate = dtpDate.Value;
                Appointment.PaidFees = Convert.ToDouble(lblFees.Text);
                Appointment.CreatedByUserID = _CreatedByUserID;
                Appointment.IsLocked = false;

                clsLocalDrivingLicenceApp LocalLicense = clsLocalDrivingLicenceApp.FindByID(_LocalDrivingLicenseID);

                if (LocalLicense == null)
                    return;

                clsApplications OriginalApplication = clsApplications.FindApplicationByID(LocalLicense.ApplicationID);

                if(OriginalApplication == null) 
                    return;


                clsApplications RetakeApplication = new clsApplications();

                RetakeApplication.ApplicantPersonID = OriginalApplication.ApplicantPersonID;
                RetakeApplication.AppTypeID = 7;
                RetakeApplication.AppDate = DateTime.Now;
                RetakeApplication.AppStatus = 1;
                RetakeApplication.LastStatusDate = DateTime.Now;
                RetakeApplication.PaidFees = Convert.ToInt32(lblTotalFees.Text);
                RetakeApplication.CreatedByUserID = _CreatedByUserID;

                if (!RetakeApplication.Save())
                {
                    MessageBox.Show("Failed To Schedule Retake Test", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }

                Appointment.TestAppointmentAppID = RetakeApplication.AppID;
            }

                     else
            {
                Appointment = clsTestAppointments.FindAppointmentByID(_TestAppointmentID);

                if (Appointment == null)
                {
                    MessageBox.Show("Appointment not found.");
                    return;
                }

                Appointment.AppointemtDate = dtpDate.Value;
            }

            if (Appointment.Save())
            {
                _IsSaved = true;
          
                MessageBox.Show(
                    _Mode == enMode.AddNew
                        ? "Appointment scheduled successfully."
                        : "Appointment rescheduled successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                lblID.Text = Appointment.ID.ToString();
                lblRTestAppID.Text = Appointment.TestAppointmentAppID.ToString();

                this.Close();
            }

            else
            {
                MessageBox.Show(
                    "Failed to save appointment.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
