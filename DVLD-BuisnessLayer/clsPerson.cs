using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;

namespace DVLD_BuisnessLayer
{
    public class clsPerson
    {
        public enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;

        public int PersonID {  get; set; }
        public string NationalNumber {  get; set; }
        public string FirstName {  get; set; }
        public string SecondName { get; set; }
        public string ThirdName {  get; set; }
        public string LastName { get; set; }
        public DateTime DateofBirth { get; set; }
        public bool Gender {  get; set; }
        public string Address { get; set; }
        public string Phone {  get; set; }
        public string Email { get; set; }
        public  int NationalityCountryID {  get; set; }
        public string ImagePath {  get; set; }

        public clsPerson()
        {
            this.PersonID = -1;
            this.NationalNumber = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateofBirth = DateTime.Now;
            this.Gender = true;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";

            Mode = enMode.AddNew;
        }

        public clsPerson(int PersonID,string NationalNumber,string FirstName,
            string SecondName,string ThirdName,string LastName,DateTime DateofBirth,
            bool Gender,string Address,string Phone,string Email,
            int NationalityCountryID,string ImagePath)

        {
            this.PersonID = PersonID;
            this.NationalNumber = NationalNumber;
            this.NationalityCountryID = NationalityCountryID;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateofBirth = DateofBirth;
            this.Gender = Gender;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.ImagePath = ImagePath;

            Mode = enMode.Update;

        }

        public string FullName()
        {
            return this.FirstName + " " + this.SecondName + " " + this.ThirdName + " " + this.LastName;
        }

        private bool _AddNewPerson()
        {
            this.PersonID = clsPeopleDataAccess.AddNew(this.NationalNumber, this.FirstName, this.SecondName, this.ThirdName,this.LastName,
                            this.DateofBirth, this.Gender, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath); ;

            return (this.PersonID != -1);
        }

        private bool _UpdatePerson()
        {
            return clsPeopleDataAccess.Update(this.PersonID,this.NationalNumber, this.FirstName, this.SecondName, this.ThirdName, this.LastName,
                            this.DateofBirth, this.Gender, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath); ;
        }

        public static bool Delete(int PersonID)
        {
            return DVLD_DataAccessLayer.clsPeopleDataAccess.Delete(PersonID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdatePerson();

            }

            return false;
        }

        public static clsPerson FindbyID(int PersonID)
        {
          
            string NationalNumber = "";string FirstName = "";string SecondName = ""; 
            string ThirdName = "";string LastName = ""; DateTime DateofBirth = DateTime.Now;
            bool Gender = true;string Address = "";string Phone = ""; string Email = "";
            int NationalityCountryID = -1;string ImagePath = "";


            if (DVLD_DataAccessLayer.clsPeopleDataAccess.FindbyPersonID(PersonID,ref NationalNumber,ref FirstName,
                ref SecondName,ref ThirdName,ref LastName,ref DateofBirth,ref Gender,ref Address, ref Phone,ref Email,
                ref NationalityCountryID, ref ImagePath))
            
                return new clsPerson(PersonID, NationalNumber, FirstName, SecondName, ThirdName, LastName,
                DateofBirth, Gender, Address, Phone, Email, NationalityCountryID, ImagePath);

            else
            
                return null;
            
        }

        public static clsPerson FindbyNationalNumber(string NationalNumber)
        {

            int PersonID = -1; string FirstName = ""; string SecondName = "";
            string ThirdName = ""; string LastName = ""; DateTime DateofBirth = DateTime.Now;
            bool Gender =true; string Address = ""; string Phone = ""; string Email = "";
            int NationalityCountryID = -1; string ImagePath = "";


            if (DVLD_DataAccessLayer.clsPeopleDataAccess.FindbyNationalNumber(NationalNumber,ref PersonID, ref FirstName,
                ref SecondName, ref ThirdName, ref LastName, ref DateofBirth, ref Gender,ref Address,ref Phone, ref Email,
                ref NationalityCountryID, ref ImagePath))

                return new clsPerson(PersonID, NationalNumber, FirstName, SecondName, ThirdName, LastName,
                DateofBirth, Gender, Address, Phone, Email, NationalityCountryID, ImagePath);

            else

                return null;

        }

        public static DataTable GetAllPeople()
        {
            return DVLD_DataAccessLayer.clsPeopleDataAccess.GetAllPeople();
        }

        public static DataTable FilterbyID(int PersonID)
        {
            return DVLD_DataAccessLayer.clsPeopleDataAccess.GetPersonbyID(PersonID);
        }

        public static DataTable FilterbyNationalNumber(string NationalNumber)
        {
            return DVLD_DataAccessLayer.clsPeopleDataAccess.GetPersonbyNationalNumber(NationalNumber);
        }

        public static DataTable FilterbyFirstName(string FirstName)
        {
            return DVLD_DataAccessLayer.clsPeopleDataAccess.GetPersonbyFirstName(FirstName);
        }

        public static DataTable FilterbySecondName(string SecondName)
        {
            return DVLD_DataAccessLayer.clsPeopleDataAccess.GetPersonbySecondName(SecondName);
        }

        public static DataTable FilterbyThirdName(string ThirdName)
        {
            return DVLD_DataAccessLayer.clsPeopleDataAccess.GetPersonbyThirdName(ThirdName);
        }

        public static DataTable FilterbyLastName(string LastName)
        {
            return DVLD_DataAccessLayer.clsPeopleDataAccess.GetPersonbyLastName(LastName);
        }

        public static DataTable FilterbyNationality(string Nationality)
        {
            return DVLD_DataAccessLayer.clsPeopleDataAccess.GetPersonbyNationality(Nationality);
        }

        public static DataTable FilterbyGender(string Gender)
        {
            return DVLD_DataAccessLayer.clsPeopleDataAccess.GetPersonbyGender(Gender);
        }

        public static DataTable FilterbyPhone(string Phone)
        {
            return DVLD_DataAccessLayer.clsPeopleDataAccess.GetPersonbyPhone(Phone);
        }

        public static DataTable FilterbyEmail(string Email)
        {
            return DVLD_DataAccessLayer.clsPeopleDataAccess.GetPersonbyEmail(Email);
        }

    }
}
