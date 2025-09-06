using System;
using System.Data;
using DVLD_DataLayer;

namespace DVLD_BuisnessLayer
{
    public class Person
    {
        public enum enMode { AddNewMode, UpdateMode }
        public int PersonId { get; set; }
        public int NationalId { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public int CountryId { get; set; }
        public string ImageUrl { get; set; }
        public char Gender { get; set; }
        public string Phone { get; set; }
        public enMode Mode { get; set; } = enMode.AddNewMode;

        public Person() { }

        private Person(int personId, int nationalId, string firstName, string secondName
            , string thirdName, string lastName, DateTime birthDate
            , string address, string email, int countryId, string imageUrl, char gender, string phone)
        {
            PersonId = personId;
            NationalId = nationalId;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            BirthDate = birthDate;
            Address = address;
            Email = email;
            CountryId = countryId;
            ImageUrl = imageUrl;
            Gender = gender;
            Phone = phone;

            Mode = enMode.UpdateMode;
        }

        public static Person Find(int NationalId)
        {
            int personid = 0, countryid = 0;
            string firstname = "", secondname = ""
                , thirdname = "", lastName = ""
                , address = "", email = "", imageurl = "", phone = "";
            char gender = 'F';
            DateTime birthDate = DateTime.MinValue;
            if (DAO_Person.GetPersonByNationalId(ref personid, NationalId, ref firstname
                , ref secondname, ref thirdname, ref lastName, ref birthDate, ref address
                , ref email, ref countryid, ref imageurl, ref gender, ref phone))
            {
                return new Person(personid, NationalId, firstname, secondname, thirdname
                    , lastName, birthDate, address, email, countryid, imageurl, gender, phone);
            }
            return null;
        }
        private bool _AddNewPerson()
        {
            int NewId = DAO_Person.AddPerson(NationalId, FirstName, SecondName
                , ThirdName, LastName, BirthDate, Address, Email
                , CountryId, ImageUrl, Gender, Phone);
            if (NewId > 0)
            {
                PersonId = NewId;
                return true;
            }
            return false;
        }
        private bool _UpdatePerson()
        {
            return DAO_Person.UpdatePerson(PersonId, NationalId, FirstName
                , SecondName, ThirdName, LastName, BirthDate, Address
                , Email, CountryId, ImageUrl, Gender, Phone);
        }
        public bool SaveChanges()
        {
            switch (Mode)
            {
                case enMode.AddNewMode:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.UpdateMode;
                        return true;
                    }
                    else
                        return false;
                case enMode.UpdateMode:
                    return _UpdatePerson();
                default:
                    return false;
            }
        }
        public static DataTable GetPeople()
        {
            return DAO_Person.GetPeople();
        }
    }
}
