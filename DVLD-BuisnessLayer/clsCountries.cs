using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
     public class clsCountries
    {
        public int CountryID {  get; set; }
        public string CountryName { get; set; }

        public clsCountries()
        {
            this.CountryID = -1;
            this.CountryName = "";
        }

        public clsCountries(int CountryID, string CountryName)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
        }

        public static DataTable GetAllCountries()
        {
            return DVLD_DataAccessLayer.clsCountriesDataAccess.GetAllCountries();

        }

        public static clsCountries FindCountrybyID(int CountryID)
        {
            string CountryName = "";

            if (DVLD_DataAccessLayer.clsCountriesDataAccess.FindbyCountryID(CountryID, ref CountryName))

                return new clsCountries(CountryID, CountryName);

            else

                return null;
            
        }

        public static clsCountries FindCountrybyName(string CountryName)
        {
            int CountryID = -1;

            if (DVLD_DataAccessLayer.clsCountriesDataAccess.FindbyCountryName( CountryName,ref CountryID))

                return new clsCountries(CountryID, CountryName);

            else

                return null;

        }




    }
}
