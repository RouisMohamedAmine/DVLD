using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsLocalLicenses
    {
        public int ID {  get; set; }
        public int AppID {  get; set; }
        public int DriverID {  get; set; }
        public int LicenseClassID {  get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public double PaidFees {  get; set; }
        public bool IsActive {  get; set; }
        public int IssueReason {  get; set; }
        public int CreatedByUserID { get; set; }
        public clsApplications Application { get; set; }
        public clsDrivers Driver { get; set; }
        public clsLicenceClasses LicenceClass { get; set; }

        public enum enIssueReason
        {
            FirstTime = 1,
            Renew = 2,
            ReplacementForDamaged = 3,
            ReplacementForLost = 4
        }
        public clsLocalLicenses()
        {
            this.ID = -1;
            this.AppID = -1;
            this.DriverID = -1;
            this.LicenseClassID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFees = 0;
            this.IsActive = false;
            this.IssueReason = -1;
            this.CreatedByUserID = -1;

        }

        public clsLocalLicenses(int iD, int appID, int driverID, int licenseClassID, DateTime issueDate,DateTime expirationDate,string notes, double paidFees,
                           bool isActive, int issueReason, int createdByUserID)
        {
            ID = iD;
            AppID = appID;
            DriverID = driverID;
            LicenseClassID = licenseClassID;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            Notes = notes;
            PaidFees = paidFees;
            IsActive = isActive;
            IssueReason = issueReason;
            CreatedByUserID = createdByUserID;
        }

        public static DataTable GetAllLocalLicenses(int DriverID)
        {
            return DVLD_DataAccessLayer.clsLicensesDataAccess.GetAllLocalLicenses(DriverID);
        }
        public static clsLocalLicenses FindByID(int LicenseID)
        {
            int AppID = -1;
            int DriverID = -1;
            int LicenseClassID = -1;

            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;

            string Notes = "";
            double PaidFees = 0;

            bool IsActive = false;

            int IssueReason = -1;
            int CreatedByUserID = -1;

            if (!DVLD_DataAccessLayer.clsLicensesDataAccess.FindByID(
                LicenseID,
                ref AppID,
                ref DriverID,
                ref LicenseClassID,
                ref IssueDate,
                ref ExpirationDate,
                ref Notes,
                ref PaidFees,
                ref IsActive,
                ref IssueReason,
                ref CreatedByUserID))
            {
                return null;
            }

            clsLocalLicenses License = new clsLocalLicenses(
                LicenseID,
                AppID,
                DriverID,
                LicenseClassID,
                IssueDate,
                ExpirationDate,
                Notes,
                PaidFees,
                IsActive,
                IssueReason,
                CreatedByUserID);

            License.Application = clsApplications.FindApplicationByID(AppID);

            License.Driver = clsDrivers.FindDriverByID(DriverID);

            License.LicenceClass = clsLicenceClasses.FindClassByID(LicenseClassID);

            return License;
        }

        public static clsLocalLicenses FindByAppID(int AppID)
        {
            int LicenseID = -1;
            int DriverID = -1;
            int LicenseClassID = -1;

            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;

            string Notes = "";
            double PaidFees = 0;

            bool IsActive = false;

            int IssueReason = -1;
            int CreatedByUserID = -1;

            if (!DVLD_DataAccessLayer.clsLicensesDataAccess.FindByAppID(
                AppID,
                ref LicenseID,
                ref DriverID,
                ref LicenseClassID,
                ref IssueDate,
                ref ExpirationDate,
                ref Notes,
                ref PaidFees,
                ref IsActive,
                ref IssueReason,
                ref CreatedByUserID))
            {
                return null;
            }

            clsLocalLicenses License = new clsLocalLicenses(
                LicenseID,
                AppID,
                DriverID,
                LicenseClassID,
                IssueDate,
                ExpirationDate,
                Notes,
                PaidFees,
                IsActive,
                IssueReason,
                CreatedByUserID);

            License.Application = clsApplications.FindApplicationByID(AppID);

            License.Driver = clsDrivers.FindDriverByID(DriverID);

            License.LicenceClass = clsLicenceClasses.FindClassByID(LicenseClassID);

            return License;
        }

        public bool IsLicenseExpired()
        {
            return ExpirationDate < DateTime.Now;
        }

        public bool DeactivateLicense()
        {
            return DVLD_DataAccessLayer.clsLicensesDataAccess.DeactivateLicense(this.ID);
        }

        private bool _AddNew()
        {
            this.ID =
                DVLD_DataAccessLayer.clsLicensesDataAccess.AddNew(
                    this.AppID,
                    this.DriverID,
                    this.LicenseClassID,
                    this.IssueDate,
                    this.ExpirationDate,
                    this.Notes,
                    this.PaidFees,
                    this.IsActive,
                    this.IssueReason,
                    this.CreatedByUserID
                );

            return this.ID != -1;
        }

        public bool Save()
        {
            return _AddNew();
        }
    }
}
