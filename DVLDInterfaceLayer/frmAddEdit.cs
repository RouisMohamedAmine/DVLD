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

            PersonSaved += ctrlAddPerson1.ShowPersonID;

            if (PersonID == -1)

                _Mode = enMode.AddNew;

            else

                _Mode = enMode.Update;
        }
        private void frmAddEdit_Load(object sender, EventArgs e)
        {
            ctrlAddPerson1.ShowremoveButton = (_Mode == enMode.Update);
            if (_Mode == enMode.AddNew)
            {
                lblModeName.Text = "Add New Person";
                Person = new clsPerson();
            }
            else
            {
                lblModeName.Text = "Edit Person";
                Person = clsPerson.FindbyID(PersonID);
                ctrlAddPerson1.LoadPersonData(Person);
            }

        }

        public event Action<int> PersonSaved;
        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure of These Information?",
                "Confirm Saving",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            if (!ctrlAddPerson1.IsValid())
                return;

            if (ctrlAddPerson1.IsImageChanged &&
                !ctrlAddPerson1.ImageRemoved)
            {
                ctrlAddPerson1.CopyImagestoFile();
            }

            ctrlAddPerson1.FillPersonObject(ref Person);

            if (Person.Save())
            {
                if (ctrlAddPerson1.ImageRemoved &&
                    !string.IsNullOrEmpty(ctrlAddPerson1.OldImagePath))
                {
                    File.Delete(ctrlAddPerson1.OldImagePath);
                }

                _IsSaved = true;

                PersonSaved?.Invoke(Person.PersonID);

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

    }
}
