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
using static System.Net.Mime.MediaTypeNames;

namespace DVLDInterfaceLayer
{

    public partial class frmNewLocalDrivingLicenceApplication : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        enMode _Mode;

        private clsUser _User;

        private clsApplications _Application;

        private clsApplicationTypes _ApplicationType;

        private clsLocalDrivingLicenceApp _LocalLicense;

       private int _LocalDrivingLicenseID;

        bool _IsSaved = false;
        public frmNewLocalDrivingLicenceApplication(int LocalDrivingLicenseID)
        {
            InitializeComponent();

            _User = clsGlobal.CurrentUser;

            _LocalDrivingLicenseID = LocalDrivingLicenseID;

            if (_LocalDrivingLicenseID == -1)

                _Mode = enMode.AddNew;

            else

                _Mode = enMode.Update;

            lblEditPerson.Enabled = false;

            ctrlPersonalInfo1.OnSearchCompleted += ChangelblEditPerson;

        }

        private void ChangelblEditPerson()
        {
            lblEditPerson.Enabled = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblEditPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _User = clsUser.FindUserbyPersonID(ctrlPersonalInfo1.SelectedPersonID);
            Form frm = new frmAddEdit(_User.PersonID);
            frm.ShowDialog();
        }

        private void frmNewLocalDrivingLicenceApplication_Load(object sender, EventArgs e)
        {
            PrepareApplictionInfo();

            if (_Mode == enMode.AddNew)
            {
                lblModeName.Text = "New Local Driving Licence Application";

                ctrlPersonalInfo1.PanelEnabled();

                _Application = new clsApplications();
                _LocalLicense = new clsLocalDrivingLicenceApp();


            }
            else
            {
                lblModeName.Text = "Edit  Local Driving Licence Application";

                ctrlPersonalInfo1.PanelDesabled();

                lblEditPerson.Enabled = true;

                _LocalLicense = clsLocalDrivingLicenceApp.FindByID(_LocalDrivingLicenseID);

                _Application = clsApplications.FindApplicationByID(_LocalLicense.ApplicationID);


                ctrlPersonalInfo1.LoadPersonDetails(_Application.ApplicantPersonID);

                LoadApplicationInfo();
            }

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex < tabControl1.TabCount - 1)
                tabControl1.SelectedIndex++;

        }

        private void FillClassestoComboBox()
        {
            DataTable dt = DVLD_BuisnessLayer.clsLicenceClasses.GetAllLicenceClasses();

            foreach (DataRow dr in dt.Rows)
            {
                cbLicenceClass.Items.Add(dr["ClassName"]);
            }

            cbLicenceClass.SelectedIndex = 2;
        }

        public void PrepareApplictionInfo()
        {
            lblAppDate.Text = DateTime.Today.ToShortDateString();

            FillClassestoComboBox();

            _ApplicationType = clsApplicationTypes.FindbyID((int)clsApplications.enApplicationType.NewLocalDrivingLicense);

            lblFees.Text = _ApplicationType.Fees.ToString();

            lblUser.Text = _User.UserName;

        }

        public void FillApplicationObject(clsApplications Application)
        {
            Application.ApplicantPersonID = ctrlPersonalInfo1.SelectedPersonID;

            Application.AppDate = DateTime.Now;

            Application.LastStatusDate = DateTime.Now;

            Application.PaidFees = Convert.ToDouble(lblFees.Text);

            Application.CreatedByUserID = _User.UserID;

            Application.AppTypeID = (int)clsApplications.enApplicationType.NewLocalDrivingLicense;

            Application.AppStatus = (int)clsApplications.enApplicationStatus.New;

        }

        public void FillLocalDrivingLicenseObject(clsLocalDrivingLicenceApp LocalLicense,int licenceClassID)
        {
            LocalLicense.ApplicationID = _Application.AppID;

            LocalLicense.LicenseClassID = licenceClassID;

        }

        public bool CheckSaveValidity(int PersonID, int LicenseClassID)
        {

            return clsApplications.IsActiveApplicationExists(PersonID, LicenseClassID);

        }

        private void LoadApplicationInfo()
        {
            _LocalLicense = clsLocalDrivingLicenceApp.FindByID(_LocalDrivingLicenseID);
            _Application = clsApplications.FindApplicationByID(_LocalLicense.ApplicationID);

            lblID.Text = _Application.AppID.ToString();

            lblAppDate.Text =
                _Application.AppDate.ToShortDateString();

            cbLicenceClass.SelectedIndex = cbLicenceClass.FindString(clsLicenceClasses.FindClassByID(_LocalLicense.LicenseClassID).Name);

            lblFees.Text =
                _Application.PaidFees.ToString("0.00");
        }

        public event Action NewLocalLicenseSave;
        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure of these information?",
                "Confirm Saving",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            clsLicenceClasses licenceClass =
                clsLicenceClasses.FindClassByName(cbLicenceClass.Text);

            FillApplicationObject(_Application);

            if (_Mode == enMode.AddNew)
            {

                if (CheckSaveValidity(
                        _Application.ApplicantPersonID,
                        licenceClass.ID))
                {
                    MessageBox.Show(
                        "Choose another license class. " +
                        "The selected person already has an active application for this license class.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }
            }

            if (!_Application.Save())
            {
                MessageBox.Show(
                    "Failed to save Application.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            FillLocalDrivingLicenseObject(
                _LocalLicense,
                licenceClass.ID);

            if (!_LocalLicense.Save())
            {
                MessageBox.Show(
                    "Failed to save Local Driving License Application.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            _IsSaved = true;

            NewLocalLicenseSave?.Invoke();

            _Mode = enMode.Update;


            MessageBox.Show(
                "Saved successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            lblID.Text = _LocalLicense.ID.ToString();
        }

        private void frmNewLocalDrivingLicenceApplication_FormClosing(object sender, FormClosingEventArgs e)
        {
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
        }
    }
}
