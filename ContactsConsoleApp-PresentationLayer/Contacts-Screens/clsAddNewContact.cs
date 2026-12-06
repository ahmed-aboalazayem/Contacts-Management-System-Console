using System;
using System.Data;
using ContactsBusinessLayer;

namespace Contacts_Project
{
    internal class clsAddNewContact : clsScreen
    {
        private static void _ReadCounty(Contact contact)
        {
            ShowAvailableCountries();

            Console.Write(" Country ID: ");
            int countryId= clsUtilities.ReadInt();

            while(!Country.IsCountryExist(countryId))
            {
                ShowError($"Country With ID [{countryId}] Does NOT Exist");
                Console.Write(" Please Enter a Valid Country ID: ");
                countryId = clsUtilities.ReadInt();
            }

            contact.CountryID = countryId;
        }
        private static Contact _ReadContactData()
        {
            Contact contact = new Contact();
            contact.FirstName = clsUtilities.ReadUserInput("First Name");
            contact.LastName = clsUtilities.ReadUserInput("Last Name ");
            contact.Email = clsUtilities.ReadUserInput("Email     ");
            contact.Phone = clsUtilities.ReadUserInput("Phone     ");
            contact.Address = clsUtilities.ReadUserInput("Address   ");
            _ReadCounty(contact);

            return contact;
        }

        public static void ShowAddNewContactScreen()
        {
            DrawHeaderScreen("ADD NEW CONTACT", ConsoleColor.Green);
            Contact contact = _ReadContactData();

            PrintContactCard(contact, true);

            if (clsUtilities.Confirm("Add This Contact"))
            {
                if (contact.Save())
                {
                    ShowSuccess("CONTACT SAVED SUCCESSFULLY");
                }
                else
                {
                    ShowError("SOMETHING WENT WRONG");
                }
            }
            else
            {
                ShowError("OPERATION CANCELED");
            }
        }
    }
}
