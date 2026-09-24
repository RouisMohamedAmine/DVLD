using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BuisnessLayer;

namespace DVLDInterfaceLayer
{ 
    public partial class frmEditTestTypes : Form
    {
        int ID;

        clsTestTypes TestType;
        public frmEditTestTypes(int ID)
        {
            InitializeComponent();

            this.ID = ID;
        }


        public void FillTestTypeObject(ref clsTestTypes TestType)
        {
            TestType.Title = tbTitle.Text;
            TestType.Description = tbDescription.Text;
            TestType.Fees = Convert.ToDouble(tbFees.Text);

        }

        private bool _IsSaved = false;

        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Are you sure of these information?",
            "Confirm Saving",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            FillTestTypeObject(ref TestType);

            if (TestType.Save())
            {
                _IsSaved = true;

                MessageBox.Show(
                    "Cnanges saved successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }
            else
            {
                _IsSaved = false;

                MessageBox.Show(
                    "Failed to save .",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmEditTestTypes_Load(object sender, EventArgs e)
        {
            TestType = clsTestTypes.FindbyID(ID);

            lblID.Text = TestType.ID.ToString();
            tbTitle.Text = TestType.Title;
            tbDescription.Text = TestType.Description;
            tbFees.Text = TestType.Fees.ToString();
        }

        private void frmEditTestTypes_FormClosing(object sender, FormClosingEventArgs e)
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
