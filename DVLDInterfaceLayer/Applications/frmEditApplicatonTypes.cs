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
    public partial class frmEditApplicationType : Form
    {
        clsApplicationTypes AppType;

        int ID;

        public frmEditApplicationType(int ID)
        {
            InitializeComponent();

            this.ID = ID;

        }

        public void FillAppTypeObject(ref clsApplicationTypes AppType)
        {
            AppType.Title = tbTitle.Text;
            AppType.Fees = Convert.ToDouble(tbFees.Text);

        }

        private bool _IsSaved = false;
        private void btnSave_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Are you sure of these information?",
            "Confirm Saving",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

                FillAppTypeObject(ref AppType);

                if (AppType.Save())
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

        private void frmEditApplicationType_Load(object sender, EventArgs e)
        {
            AppType = clsApplicationTypes.FindbyID(ID);

            lblID.Text = AppType.ID.ToString();
            tbTitle.Text = AppType.Title;
            tbFees.Text = AppType.Fees.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmEditApplicationType_FormClosing(object sender, FormClosingEventArgs e)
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
