using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using ContactsDataAccessLayer;

namespace ContactsBusinessLayer
{
    public class Contact
    {
        public int ContactID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public int CountryID { get; set; }
        public string CountryName { get; set; }
        
        private enum enMood { UpdateMood, AddNewMood}
        private enMood _mood;

        public Contact()
        {
            ContactID = -1;
            FirstName = "";
            LastName = "";
            Email = "";
            Phone = "";
            Address = "";
            int CountryId = -1;
            CountryName = "";

            _mood = enMood.AddNewMood;
        }
        private Contact(int contactId, string firstName, string lastName, string email, string phone, string address, int countryId, string countryName)
        {
            ContactID = contactId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            Address = address;
            CountryID = countryId;
            CountryName = countryName;

            _mood = enMood.UpdateMood;
        }

        private bool _AddNewContact()
        {
            ContactID = ContactData.AddNewContact(FirstName, LastName, Email, Phone, Address, CountryID);

            return (ContactID != -1);
        }

        private bool _UpdateContact()
        {
            return ContactData.UpdateContact(ContactID, FirstName, LastName, Email, Phone, Address, CountryID);
        }

        public static Contact Find(int Id)
        {
            string firstName = "", lastName = "", email = "", phone = "", address = "", countryName = "";
            int countryId = -1;

            if(ContactData.GetContactById(Id, ref firstName, ref lastName, ref email, ref phone, ref address, ref countryId, ref countryName))
            {
                return new Contact(Id, firstName, lastName, email, phone, address, countryId, countryName);
            }
            else
            {
                return null;
            }
        }

        public static bool DeleteContact(int id)
        {
            return ContactData.DeleteContactByID(id);
        }

        public static DataTable GetAllContacts()
        {
            return ContactData.GetAllContacts();
        }

        public static bool IsContactExist(int contactId)
        {
            return ContactData.IsContactExist(contactId);
        }


        public bool Save()
        {
            switch(_mood)
            {
                case enMood.AddNewMood:
                    if(_AddNewContact())
                    {
                        _mood = enMood.UpdateMood;
                        return true;
                    }
                    break;
                case enMood.UpdateMood:
                    return _UpdateContact();
            }
            return false;
        }
    }
}
