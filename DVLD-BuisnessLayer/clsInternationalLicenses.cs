using System;
using System.Collections.Generic;
using System.Data;
using System.Deployment.Internal;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsInternationalLicenses
    {
        public int ID {  get; set; }
        public int AppID {  get; set; }
        public int DriverID { get; set; }
        public int IssuedUsingLocalLicensesID {  get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive {  get; set; }
        public int CreatedByUserID {  get; set; }
        public clsApplications Application { get; set; }
        public clsDrivers Driver { get; set; }
        public clsLocalLicenses LocalLicenses { get; set; }
        public clsUser User { get; set; }

        public clsInternationalLicenses( int ID,  int AppID,  int DriverID, int IssuedUsingLocalLicensesID,
                                         DateTime IssueDate,DateTime ExpirationDate,bool IsActive, int CreatedByUserID)
        {
            this.ID = ID;
            this.AppID = AppID;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicensesID = IssuedUsingLocalLicensesID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;
        }

        public clsInternationalLicenses()
        {
            ID = -1;
            AppID = -1;
            DriverID = -1;
            IssuedUsingLocalLicensesID = -1;
            IssueDate = DateTime.Now;
            ExpirationDate = DateTime.Now;
            IsActive = false;
            CreatedByUserID = -1;
        }

        public static clsInternationalLicenses FindByID(int ID)
        {
            int AppID = -1;
            int DriverID = -1;
            int IssuedUsingLocalLicensesID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            bool IsActive = false;
            int CreatedByUserID = -1;

            if (!DVLD_DataAccessLayer.clsInternationalLicensesDataAccess.FindByID(
                ID,
                ref AppID,
                ref DriverID,
                ref IssuedUsingLocalLicensesID,
                ref IssueDate,
                ref ExpirationDate,
                ref IsActive,
                ref CreatedByUserID))
            {
                return null;
            }

            clsInternationalLicenses License =
                new clsInternationalLicenses(
                    ID,
                    AppID,
                    DriverID,
                    IssuedUsingLocalLicensesID,
                    IssueDate,
                    ExpirationDate,
                    IsActive,
                    CreatedByUserID);

            License.Application =
                clsApplications.FindApplicationByID(AppID);

            License.Driver =
                clsDrivers.FindDriverByID(DriverID);

            License.LocalLicenses =
                clsLocalLicenses.FindByID(IssuedUsingLocalLicensesID);

            License.User =
                clsUser.FindbyID(CreatedByUserID);

            return License;
        }

        public static DataTable GetAllInternationalLicenses()
        {
            return DVLD_DataAccessLayer.clsInternationalLicensesDataAccess.GetAllInternationalLicenses();
        }

        public static DataTable GetAllInternationalLicensesByDriverID(int DriverID)
        {
            return DVLD_DataAccessLayer.clsInternationalLicensesDataAccess.GetAllIntLicensesByDriverID(DriverID);
        }

        public static clsInternationalLicenses FindByAppID(int AppID)
        {
            int InternationalLicenseID = -1;
            int DriverID = -1;
            int IssuedUsingLocalLicensesID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            bool IsActive = false;
            int CreatedByUserID = -1;

            if (!DVLD_DataAccessLayer.clsInternationalLicensesDataAccess.FindByAppID(
                AppID,
                ref InternationalLicenseID,
                ref DriverID,
                ref IssuedUsingLocalLicensesID,
                ref IssueDate,
                ref ExpirationDate,
                ref IsActive,
                ref CreatedByUserID))
            {
                return null;
            }

            clsInternationalLicenses License =
                new clsInternationalLicenses(
                    InternationalLicenseID,
                    AppID,
                    DriverID,
                    IssuedUsingLocalLicensesID,
                    IssueDate,
                    ExpirationDate,
                    IsActive,
                    CreatedByUserID);

            License.Application =
                clsApplications.FindApplicationByID(AppID);

            License.Driver =
                clsDrivers.FindDriverByID(DriverID);

            License.LocalLicenses =
                clsLocalLicenses.FindByID(IssuedUsingLocalLicensesID);

            License.User =
                clsUser.FindbyID(CreatedByUserID);

            return License;
        }

        public bool AddNew()
        {
            this.ID = DVLD_DataAccessLayer.clsInternationalLicensesDataAccess.AddNew(AppID, DriverID, IssuedUsingLocalLicensesID, IssueDate,
                                                                                      ExpirationDate,IsActive, CreatedByUserID);

            return (this.ID != -1);
        }
        public bool Save()
        {
            return AddNew();
        }

        public static bool IsDriverHasValidLicense(int DriverID)
        {
            return DVLD_DataAccessLayer.clsInternationalLicensesDataAccess
                .IsDriverHasValidLicense(DriverID);
        }

    }
}
