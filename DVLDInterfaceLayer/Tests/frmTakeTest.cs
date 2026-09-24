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
    public partial class frmTakeTest : Form
    {
        private int _TestAppointmentID;
        private int _TestTypeID;
        private int _LocalDrivingLicenseID;
        private int _CreatedByUserID;

        public frmTakeTest(int TestAppointmentID, int LocalDrivingLicenseID, int TestTypeID, int CreatedByUserID)
        {
            InitializeComponent();

            _TestAppointmentID = TestAppointmentID;
            _LocalDrivingLicenseID = LocalDrivingLicenseID;
            _TestTypeID = TestTypeID;
            _CreatedByUserID = CreatedByUserID;
        }

        private string TestTitle;
        private void VisionTestSetup(clsTestTypes Type)
        {
            TestTitle = " Vision Test";
            pbAppointment.Image = Properties.Resources.eye__1_;

            lblFees.Text = Type.Fees.ToString();

        }

        private void WrittenTestSetup(clsTestTypes Type)
        {
            TestTitle = "Written Test";
            pbAppointment.Image = Properties.Resources.pen__1___1_;

            lblFees.Text = Type.Fees.ToString();


        }

        private void StrretTestSetup(clsTestTypes Type)
        {
            TestTitle = " Street Test";
            pbAppointment.Image = Properties.Resources.sports_car__1___1_;


            lblFees.Text = Type.Fees.ToString();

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

            clsTestAppointments Appointment = clsTestAppointments.FindAppointmentByID(_TestAppointmentID);

            if (Appointment == null)
                return;

            lblDate.Text = Appointment.AppointemtDate.ToString();

            rbPass.Checked = true;
        }

        private void SetupFormByTestType()
        {
            clsTestTypes Type = clsTestTypes.FindbyID(_TestTypeID);

            if (Type == null)
                return;

            switch (_TestTypeID)
            {

                case 1:
                    VisionTestSetup(Type);
                    break;

                case 2:
                    WrittenTestSetup(Type);
                    break;

                case 3:
                    StrretTestSetup(Type);
                    break;
            }
        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            SetupFormByTestType();
            LoadData();
        }

        private bool _IsSaved = false;

        public event Action TestSaved;
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                               "Are you sure you want to save ? , After that you cannot change the results",
                               "Confirm Saving",
                               MessageBoxButtons.YesNo,
                               MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            string Notes = tbNotes.Text;

            bool TestResult = false;

            if (rbPass.Checked)
                TestResult = true;

            else
                TestResult = false;


            clsTests Test = new clsTests();

            Test.TestAppointmentID = _TestAppointmentID;
            Test.TestResult = TestResult;
            Test.Notes = Notes;
            Test.CreatedByUserID = _CreatedByUserID;

            if (Test.TakeTest())
            {

                clsTestAppointments Appointment = clsTestAppointments.FindAppointmentByID(_TestAppointmentID);

                if (Appointment != null)
                {
                    Appointment.UpdateIsLocked(true);
                }

                _IsSaved = true;

                TestSaved?.Invoke();

                MessageBox.Show("Data Saved Succesfully", "Succesfull", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    }
