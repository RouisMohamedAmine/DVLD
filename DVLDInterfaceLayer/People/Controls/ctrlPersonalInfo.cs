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
    public partial class ctrlPersonalInfo : UserControl
    {
        private clsPerson _Person;
        public ctrlPersonalInfo()
        {
            InitializeComponent();

            cbFindPerson.SelectedIndex = 0;
        }

        enum enFindMode
        {
            ID = 0, NationalNO = 1
        };

        enFindMode enFind = enFindMode.ID;

        public int SelectedPersonID
        {
            get
            {
                return ctrlShowDetails1.PersonID;
            }

            set
            {
                ctrlShowDetails1.PersonID = value;
            }

        }

        public void PanelDesabled()
        {
            panel1.Enabled = false;
        }

        public void PanelEnabled()
        {
            panel1.Enabled = true;
        }

        public void LoadPersonDetails(int PersonID)
        {
            ctrlShowDetails1.LoadPersonDetails(PersonID);
        }

        private void cbFindPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbFindPerson.SelectedIndex)
            {
                case 0:

                    enFind = enFindMode.ID;

                    break;

                case 1:

                    enFind = enFindMode.NationalNO;

                    break;
            }
        }

        public event Action OnSearchCompleted;

        public bool IsHasUser { get; private set; } = false;
        private void btnSearchUser_Click(object sender, EventArgs e)
        {
            switch (enFind)
            {
                case enFindMode.ID:

                    int.TryParse(tbFindPerson.Text, out int PersonID);

                    _Person = DVLD_BuisnessLayer.clsPerson.FindbyID(PersonID);

                    if (_Person != null)
                    {
                        ctrlShowDetails1.LoadPersonDetails(PersonID);

                        break;
                    }

                    else
                    {
                        MessageBox.Show("Person With ID. : " + tbFindPerson.Text + " Does not Exist in The System", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);

                        ctrlShowDetails1.ResetPersonInfo();

                    }

                    break;

                case enFindMode.NationalNO:

                    _Person = DVLD_BuisnessLayer.clsPerson.FindbyNationalNumber(tbFindPerson.Text);

                    if (_Person != null)
                    {
                        ctrlShowDetails1.LoadPersonDetails(_Person.PersonID);

                        break;
                    }

                    else
                    {
                        MessageBox.Show("Person With Natonal No. : " + tbFindPerson.Text + " Does not Exist in The System", "Error",
                                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    break;
            }


            if (clsUser.FindUserbyPersonID(ctrlShowDetails1.PersonID) != null)
            {
                IsHasUser = true;
            }

            else
                IsHasUser = false;

            OnSearchCompleted?.Invoke();

        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEdit frm = new frmAddEdit(-1);

            frm.PersonSaved += _ => ctrlShowDetails1.ShowPersonID(SelectedPersonID);

            frm.ShowDialog();
        }

        private void ctrlUserPersonalInfo_Load(object sender, EventArgs e)
        {
             
        }

        private void ctrlShowDetails1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
