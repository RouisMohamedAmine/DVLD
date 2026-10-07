using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BuisnessLayer;

namespace DVLDInterfaceLayer
{
    public partial class ctrlShowDetails : UserControl
    {
        public ctrlShowDetails()
        {
            InitializeComponent();
        }

        public int PersonID { get; set; }

        public void ShowPersonID(int PersonID)
        {
            lblPersonID.Text = PersonID.ToString();
        }

        public void LoadPersonDetails(int PersonID)
        {
            this.PersonID = PersonID;

            clsPerson Person = clsPerson.FindbyID(PersonID);

            if (Person == null)
                return;

            clsCountries Country = clsCountries.FindCountrybyID(Person.NationalityCountryID);

            lblPersonID.Text = Person.PersonID.ToString();
            lblName.Text = $"{Person.FirstName} {Person.SecondName} {Person.ThirdName} {Person.LastName}";
            lblNationalNo.Text = Person.NationalNumber;
            lblGender.Text = Person.Gender ? "Female" : "Male";
            lblDateofBirth.Text = Person.DateofBirth.ToShortDateString();
            lblNationality.Text = Country.CountryName;
            lblAddress.Text = Person.Address;
            lblEmail.Text = Person.Email;
            lblPhone.Text = Person.Phone;

            if (!string.IsNullOrEmpty(Person.ImagePath))
            {
                pbPersonImage.ImageLocation = Person.ImagePath;
            }
            else
            {
                pbPersonImage.Image = Person.Gender
                    ? Properties.Resources.Female__2_
                    : Properties.Resources.worker__1_;
            }
        }

        public void ResetPersonInfo()
        {
            this.PersonID = -1;

            lblPersonID.Text = "[N/A]";
            lblName.Text = "[N/A]";
            lblNationalNo.Text = "[N/A]";
            lblGender.Text = "[N/A]";
            lblDateofBirth.Text = "[N/A]";
            lblNationality.Text = "Algeria";
            lblAddress.Text = "[N/A]";
            lblEmail.Text = "[N/A]";
            lblPhone.Text = "[N/A]";

            pbPersonImage.Image = Properties.Resources.unknown_person;

            }
        }

    }
