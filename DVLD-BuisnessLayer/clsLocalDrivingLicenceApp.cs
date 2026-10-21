using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsLocalDrivingLicenceApp
    {
        public enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;
        public int ID { get; set; }
        public int ApplicationID { get; set; }
        public int LicenseClassID { get; set; }
        public clsApplications Application { get; set; }
        public clsLicenceClasses LicenceClasse { get; set; }

        public clsLocalDrivingLicenceApp()
        {
            this.ID = -1;
            this.ApplicationID = -1;
            this.LicenseClassID = -1;

            Mode = enMode.AddNew;

        }
        public clsLocalDrivingLicenceApp(int ID,int ApplcationID,int LicenseClassID)
        {
            this.ID = ID;
            this.ApplicationID = ApplcationID;
            this.LicenseClassID = LicenseClassID;

            Mode = enMode.Update;
        }

        public static DataTable GetAllLocalLicenses()
        {
            return DVLD_DataAccessLayer.clsLocalDrivingLicenceAppDataAccess.GetAllLicenses();
        }

        public static clsLocalDrivingLicenceApp FindByID(int ID)
        {

            int ApplicationID = -1, LicenseClassID = -1;

            clsLocalDrivingLicenceApp LDLApp;

            if (DVLD_DataAccessLayer.clsLocalDrivingLicenceAppDataAccess.FindbyID(ID, ref ApplicationID, ref LicenseClassID))
            {

                LDLApp = new clsLocalDrivingLicenceApp(ID, ApplicationID, LicenseClassID);

                LDLApp.Application = clsApplications.FindApplicationByID(ApplicationID);
                LDLApp.LicenceClasse = clsLicenceClasses.FindClassByID(LicenseClassID);

                return LDLApp;
            }

            else

                return null;
        }


        public static clsLocalDrivingLicenceApp FindByAppID(int ApplicationID)
        {

            int ID = -1, LicenseClassID = -1;

            clsLocalDrivingLicenceApp LDLApp;

            if (DVLD_DataAccessLayer.clsLocalDrivingLicenceAppDataAccess.FindbyAppID(ApplicationID, ref ID, ref LicenseClassID))
            {

                LDLApp = new clsLocalDrivingLicenceApp(ID, ApplicationID, LicenseClassID);

                LDLApp.Application = clsApplications.FindApplicationByID(ApplicationID);
                LDLApp.LicenceClasse = clsLicenceClasses.FindClassByID(LicenseClassID);

                return LDLApp;
            }

            else

                return null;
        }

        public static DataTable FilterbyID(int ID)
        {
            return DVLD_DataAccessLayer.clsLocalDrivingLicenceAppDataAccess.GetLicensebyID(ID);
        }

        public static DataTable FilterbyNationalNumber(string NationalNumber)
        {
            return DVLD_DataAccessLayer.clsLocalDrivingLicenceAppDataAccess.GetLicensebyNationalNumber(NationalNumber);
        }

        public static DataTable FilterbyFullName(string FullName)
        {
            return DVLD_DataAccessLayer.clsLocalDrivingLicenceAppDataAccess.GetLicensebyFullName(FullName);
        }

        public static DataTable FilterbyStatus(string status)
        {
            return DVLD_DataAccessLayer.clsLocalDrivingLicenceAppDataAccess.GetLicensebyStatus(status);
        }

        public static bool DeleteLocalLicenseApp(int LocalDrivingLicenseApplicationID)
        {
            return DVLD_DataAccessLayer.clsLocalDrivingLicenceAppDataAccess.Delete(LocalDrivingLicenseApplicationID);
        }


        private bool _AddNew()
        {
            this.ID = DVLD_DataAccessLayer.clsLocalDrivingLicenceAppDataAccess.AddNew(this.ApplicationID, this.LicenseClassID);

            return (this.ID != -1);
        }

        private bool _Update()
        {
            return DVLD_DataAccessLayer.clsLocalDrivingLicenceAppDataAccess.Update(this.ID,this.LicenseClassID);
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
