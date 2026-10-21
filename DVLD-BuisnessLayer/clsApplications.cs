using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
   public class clsApplications
    {
        public enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;
        public int AppID {  get; set; }
        public int ApplicantPersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime AppDate {  get; set; }
        public DateTime LastStatusDate { get; set; }
        public int AppTypeID {  get; set; }
        public int AppStatus {  get; set; }
        public double PaidFees {  get; set; }
        public clsPerson Person { get; set; }
        public clsUser User { get; set; }
        public clsApplicationTypes AppType {  get; set; }
       public enum enApplicationType
        {

          NewLocalDrivingLicense = 1,
          RenewDrivingLicense = 2,
          ReplacementLost = 3,
          ReplacementDamaged = 4,
          ReleaseDetainedLicense = 5,
          RetakeTest = 6,
          NewInternationalLicense = 7

        }

        public enum enApplicationStatus
        {
            New = 1,
            Cancelled = 2,
            Completed = 3
        }

        public clsApplications()
        {
            this.AppID = -1;
            this.ApplicantPersonID = -1; 
            this.CreatedByUserID = -1;
            this.AppTypeID = -1;
            this.AppDate = DateTime.Now;
            this.LastStatusDate = DateTime.Now;
            this.AppStatus = -1;
            this.PaidFees = -1;

            Mode = enMode.AddNew;
        }

        public clsApplications(int AppID, int ApplicantPersonID, int CreatedByUserID,int AppTypeID, DateTime AppDate,
                                DateTime LaststatusDate, int Appstatus, double PaidFees)
        {

            this.AppID = AppID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.CreatedByUserID = CreatedByUserID;
            this.AppTypeID = AppTypeID;
            this.AppDate = AppDate;
            this.LastStatusDate = LaststatusDate;
            this.AppStatus = Appstatus;
            this.PaidFees = PaidFees;

            Mode = enMode.Update;

        }

        public static clsApplications FindApplicationByID(int AppID)
        {

            int Appstatus = -1;
            DateTime AppDate = DateTime.Now , LastStatusDate = DateTime.Now;
            int ApplicantPersonID = -1, CreatedByUserID = -1, AppTypeID = -1;
            double PaidFees = 0;


            if (!DVLD_DataAccessLayer.clsApplicationsDataAccess.FindbyAppID(AppID, ref ApplicantPersonID, ref CreatedByUserID, ref AppTypeID,
               ref AppDate, ref LastStatusDate, ref Appstatus, ref PaidFees))
                return null;

            clsApplications App = new clsApplications(AppID, ApplicantPersonID, CreatedByUserID, AppTypeID, AppDate, LastStatusDate, Appstatus, PaidFees);

            App.Person = clsPerson.FindbyID(App.ApplicantPersonID);
            App.User = clsUser.FindbyID(App.CreatedByUserID);
            App.AppType = clsApplicationTypes.FindbyID(App.AppTypeID);

            return App;

        }

        public static clsApplications FindApplicationByPersonID(int PersonID)
        {

            int AppID = -1, Appstatus = -1;
            DateTime AppDate = DateTime.Now, LastStatusDate = DateTime.Now;
            int ApplicantPersonID = -1, CreatedByUserID = -1, AppTypeID = -1;
            double PaidFees = 0;


            if (!DVLD_DataAccessLayer.clsApplicationsDataAccess.FindbyPersonID(ApplicantPersonID , ref AppID, ref CreatedByUserID, ref AppTypeID,
               ref AppDate, ref LastStatusDate, ref Appstatus, ref PaidFees))
                return null;

            clsApplications App = new clsApplications(AppID, ApplicantPersonID, CreatedByUserID, AppTypeID, AppDate, LastStatusDate, Appstatus, PaidFees);

            App.Person = clsPerson.FindbyID(App.ApplicantPersonID);
            App.User = clsUser.FindbyID(App.CreatedByUserID);
            App.AppType = clsApplicationTypes.FindbyID(App.AppTypeID);

            return App;

        }

        public static bool IsActiveApplicationExists(int PersonID,int LicenseClassID)
        {
            return DVLD_DataAccessLayer.clsApplicationsDataAccess .IsActiveApplicationExists(PersonID,LicenseClassID,(int)enApplicationStatus.New,(int)enApplicationStatus.Completed);
        }

        public static bool DeleteApplication(int ApplicationID)
        {
            return DVLD_DataAccessLayer.clsApplicationsDataAccess.Delete(ApplicationID);
        }

        private bool _AddNew()
        {
            this.AppID = DVLD_DataAccessLayer.clsApplicationsDataAccess.AddNew(this.ApplicantPersonID, this.CreatedByUserID, this.AppTypeID,
                this.AppDate, this.LastStatusDate, this.AppStatus, this.PaidFees);

            return (this.AppID != -1);
        }

        private bool _Update()
        {
            return DVLD_DataAccessLayer.clsApplicationsDataAccess.Update(this.AppID, this.ApplicantPersonID, this.AppTypeID, this.LastStatusDate,
                                                                         this.AppStatus, this.PaidFees);
        }

        public static bool CancelApplication(int ApplicationID)
        {
            return (DVLD_DataAccessLayer.clsApplicationsDataAccess.UpdateStatus(ApplicationID, (int)enApplicationStatus.Cancelled)) ?
                   (DVLD_DataAccessLayer.clsApplicationsDataAccess.UpdateStatusDate(ApplicationID, DateTime.Now)):false;
        }

        public static bool UpdateStatus(int ApplicationID,int AppStatus)
        {
            return DVLD_DataAccessLayer.clsApplicationsDataAccess.UpdateStatus(ApplicationID, AppStatus);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _Update();

            }

            return false;
        }


    }
}
