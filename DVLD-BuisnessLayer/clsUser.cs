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
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;
        public int UserID {  get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public clsPerson Person { get; set; }

        public clsUser()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = false;
            this.Person = null;

            Mode = enMode.AddNew;

        }

        public clsUser(int UserID,int PersonID,string UserName, string Password,bool IsActive,clsPerson Person)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            this.Person = Person;

            Mode = enMode.Update;

        }

        public static DataTable GetAllUsers()
        {
            return DVLD_DataAccessLayer.clsUsersDataAccess.GetAllUsers();
        }

        public static clsUser FindbyID(int UserID)
        {
            int PersonID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            if (DVLD_DataAccessLayer.clsUsersDataAccess.FindbyUserID(UserID, ref PersonID, ref UserName, ref Password,
                ref IsActive))
            {
                clsPerson Person = clsPerson.FindbyID(PersonID);

                if (Person != null)
                
                    return new clsUser(UserID, PersonID, UserName, Password, IsActive, Person);
                

                else
                    return null; 

            }

                return null;

        }

        public static clsUser FindByUsernameAndPassword(string UserName, string Password)
        {
            int UserID = -1;
            int PersonID = -1;
            bool IsActive = false;

            string HashedPassword = "";

            bool IsFound = clsUsersDataAccess.GetUserInfoByUsername(
                UserName, ref UserID, ref PersonID, ref IsActive, ref HashedPassword);

            if (!IsFound)
                return null;

            if (!clsSecurity.VerifyPassword(Password, HashedPassword))
                return null;

            clsPerson Person = clsPerson.FindbyID(PersonID);

            if (Person != null)
                return new clsUser(UserID, PersonID, UserName, HashedPassword, IsActive, Person);

            return null;
        }

        public static clsUser FindUserbyPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "";
            string Password = "";
            bool IsActive = false;

            if (DVLD_DataAccessLayer.clsUsersDataAccess.FindUserByPersonID(PersonID, ref UserID, ref UserName, ref Password,
                ref IsActive))
            {
                clsPerson Person = clsPerson.FindbyID(PersonID);

                if (Person != null)

                    return new clsUser(UserID, PersonID, UserName, Password, IsActive, Person);


                else
                    return null;

            }

            return null;

        }

        public static DataTable FilterbyUserID(int UserID)
        {
            return DVLD_DataAccessLayer.clsUsersDataAccess.GetUserbyUserID(UserID);
        }
        public static DataTable FilterbyPersonID(int PersonID)
        {
            return DVLD_DataAccessLayer.clsUsersDataAccess.GetUserbyPersonID(PersonID);
        }

        public static DataTable FilterbyUserName(string UserName)
        {
            return DVLD_DataAccessLayer.clsUsersDataAccess.GetUserbyUserName(UserName);
        }

        public static DataTable FilterbyFullName(string FullName)
        {
            return DVLD_DataAccessLayer.clsUsersDataAccess.GetUserbyFullName(FullName);
        }

        public static DataTable FilterbyIsActive(string IsActive)
        {
            return DVLD_DataAccessLayer.clsUsersDataAccess.GetUserbyIsActive(IsActive);
        }

        public static bool Delete(int UserID)
        {
            return DVLD_DataAccessLayer.clsUsersDataAccess.DeleteUsers(UserID);
        }

        public bool ChangePassword(int UserID,string Password)
        {
            return clsUsersDataAccess.UpdatePassword(UserID, clsSecurity.HashPassword(this.Password));
        }

        private bool _AddNewUser()
        {
            this.UserID = clsUsersDataAccess.AddNew(this.PersonID,this.UserName,clsSecurity.HashPassword(this.Password),this.IsActive);

            return (this.UserID != 0);
        }

        private bool _UpdateUser()
        {
            return clsUsersDataAccess.Update(this.UserID,this.UserName,this.IsActive);  
        }

        public bool VerifyCurrentPassword(string Password)
        {
            return clsSecurity.VerifyPassword(Password, this.Password);
        }

        public bool SaveUser()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateUser();

            }

            return false;
        }

    }
}
