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
using System.IO;

namespace DVLDInterfaceLayer
{
    public partial class frmAddEdit : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        enMode _Mode;

        bool _IsSaved = false;

        int PersonID;

        clsPerson Person;
        public frmAddEdit(int PersonID)
        {
            InitializeComponent();

            this.PersonID = PersonID;

            if (PersonID == -1)

                _Mode = enMode.AddNew;

            else

                _Mode = enMode.Update;

            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);

            rbMale.Checked = true;
        }

        private void tbFirstName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbFirstName.Text))
            {
                errorProvider1.SetError(
                    tbFirstName,
                    "First Name is required");

                e.Cancel = true;
                return;
            }

            errorProvider1.SetError(tbFirstName, "");
            e.Cancel = false;
        }

        private void tbLastName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbLastName.Text))
            {
                errorProvider1.SetError(
                    tbLastName,
                    "Last Name is required");

                e.Cancel = true;
                return;
            }

            errorProvider1.SetError(tbLastName, "");
            e.Cancel = false;
        }
        private void tbNNo_Validating(object sender, CancelEventArgs e)
        {
            clsPerson Person =
                 clsPerson.FindbyNationalNumber(tbNNo.Text);

            if (string.IsNullOrWhiteSpace(tbNNo.Text))
            {
                errorProvider1.SetError(
                    tbNNo,
                    "National Number is required");

                e.Cancel = true;
                return;
            }

            else if (_Mode == enMode.Update)
            {
                errorProvider1.SetError(tbNNo, "");
                e.Cancel = false;

                return;
            }


            else if (Person != null)
            {
                errorProvider1.SetError(
                    tbNNo,
                    "Person With National Number : " +
                    tbNNo.Text +
                    " Is Already Added");

                e.Cancel = true;
                return;
            }

            errorProvider1.SetError(tbNNo, "");
            e.Cancel = false;
        }

        private void tbPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbPhone.Text))
            {
                errorProvider1.SetError(
                    tbPhone,
                    "Phone Number is required");

                e.Cancel = true;
                return;
            }

            errorProvider1.SetError(tbPhone, "");
            e.Cancel = false;
        }

        private void cbCountry_Validating(object sender, CancelEventArgs e)
        {
            if (cbCountry.SelectedIndex == -1)
            {
                errorProvider1.SetError(
                    cbCountry,
                    "Nationality is required");

                e.Cancel = true;
                return;
            }

            errorProvider1.SetError(cbCountry, "");
            e.Cancel = false;
        }

        private void tbAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbAddress.Text))
            {
                errorProvider1.SetError(
                    tbAddress,
                    "Address is required");

                e.Cancel = true;
                return;
            }

            errorProvider1.SetError(tbAddress, "");
            e.Cancel = false;
        }

        private void _LoadCountriestoComboBox()
        {
            DataTable dt = DVLD_BuisnessLayer.clsCountries.GetAllCountries();

            foreach (DataRow dr in dt.Rows)
            {
                cbCountry.Items.Add(dr["CountryName"]);
            }

        }

        public void LoadPersonData(clsPerson Person)
        {
            if (Person == null) 
            {
                MessageBox.Show("Person not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                this.Close();
                return;
            }

            lblPersonID.Text = Person.PersonID.ToString();
            tbFirstName.Text = Person.FirstName;
            tbSecondName.Text = Person.SecondName;
            tbThirdName.Text = Person.ThirdName;
            tbLastName.Text = Person.LastName;

            tbNNo.Text = Person.NationalNumber;
            tbPhone.Text = Person.Phone;
            tbEmail.Text = Person.Email;
            tbAddress.Text = Person.Address;

            dtpDateOfBirth.Value = Person.DateofBirth;

            if (Person.Gender == true)
                rbFemale.Checked = true;
            else
                rbMale.Checked = true;

            cbCountry.SelectedIndex = cbCountry.FindString(clsCountries.FindCountrybyID(Person.NationalityCountryID).CountryName);

            if (!string.IsNullOrEmpty(Person.ImagePath))
            {
                pbPersonImage.ImageLocation = Person.ImagePath;
            }
            else
            {
                if (Person.Gender == false)
                    pbPersonImage.Image = Properties.Resources.worker__1_;
                else
                    pbPersonImage.Image = Properties.Resources.Female__2_;
            }
        }

        public void FillPersonObject(ref clsPerson Person)
        {

            Person.FirstName = tbFirstName.Text;
            Person.SecondName = tbSecondName.Text;
            Person.ThirdName = tbThirdName.Text;
            Person.LastName = tbLastName.Text;
            Person.NationalNumber = tbNNo.Text;
            Person.Phone = tbPhone.Text;
            Person.Email = tbEmail.Text;
            Person.Address = tbAddress.Text;

            Person.DateofBirth = dtpDateOfBirth.Value;

            Person.Gender = rbFemale.Checked;

            Person.NationalityCountryID = clsCountries.FindCountrybyName(cbCountry.Text).CountryID;

            if (pbPersonImage.ImageLocation != null)
                Person.ImagePath = pbPersonImage.ImageLocation;
        }
        private void frmAddEdit_Load(object sender, EventArgs e)
        {
            _LoadCountriestoComboBox();
            cbCountry.SelectedIndex = 2;

           ShowremoveButton = (_Mode == enMode.Update);

            if (_Mode == enMode.AddNew)
            {
                lblModeName.Text = "Add New Person";
                Person = new clsPerson();
            }
            else
            {
                lblModeName.Text = "Edit Person";
                Person = clsPerson.FindbyID(PersonID);

                LoadPersonData(Person);

                tbNNo.Enabled = false;
            }

        }

        private string _OldImagePath = "";

        private bool _ImageRemoved = false;

        public bool IsImageChanged { get; private set; }

        public bool ImageRemoved
        {
            get { return _ImageRemoved; }
        }

        public string OldImagePath
        {
            get { return _OldImagePath; }
        }

        public bool ShowremoveButton
        {
            set
            {
                lblRemoveImage.Visible = true;
            }
        }

        private void lblRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _OldImagePath = pbPersonImage.ImageLocation;

            pbPersonImage.ImageLocation = null;

            if (rbMale.Checked)
                pbPersonImage.Image = Properties.Resources.worker__1_;
            else
                pbPersonImage.Image = Properties.Resources.Female__2_;

            IsImageChanged = true;
            _ImageRemoved = true;

            lblRemoveImage.Visible = false;
        }

        private void lblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Title = "Select Image";
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pbPersonImage.ImageLocation = openFileDialog.FileName;

                IsImageChanged = true;
                _ImageRemoved = false;

                lblRemoveImage.Visible = true;
            }
        }

        public void CopyImagestoFile()
        {
            string Extension = Path.GetExtension(pbPersonImage.ImageLocation);

            string UniqueFileName = Guid.NewGuid().ToString() + Extension;

            string DirectoryPath = Path.Combine(Application.StartupPath, "DVLD-PeopleImages");

            Directory.CreateDirectory(DirectoryPath);

            string DestinationPath = Path.Combine(DirectoryPath, UniqueFileName);

            File.Copy(pbPersonImage.ImageLocation, DestinationPath);

            pbPersonImage.ImageLocation = DestinationPath;

            IsImageChanged = false;
        }

        public event Action <int> PersonSaved;
        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure of These Information?",
                "Confirm Saving",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            if (!ValidateChildren())
                return;

            if (IsImageChanged &&
                !ImageRemoved)
            {
                CopyImagestoFile();
            }

            FillPersonObject(ref Person);

            if (Person.Save())
            {
                if (ImageRemoved &&
                    !string.IsNullOrEmpty(OldImagePath))
                {
                    File.Delete(OldImagePath);
                }

                _IsSaved = true;

                lblPersonID.Text = Person.PersonID.ToString();

                PersonSaved?.Invoke(Person.PersonID);

                lblPersonID.Text = Person.PersonID.ToString();

                MessageBox.Show("Person saved successfully.");

                _Mode = enMode.Update;
                lblModeName.Text = "Edit Person";

            }
        }

        private void frmAddEdit_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_IsSaved)
            {
                DialogResult result = MessageBox.Show(
                    "There are unsaved changes. Are you sure you want to close?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                    e.Cancel = true;
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Properties.Resources.worker__1_;
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Properties.Resources.Female__2_;
        }
    }
}
