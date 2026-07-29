using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HospitalPatientManagementSystem
{
    public partial class InsertPatientData : Form
    {
        public InsertPatientData()
        {
            InitializeComponent();

            cmbBlood.Items.Add("A+");
            cmbBlood.Items.Add("A-");
            cmbBlood.Items.Add("B+");
            cmbBlood.Items.Add("B-");
            cmbBlood.Items.Add("AB+");
            cmbBlood.Items.Add("AB-");
            cmbBlood.Items.Add("O+");
            cmbBlood.Items.Add("O-");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (txtID.Text == "" ||
                txtName.Text == "" ||
                txtAge.Text == "" ||
                txtPhone.Text == "" ||
                txtAddress.Text == "" ||
                cmbBlood.SelectedIndex == -1 ||
                (!rdoMale.Checked && !rdoFemale.Checked))
            {
                MessageBox.Show("Please fill all required fields!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            string id = txtID.Text;
            string name = txtName.Text;
            string age = txtAge.Text;
            string phone = txtPhone.Text;
            string address = txtAddress.Text;
            string disease = txtDisease.Text;
            string bloodType = cmbBlood.Text;
            string gender = rdoMale.Checked ? "Male" : "Female";


            Patient p = new Patient();
            p.ID = txtID.Text;
            p.Name = txtName.Text;
            p.Age = txtAge.Text;
            p.Gender = gender;
            p.BloodType = cmbBlood.Text;
            p.Phone = txtPhone.Text;
            p.Address = txtAddress.Text;
            p.Disease = txtDisease.Text;
            p.AdmissionDate = dtpDate.Value;

            PatientRepository.Patients.Add(p);
            MessageBox.Show(
                "Patient Saved Successfully!\n\n" +
                "ID: " + id +
                "\nName: " + name +
                "\nAge: " + age +
                "\nGender: " + gender +
                "\nBlood Type: " + bloodType +
                "\nPhone: " + phone +
                "\nAddress: " + address +
                "\nDisease: " + disease,
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            txtName.Clear();
            txtAge.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            txtDisease.Clear();

            cmbBlood.SelectedIndex = -1;

            rdoMale.Checked = false;
            rdoFemale.Checked = false;

            dtpDate.Value = DateTime.Now;
        }
        private void btnExit1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
