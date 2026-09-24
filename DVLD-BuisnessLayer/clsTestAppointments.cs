using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsTestAppointments
    {
        public enum enMode { AddNew = 0, Update = 1 };
        enMode Mode;
        public int ID {  get; set; }
        public int TestTypeID {  get; set; }
        public int LocalLicenseID {  get; set; }
        public DateTime AppointemtDate {  get; set; }
        public double PaidFees {  get; set; }
        public int CreatedByUserID {  get; set; }
        public bool IsLocked {  get; set; }
        public int? TestAppointmentAppID {  get; set; }
        public clsTestTypes TestType {  get; set; }
        public clsLocalDrivingLicenceApp LocalLicense {  get; set; }

        public clsApplications Application {  get; set; }

       public clsTestAppointments()
        {
            this.ID = -1;
            this.TestTypeID = -1;
            this.LocalLicenseID = -1;
            this.AppointemtDate= DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.IsLocked = false;
            this.TestAppointmentAppID = null;

            Mode = enMode.AddNew;

        }

        public clsTestAppointments(int ID,int TestTypeID,int LocalLicenseID,DateTime AppointmentDate,
                                     double PaidFees,int CreatedByUserID,bool IsLocked,int? TestAppointmentAppID)
        {
            this.ID = ID;
            this.TestTypeID = TestTypeID;
            this.LocalLicenseID = LocalLicenseID;
            this.AppointemtDate = AppointmentDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsLocked = IsLocked;
            this.TestAppointmentAppID = TestAppointmentAppID;

            Mode = enMode.Update;
        }

        public static clsTestAppointments FindAppointmentByID(int TestAppointmentID)
        {
            int LocalDrivingLicenseID = -1;
            int TestTypeID = -1;
            DateTime AppointmentDate = DateTime.Now;
            double PaidFees = 0;
            int CreatedByUserID = -1;
            bool IsLocked = false;
            int? TestAppointmentAppID = null;


            if (!DVLD_DataAccessLayer.clsTestAppointmentsDataAccess.FindAppointmentByID(TestAppointmentID, ref TestTypeID, ref LocalDrivingLicenseID, ref AppointmentDate,
                ref PaidFees, ref CreatedByUserID, ref IsLocked,ref TestAppointmentAppID))
                return null;

            clsTestAppointments Appointment = new clsTestAppointments(TestAppointmentID, TestTypeID, LocalDrivingLicenseID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked,TestAppointmentAppID);

            Appointment.TestType = clsTestTypes.FindbyID(TestTypeID);
            Appointment.LocalLicense = clsLocalDrivingLicenceApp.FindByID(LocalDrivingLicenseID);

            if (TestAppointmentAppID.HasValue)
                Appointment.Application = clsApplications.FindApplicationByID(TestAppointmentAppID.Value);

            return Appointment;

        }

        public static DataTable GetAppointmentsByLocalLicenseIDAndTestTypeID(int LocalLicenseID,int TestTypeID)
        {
            return DVLD_DataAccessLayer.clsTestAppointmentsDataAccess.GetAppointmentsByLocalDrivingLicenseIDAndTestTypeID(LocalLicenseID,TestTypeID);
        }

        public static bool IsThereActiveAppointment(int LocalLicenseID,int TestTypeID)
        {
            return DVLD_DataAccessLayer.clsTestAppointmentsDataAccess.IsThereActiveAppointment(LocalLicenseID, TestTypeID);
        }

        private bool _ScheduleAppointment()
        {
            this.ID = DVLD_DataAccessLayer.clsTestAppointmentsDataAccess.AddNew(this.TestTypeID, this.LocalLicenseID, this.AppointemtDate,
                                                                                this.PaidFees, this.CreatedByUserID, this.IsLocked,this.TestAppointmentAppID);

            return (this.ID != -1);
        }

        private bool _RescheduleAppointment()
        {
            return DVLD_DataAccessLayer.clsTestAppointmentsDataAccess.Update(this.ID, this.AppointemtDate);
        }

        public static bool IsAppointmentExist(int LocalLicenseID,int TestTypeID)
        {
            return clsTestAppointments.GetAppointmentsByLocalLicenseIDAndTestTypeID(LocalLicenseID, TestTypeID) != null;
        }

        public bool UpdateIsLocked(bool IsLocked)
        {
            return DVLD_DataAccessLayer.clsTestAppointmentsDataAccess
                .UpdateIsLocked(this.ID, IsLocked);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_ScheduleAppointment())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _RescheduleAppointment();

            }

            return false;

        }


    }
}
