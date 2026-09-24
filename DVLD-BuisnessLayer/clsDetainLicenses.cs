using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsDetainLicenses
    {
        public int DetainID {  get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainDate { get; set; }
        public double FineFees { get; set; }
        public int CreatedByUserID {  get; set; }
        public bool IsReleased {  get; set; }
        public DateTime ReleaseDate { get; set; }
        public int ReleasedByUserID {  get; set; }
        public int ReleaseApplicationID {  get; set; }
        public clsLocalLicenses License { get; set; }
        public clsUser CreatedByUser { get; set; }
        public clsUser ReleasedByUser { get; set; }
        public clsApplications ReleaseApplication { get; set; }


        public clsDetainLicenses(int detainID, int licenseID, DateTime detainDate,double fineFees, bool isReleased, DateTime releaseDate, int realeaseByUserID, int releaseApplicationID)
        {
            DetainID = detainID;
            LicenseID = licenseID;
            DetainDate = detainDate;
            FineFees = fineFees;
            IsReleased = isReleased;
            ReleaseDate = releaseDate;
            ReleasedByUserID = realeaseByUserID;
            ReleaseApplicationID = releaseApplicationID;
        }

        public clsDetainLicenses()
        {
            DetainID = -1;
            LicenseID = -1;
            DetainDate = DateTime.Now;
            FineFees = 0;
            IsReleased = false;
            ReleaseDate = DateTime.Now;
            ReleasedByUserID = -1;
            ReleaseApplicationID = -1;
        }

        public static bool IsLicenseDetained(int LicenseID)
        {
            return DVLD_DataAccessLayer.clsDetainLicensesDataAccess.IsLicenseDetained(LicenseID);
        }

        public static bool IsLicenseReleased(int LicenseID)
        {
            return DVLD_DataAccessLayer.clsDetainLicensesDataAccess.IsLicenseReleased(LicenseID);
        }

        public static DataTable GetAllDetainedLicenses()
        {
            return DVLD_DataAccessLayer.clsDetainLicensesDataAccess
                .GetAllDetainedLicenses();
        }

        public static clsDetainLicenses FindByLicenseID(int LicenseID)
        {
            int DetainID = -1;
            DateTime DetainDate = DateTime.Now;
            double FineFees = 0;
            int CreatedByUserID = -1;
            bool IsReleased = false;
            DateTime ReleaseDate = DateTime.Now;
            int ReleasedByUserID = -1;
            int ReleaseApplicationID = -1;

            bool IsFound =
                DVLD_DataAccessLayer.clsDetainLicensesDataAccess.FindByLicenseID(
                    LicenseID,
                    ref DetainID,
                    ref DetainDate,
                    ref FineFees,
                    ref CreatedByUserID,
                    ref IsReleased,
                    ref ReleaseDate,
                    ref ReleasedByUserID,
                    ref ReleaseApplicationID);

            if (!IsFound)
                return null;

            clsDetainLicenses DetainLicense = new clsDetainLicenses(
                DetainID,
                LicenseID,
                DetainDate,
                FineFees,
                IsReleased,
                ReleaseDate,
                ReleasedByUserID,
                ReleaseApplicationID);

            DetainLicense.License =
                clsLocalLicenses.FindByID(LicenseID);

            DetainLicense.CreatedByUser =
                clsUser.FindbyID(CreatedByUserID);

            if (ReleasedByUserID != -1)
            {
                DetainLicense.ReleasedByUser =
                    clsUser.FindbyID(ReleasedByUserID);
            }

            if (ReleaseApplicationID != -1)
            {
                DetainLicense.ReleaseApplication =
                    clsApplications.FindApplicationByID(ReleaseApplicationID);
            }

            return DetainLicense;
        }

        public static clsDetainLicenses FindActiveByLicenseID(int LicenseID)
{
    int DetainID = -1;
    DateTime DetainDate = DateTime.Now;
    double FineFees = 0;
    int CreatedByUserID = -1;
    bool IsReleased = false;
    DateTime ReleaseDate = DateTime.Now;
    int ReleasedByUserID = -1;
    int ReleaseApplicationID = -1;

    bool IsFound =
        DVLD_DataAccessLayer.clsDetainLicensesDataAccess
        .FindActiveDetainByLicenseID(
            LicenseID,
            ref DetainID,
            ref DetainDate,
            ref FineFees,
            ref CreatedByUserID,
            ref IsReleased,
            ref ReleaseDate,
            ref ReleasedByUserID,
            ref ReleaseApplicationID);

    if (!IsFound)
        return null;

    return new clsDetainLicenses(
        DetainID,
        LicenseID,
        DetainDate,
        FineFees,
        IsReleased,
        ReleaseDate,
        ReleasedByUserID,
        ReleaseApplicationID);
}

        private bool _AddNew()
        {
            this.DetainID =
                DVLD_DataAccessLayer.clsDetainLicensesDataAccess.AddNew(
                    this.LicenseID,
                    this.DetainDate,
                    this.FineFees,
                    this.CreatedByUserID);

            return (this.DetainID != -1);
        }

        public bool Detain()
        {
            return _AddNew();
        }

        private bool _Update()
        {
            return DVLD_DataAccessLayer.clsDetainLicensesDataAccess.Update(
                this.DetainID,
                this.IsReleased,
                this.ReleaseDate,
                this.ReleasedByUserID,
                this.ReleaseApplicationID);
        }

        public bool Release()
        {
            return _Update();
        }


    }
}
