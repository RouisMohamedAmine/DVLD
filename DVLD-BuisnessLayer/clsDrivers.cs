using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsDrivers
    {
        public int ID {  get; set; }
        public int PersonID { get; set; }
        public DateTime CreatedDate {  get; set; }
        public int CreatedByUserID {  get; set; }

        public clsPerson Person { get; set; }

        public clsDrivers()
        {
            this.ID = -1;
            this.PersonID = -1;
            this.CreatedDate = DateTime.Now;
            this.CreatedByUserID = -1;
        }

        public clsDrivers(int ID,int PersonID,int CreatedbyUserID, DateTime CreatedDate)
        {
            this.ID = ID;
            this.PersonID = PersonID;
            this.CreatedDate = CreatedDate;
            this.CreatedByUserID = CreatedbyUserID;
        }

        public static clsDrivers FindDriverByID(int ID)
        {
            int PersonID = -1, CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;

            if(!DVLD_DataAccessLayer.clsDriversDataAccess.FindDriverByID(ID,ref PersonID,ref CreatedByUserID,ref CreatedDate))
            {
                return null;
            }

            clsDrivers Driver = new clsDrivers(ID, PersonID, CreatedByUserID, CreatedDate);

            Driver.Person = clsPerson.FindbyID(PersonID);

            return Driver;

        }

        public static clsDrivers FindByPersonID(int PersonID)
        {
            int DriverID = -1;
            int CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;

            if (!DVLD_DataAccessLayer.clsDriversDataAccess.FindDriverByPersonID(
                PersonID,
                ref DriverID,
                ref CreatedByUserID,
                ref CreatedDate))
            {
                return null;
            }

            clsDrivers Driver = new clsDrivers();

            Driver.ID = DriverID;
            Driver.PersonID = PersonID;
            Driver.CreatedByUserID = CreatedByUserID;
            Driver.CreatedDate = CreatedDate;

            Driver.Person = clsPerson.FindbyID(PersonID);

            return Driver;
        }

        public static DataTable GetAllDrivers()
        {
            return DVLD_DataAccessLayer.clsDriversDataAccess.GetAllDrivers();
        }

         private bool _AddNew()
        {
            this.ID =
                DVLD_DataAccessLayer.clsDriversDataAccess.AddNew(
                    this.PersonID,
                    this.CreatedByUserID,
                    this.CreatedDate
                );

            return this.ID != -1;
        }

        public bool Save()
        {
            return _AddNew();
        }

    }
}
