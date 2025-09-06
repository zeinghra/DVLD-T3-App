using System.Windows.Forms;
using DVLD_BuisnessLayer;

namespace DVLD_PresentationLayer.People
{
    public partial class ctrlPersonDetails : UserControl
    {

        private void _FillInPersonDetails(Person person)
        {
            lblPersonId.Text = person.PersonId.ToString();
            lblNationalId.Text = person.NationalId.ToString();
            lblName.Text = person.FirstName + " " + person.SecondName + " " + person.ThirdName + " " + person.LastName;
            lblGender.Text = person.Gender.ToString();
            lblEmail.Text = person.Email;
            lblAddress.Text = person.Address;
            lblBirthDate.Text = person.BirthDate.ToShortDateString();
            lblPhone.Text = person.Phone;
            lblCountry.Text = Country.GetCountryById(person.CountryId).CountryName;

            if (string.IsNullOrEmpty(person.ImageUrl))
            {
                if (person.Gender == 'M')
                    pbAvatar.Image = Properties.Resources.man;
                else if (person.Gender == 'F')
                    pbAvatar.Image = Properties.Resources.woman;
            }
            else
                pbAvatar.ImageLocation = person.ImageUrl;
        }

        public ctrlPersonDetails()
        {
            InitializeComponent();
        }

        public void LoadPersonDetails(int NationalId)
        {
            Person p = Person.Find(NationalId);
            if (p != null)
                _FillInPersonDetails(p);
            else
                MessageBox.Show("The Person was not found");
        }
    }
}