using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BuisnessLayer;

namespace DVLDInterfaceLayer
{
    public partial class frmManagePeople : Form
    {
        public frmManagePeople()
        {
            InitializeComponent();

            cbPeopleFilter.SelectedIndex = 0;

            tbPeopleFilter.Visible = false;
            cbGender.Visible = false;

        }

        enum enFilterMode {ID=0,NationalNO=1,FN=2,SN=3,TN=4,LN=5,
                           Nationality=6,Gender=7,Phone=8,Email=9};

        enFilterMode enFilter = enFilterMode.ID;

        private void frmManagePeople_Load(object sender, EventArgs e)
        {

            dgvMangePeople.DataSource = DVLD_BuisnessLayer.clsPerson.GetAllPeople();
            lblPeopleRecords.Text = dgvMangePeople.RowCount.ToString();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbPeopleFilter.SelectedIndex)
            {
                case 0:

                    GetAllPeople();

                    HideAllFilters();

                    break;

                case 1:

                    enFilter = enFilterMode.ID;

                    ShowTextFilter();

                     break;

                case 2:

                    enFilter = enFilterMode.NationalNO;

                    ShowTextFilter();

                    break;

                case 3:

                    enFilter = enFilterMode.FN;

                    ShowTextFilter();
                        
                     break;

                case 4:

                    enFilter = enFilterMode.SN;

                    ShowTextFilter();

                    break ;

                case 5:

                    enFilter = enFilterMode.TN;

                    ShowTextFilter();

                    break ;

                case 6:

                    enFilter = enFilterMode.LN;

                    ShowTextFilter();

                    break ;

                case 7:

                    enFilter = enFilterMode.Nationality;

                    ShowTextFilter();

                    break;

                case 8:

                    enFilter = enFilterMode.Gender;

                    ShowGenderFilter();

                    break;



                case 9:

                    enFilter = enFilterMode.Phone;

                    ShowTextFilter();

                    break;

                case 10:

                    enFilter = enFilterMode.Email;

                    ShowTextFilter();

                    break;
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            switch (enFilter)
            {
                case enFilterMode.ID:

                    if (int.TryParse(tbPeopleFilter.Text, out int PersonID))
                        dgvMangePeople.DataSource = clsPerson.FilterbyID(PersonID);

                    break;

                case enFilterMode.NationalNO:

                    dgvMangePeople.DataSource = clsPerson.FilterbyNationalNumber(tbPeopleFilter.Text);
                    break;

                case enFilterMode.FN:

                    dgvMangePeople.DataSource = clsPerson.FilterbyFirstName(tbPeopleFilter.Text);
                    break;

                case enFilterMode.SN:

                    dgvMangePeople.DataSource = clsPerson.FilterbySecondName(tbPeopleFilter.Text);
                    break;

                case enFilterMode.TN:

                    dgvMangePeople.DataSource = clsPerson.FilterbyThirdName(tbPeopleFilter.Text);
                    break;

                case enFilterMode.LN:

                    dgvMangePeople.DataSource = clsPerson.FilterbyLastName(tbPeopleFilter.Text);
                    break;

                case enFilterMode.Nationality:

                   
                    dgvMangePeople.DataSource = clsPerson.FilterbyNationality(tbPeopleFilter.Text);
                    break;

                case enFilterMode.Gender:

                    break;

                case enFilterMode.Phone:

                    dgvMangePeople.DataSource = clsPerson.FilterbyPhone(tbPeopleFilter.Text);
                    break;

                case enFilterMode.Email:

                    dgvMangePeople.DataSource = clsPerson.FilterbyEmail(tbPeopleFilter.Text);
                    break;
            }
        }

        private void GetAllPeople()
        {
            dgvMangePeople.DataSource = DVLD_BuisnessLayer.clsPerson.GetAllPeople();
            lblPeopleRecords.Text = dgvMangePeople.RowCount.ToString();
        }

        private void cbGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvMangePeople.DataSource = clsPerson.FilterbyGender(cbGender.Text);
        }

        private void ShowTextFilter()
        {
            tbPeopleFilter.Visible = true;
            cbGender.Visible = false;
        }

        private void ShowGenderFilter()
        {
            tbPeopleFilter.Visible = false;
            cbGender.Visible = true;
        }

        private void HideAllFilters()
        {
            tbPeopleFilter.Visible = false;
            cbGender.Visible = false;
        }


        private void btnClose_Click(object sender, EventArgs e)
        {   
                this.Close();
        }


        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if(e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvMangePeople.ClearSelection();

                dgvMangePeople.Rows[e.RowIndex].Selected = true;

                dgvMangePeople.CurrentCell = dgvMangePeople.Rows[e.RowIndex].Cells[0];

            }

        }

        private void deletePersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show( "Are you sure you want to delete this person?","Confirm Delete",
                                                    MessageBoxButtons.YesNo,MessageBoxIcon.Warning);


            if (result == DialogResult.Yes)
            {
                if (DVLD_BuisnessLayer.clsPerson.Delete(Convert.ToInt32(dgvMangePeople.CurrentRow.Cells[0].Value)))
                    MessageBox.Show("Person deleted Succesfully", "Succesfull", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("This Person Could Not be deleted,it may be linked to other records in the System ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                GetAllPeople();
            }

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmPersonDetails(Convert.ToInt32(dgvMangePeople.CurrentRow.Cells[0].Value));

            frm.ShowDialog();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEdit frm = new frmAddEdit(-1);

            frm.PersonSaved += _ => GetAllPeople();

            frm.ShowDialog();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEdit frm = new frmAddEdit(-1);

            frm.PersonSaved += _ => GetAllPeople();

            frm.ShowDialog();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feauture is not Implemented yet", "Not Implemented", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feauture is not Implemented yet", "Not Implemented", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void editPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEdit frm = new frmAddEdit(Convert.ToInt32(dgvMangePeople.CurrentRow.Cells[0].Value));

            frm.PersonSaved += _ => GetAllPeople();

            frm.ShowDialog();
        }

        private void frmManagePeople_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure You Want to Close?", "Confirm",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                    e.Cancel = true;

            }
        }
    }
}
