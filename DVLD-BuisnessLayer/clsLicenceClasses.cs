using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;

namespace DVLD_BuisnessLayer
{
    public class clsLicenceClasses
    {
        public int ID {  get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public short MinimumAllowedAge {  get; set; }
        public int DefaultValidityLength { get; set; }
        public double Fees {  get; set; }

        public clsLicenceClasses(int iD, string name, string description, short minimumAllowedAge, int defaultValidityLength, double fees)
        {
            this.ID = iD;
            this.Name = name;
            this.Description = description;
            this.MinimumAllowedAge = minimumAllowedAge;
            this.DefaultValidityLength = defaultValidityLength;
            this.Fees = fees;
        }

        public static DataTable GetAllLicenceClasses()
        {
            return clsLicenceClassesDataAccess.GetAllLicenceClasses();
        }

        public static clsLicenceClasses FindClassByID(int ID)
        {

            int DefaultValidityLength = -1;
            short MinimumAllowedAge = -1;
            double Fees = -1;
            string Name = "", Description = "";

            if (DVLD_DataAccessLayer.clsLicenceClassesDataAccess.FindbyID(ID, ref Name, ref Description, ref MinimumAllowedAge, ref DefaultValidityLength,
                                                                          ref Fees))

                return new clsLicenceClasses(ID, Name, Description, MinimumAllowedAge, DefaultValidityLength, Fees);

            else
                return null;
        }

        public static clsLicenceClasses FindClassByName(string ClassName)
        {
            int ClassID = -1;
            int DefaultValidityLength = -1;
            short MinimumAllowedAge = -1;
            double Fees = -1;
           string Description = "";

            if (DVLD_DataAccessLayer.clsLicenceClassesDataAccess.FindbyName(ClassName, ref ClassID, ref Description, ref MinimumAllowedAge, ref DefaultValidityLength,
                                                                          ref Fees))

                return new clsLicenceClasses(ClassID, ClassName, Description, MinimumAllowedAge, DefaultValidityLength, Fees);

            else
                return null;
        }
    }
}
