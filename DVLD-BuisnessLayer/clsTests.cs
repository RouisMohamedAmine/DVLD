using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;

namespace DVLD_BuisnessLayer
{
    public class clsTests
    {
        public int ID {  get; set; }
        public int TestAppointmentID {  get; set; }
        public bool TestResult {  get; set; }
        public string Notes {  get; set; }
        public int CreatedByUserID {  get; set; }
        clsTestAppointments TestAppointment {  get; set; }

        public clsTests()
        {
            this.ID = -1;
            this.TestAppointmentID = -1;
            this.TestResult = false;
            this.Notes = "";
            this.CreatedByUserID = -1;
        }

        public clsTests(int ID, int TestAppointmentID, bool TestResult,string Notes,int CreatedByUserID)
        {
            this.ID = ID;
            this.TestAppointmentID = TestAppointmentID;
            this.TestResult = TestResult;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;
        }

        public static clsTests FindByID(int TestID)
        {
            int TestAppointmentID = -1;
            bool TestResult = false;
            string Notes = "";
            int CreatedByUserID = -1;

            if (!DVLD_DataAccessLayer.clsTestsDataAccess.FindByID(
                    TestID,
                    ref TestAppointmentID,
                    ref TestResult,
                    ref Notes,ref CreatedByUserID))
            {
                return null;
            }

            clsTests Test = new clsTests(
                TestID,
                TestAppointmentID,
                TestResult,
                Notes,
                CreatedByUserID

            );

            Test.TestAppointment = clsTestAppointments.FindAppointmentByID(TestAppointmentID);

            return Test;
        }

        public static int PassedTests(int LocalLicenseID)
        {
            return DVLD_DataAccessLayer.clsTestsDataAccess.GetPassedTestsByLocalDrivingLicenseID(LocalLicenseID);
        }
        public static int GetTrails(int LocalLicenseID,int TestTypeID)
        {
            return DVLD_DataAccessLayer.clsTestsDataAccess.GetFailedTestsByLocalDrivingLicenseID(LocalLicenseID, TestTypeID);
        }

        public static bool IsTestPassed(int LocalLicenseID,int TestTypeID)
        {
            return clsTestsDataAccess.IsTestPassed(LocalLicenseID, TestTypeID);
        }

        public static bool IsTestFailed(int LocalLicenseID, int TestTypeID)
        {
            return clsTestsDataAccess.IsTestFailed(LocalLicenseID, TestTypeID);
        }

        public bool TakeTest()
        {
            this.ID = DVLD_DataAccessLayer.clsTestsDataAccess.TakeTest(
              this.TestAppointmentID,
                this.TestResult,
                this.Notes,
                this.CreatedByUserID);

            return this.ID != -1;
        }

    }
}
