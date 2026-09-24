using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;

namespace DVLD_BuisnessLayer
{
    public class clsTestTypes
    {
        public int ID {  get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public double Fees {  get; set; }

        public clsTestTypes(int ID, string Title,string Description, double Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Description = Description;
            this.Fees = Fees;

        }

        public static DataTable GetAllTestTypes()
        {

            return clsTestTypesDataAccess.GetAllTestTypes();

        }

        public static clsTestTypes FindbyID(int ID)
        {
            string Title = "";
            string Description = "";
            double Fees = 0;

            if (DVLD_DataAccessLayer.clsTestTypesDataAccess.FindbyID(ID, ref Title, ref Description, ref Fees)) 

                return new clsTestTypes(ID, Title,Description, Fees);
            else

                return null;

        }

        public static clsTestTypes FindByTitle(string Title)
        {
            int ID = -1;
            double Fees = 0;
            string Description = "";

            if (!DVLD_DataAccessLayer.clsTestTypesDataAccess.FindByTitle(
                    Title, ref ID,ref Description,ref Fees))
            {
                return null;
            }

            return new clsTestTypes(ID, Title,Description,Fees);
        }

        private bool _Update()
        {
            return clsTestTypesDataAccess.Update(this.ID, this.Title, this.Description, this.Fees);
        }

        public bool Save()
        {

            return _Update();

        }

    }
}
