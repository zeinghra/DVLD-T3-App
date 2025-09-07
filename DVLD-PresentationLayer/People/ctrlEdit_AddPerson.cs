using System;
using System.Data;
using System.Windows.Forms;
using DVLD_BuisnessLayer;

namespace DVLD_PresentationLayer.People
{
    public partial class ctrlEdit_AddPerson : UserControl
    {
        public enum enMode { Add, Edit }
        private enMode CurrentMode;
        private Person person;
        private void _FillComboBox()
        {
            DataTable dtCountries = Country.GetAllCountries();
            foreach (DataRow row in dtCountries.Rows)
            {
                cbxCountry.Items.Add(row["country_name"]);
            }
        }
        private void _SetDefaultAvatar()
        {
            if (person.Gender == 'M')
                pbAvatar.Image = Properties.Resources.man;
            else if (person.Gender == 'F')
                pbAvatar.Image = Properties.Resources.woman;
        }
        private void _UpdateDefaultAvatar()
        {
            if (rbFemale.Checked)
                pbAvatar.Image = Properties.Resources.woman;
            else if (rbMale.Checked)
                pbAvatar.Image = Properties.Resources.man;
        }
        private void _SetAllowedDatePickerRange()
        {
            dateTimePicker1.MaxDate = DateTime.Now.AddYears(-18);
        }
        private void _LoadPersonData()
        {
            lblPersonId.Text = person.PersonId.ToString();
            txbNationalNumber.Text = person.NationalId.ToString();
            txbFirstName.Text = person.FirstName;
            txbSecondName.Text = person.SecondName;
            txbThirdName.Text = person.ThirdName;
            txbLastName.Text = person.LastName;
            if (person.Gender == 'M')
                rbMale.Checked = true;
            else if (person.Gender == 'F')
                rbFemale.Checked = true;
            txbEmail.Text = person.Email;
            txbAddress.Text = person.Address;
            dateTimePicker1.Value = person.BirthDate;
            txbPhone.Text = person.Phone;
            cbxCountry.SelectedItem = Country.GetCountryById(person.CountryId).CountryName;
            if (string.IsNullOrEmpty(person.ImageUrl))
                _SetDefaultAvatar();
            else
                pbAvatar.ImageLocation = person.ImageUrl;
        }
        private bool _IsFieldEmpty(TextBox c)
        {
            if (string.IsNullOrWhiteSpace(c.Text))
                return true;
            return false;
        }
        private bool _IsFieldValid(TextBox c)
        {
            if (_IsFieldEmpty(c))
            {
                errorProvider1.SetError(c, "This Field is Required");
                return false;
            }
            errorProvider1.SetError(c, string.Empty);
            return true;
        }
        private bool _IsInputValid()
        {
            if (!_IsFieldValid(txbFirstName))
                return false;
            if (!_IsFieldValid(txbSecondName))
                return false;
            if (!_IsFieldValid(txbThirdName))
                return false;
            if (!_IsFieldValid(txbLastName))
                return false;
            if (!_IsFieldValid(txbEmail))
                return false;
            if (!_IsFieldValid(txbAddress))
                return false;
            if (!_IsFieldValid(txbPhone) || !int.TryParse(txbPhone.Text, out int phoneNumber))
                if (txbPhone.Text.Length != 10)
                {
                    errorProvider1.SetError(txbPhone, "Phone Number Must be 10 Digits");
                    return false;
                }
                else
                {
                    errorProvider1.SetError(txbPhone, string.Empty);
                    return false;
                }
            // calculate the least required date of birth (18 years before today)
            DateTime leastDateOfBirth = DateTime.Now.AddYears(-18);
            if (dateTimePicker1.Value > leastDateOfBirth)
            {
                errorProvider1.SetError(dateTimePicker1, "Person must be at least 18 years old");
                return false;
            }
            else
            {
                errorProvider1.SetError(dateTimePicker1, string.Empty);
            }

            return true;
        }
        private void _ReadPersonData(Person p)
        {
            p.FirstName = txbFirstName.Text;
            p.SecondName = txbSecondName.Text;
            p.ThirdName = txbThirdName.Text;
            p.LastName = txbLastName.Text;
            p.Email = txbEmail.Text;
            p.Address = txbAddress.Text;
            p.Phone = txbPhone.Text;
            p.BirthDate = dateTimePicker1.Value;
            if (txbNationalNumber.Text[0] == 'n' || txbNationalNumber.Text[0] == 'N')
                p.NationalId = int.Parse(txbNationalNumber.Text.Substring(1));
            else
                p.NationalId = int.Parse(txbNationalNumber.Text);
            if (rbMale.Checked)
                p.Gender = 'M';
            else if (rbFemale.Checked)
                p.Gender = 'F';
            p.CountryId = Country.GetCountryByName(cbxCountry.SelectedItem.ToString()).CountryId;
        }

        public event EventHandler PersonNotFound;
        public event EventHandler CloseControl;

        public ctrlEdit_AddPerson()
        {
            InitializeComponent();
            _FillComboBox();

            _SetAllowedDatePickerRange();
            CurrentMode = enMode.Add;
            person = new Person();
        }
        public ctrlEdit_AddPerson(int PersonId)
        {
            InitializeComponent();
            person = Person.Find(PersonId);
            _FillComboBox();
            _SetAllowedDatePickerRange();
            if (person == null)
                if (MessageBox.Show("The Person was not found Do You Wish To Add Person?"
                    , "Person Not Found", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    CurrentMode = enMode.Add;
                else
                {
                    // TODO: Activate Person Not Found Event
                    PersonNotFound?.Invoke(this, EventArgs.Empty);
                }
            else
            {
                CurrentMode = enMode.Edit;
                // Load Person Data
                _LoadPersonData();
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_IsInputValid())
                return;

            switch (CurrentMode)
            {
                case enMode.Add:
                    person = new Person();
                    _ReadPersonData(person);
                    if (person.SaveChanges())
                    {
                        MessageBox.Show("Person Added Successfully");
                        lblPersonId.Text = person.PersonId.ToString();
                    }
                    else
                        MessageBox.Show("Failed to Add Person");
                    break;
                case enMode.Edit:
                    _ReadPersonData(person);
                    if (person.SaveChanges())
                        MessageBox.Show("Person Updated Successfully");
                    else
                        MessageBox.Show("Failed to Update Person");
                    break;
                default:
                    MessageBox.Show("Invalid Mode");
                    return;
            }

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: activate close event
            CloseControl?.Invoke(this, EventArgs.Empty);
        }
        private void btnRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            person.ImageUrl = null;
            _UpdateDefaultAvatar();
        }
        private void btnChangeImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.InitialDirectory = @"C:\";
            openFileDialog1.Title = "Select Person Avatar";
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string newFileLocation = string.Concat(@"C:\DVLD Images\", Guid.NewGuid().ToString(), ".png");
                System.IO.File.Copy(openFileDialog1.FileName, newFileLocation);
                person.ImageUrl = newFileLocation;
                pbAvatar.ImageLocation = person.ImageUrl;
            }
        }
    }
}