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

       private enMode _Mode;

        private clsApplications _Application;

        private clsApplicationTypes _ApplicationType;

        private clsLocalDrivingLicenceApp _LocalLicenseApp;

        private int _LocalDrivingLicenseAppID = -1;

        bool _IsSaved = false;
        public frmNewLocalDrivingLicenceApplication(int LocalDrivingLicenseID)
        {
            InitializeComponent();

            _LocalDrivingLicenseAppID = LocalDrivingLicenseID;

            if (_LocalDrivingLicenseAppID == -1)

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
            Form frm = new frmAddEdit(ctrlPersonalInfo1.SelectedPersonID);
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
                _LocalLicenseApp = new clsLocalDrivingLicenceApp();


            }
            else
            {
                lblModeName.Text = "Edit  Local Driving Licence Application";

                ctrlPersonalInfo1.PanelDesabled();

                lblEditPerson.Enabled = true;

                _LocalLicenseApp = clsLocalDrivingLicenceApp.FindByID(_LocalDrivingLicenseAppID);

                if (_LocalLicenseApp == null)
                {
                    MessageBox.Show("No Application with ID = " + _LocalDrivingLicenseAppID, "Application Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    this.Close();

                    return;
                }

                ctrlPersonalInfo1.LoadPersonDetails(_LocalLicenseApp.Application.ApplicantPersonID);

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

            lblUser.Text = clsGlobal.CurrentUser.UserName;

        }

        public void FillApplicationObject(clsApplications Application)
        {
            Application.ApplicantPersonID = ctrlPersonalInfo1.SelectedPersonID;

            Application.AppDate = DateTime.Now;

            Application.LastStatusDate = DateTime.Now;

            Application.PaidFees = Convert.ToDouble(lblFees.Text);

            Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            Application.AppTypeID = _ApplicationType.ID;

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
            _LocalLicenseApp = clsLocalDrivingLicenceApp.FindByID(_LocalDrivingLicenseAppID);
            _Application = clsApplications.FindApplicationByID(_LocalLicenseApp.ApplicationID);

            lblID.Text = _LocalDrivingLicenseAppID.ToString();

            lblAppDate.Text =
                _Application.AppDate.ToShortDateString();

            cbLicenceClass.SelectedIndex = cbLicenceClass.FindString(clsLicenceClasses.FindClassByID(_LocalLicenseApp.LicenseClassID).Name);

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


            if (_Mode == enMode.AddNew)
            {
                FillApplicationObject(_Application);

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
                    _LocalLicenseApp,
                    licenceClass.ID);

            }

            if(_Mode == enMode.Update)
            {
                _LocalLicenseApp.Application.AppDate = DateTime.Now;
                _LocalLicenseApp.Application.Save();


                _LocalLicenseApp.LicenseClassID = licenceClass.ID;
            }

            if (CheckSaveValidity( _Application.ApplicantPersonID, licenceClass.ID))
            {
                MessageBox.Show(
                    "Choose another license class. " +
                    "The selected person already has an active application for this license class.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

              if (!_LocalLicenseApp.Save())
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

            lblID.Text = _LocalLicenseApp.ID.ToString();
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
