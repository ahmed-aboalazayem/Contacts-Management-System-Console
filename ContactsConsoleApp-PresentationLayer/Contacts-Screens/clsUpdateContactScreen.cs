using System;
using ContactsBusinessLayer;

namespace Contacts_Project
{
    internal class clsUpdateContactScreen : clsScreen
    {
        
        private static void _ReadCountry(Contact contact)
        {
            ShowAvailableCountries();

            while (true)
            {
                string input = clsUtilities.ReadOrKeep("Country ID", contact.CountryID.ToString());
                if (int.TryParse(input, out int id) && Country.IsCountryExist(id))
                {
                    contact.CountryID = id;
                    return;
                }
                ShowError("INVALID COUNTRY ID");
            }
        }

        private static void _ReadContactData(Contact contact)
        {
            contact.FirstName = clsUtilities.ReadOrKeep($"First Name ", contact.FirstName);
            contact.LastName = clsUtilities.ReadOrKeep($"Last Name ", contact.LastName);
            contact.Email = clsUtilities.ReadOrKeep($"Email     ", contact.Email);
            contact.Phone = clsUtilities.ReadOrKeep($"Phone     ", contact.Phone);
            contact.Address = clsUtilities.ReadOrKeep($"Address   ", contact.Address);
            _ReadCountry(contact);
        }

        private static Contact _GetContactData(int contactId)
        {
            return Contact.Find(contactId);
        }
        private static bool _PrintContactData(Contact oldContact)
        {
            if (oldContact != null)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("\t\tCURRENT DATA");
                Console.WriteLine("--------------------------------------------------");
                PrintContactCard(oldContact);

                return true;
            }
            return false;
        }

        private static bool _UpdateContactData(Contact contact)
        {
            if (clsUtilities.Confirm("Update This Contact"))
            {
                if (contact.Save())
                {
                    ShowSuccess("CONTACT UPDATED SUCCESSFULLY");
                    return true;
                }
                else
                {
                    ShowError("SOMETHING WENT WRONG");
                    return false;
                }
            }
            else
            {
                ShowError("OPERATION IS CANCELD");
                return false;
            }
        }
        public static void ShowUpdateContactScreen()
        {
            DrawHeaderScreen("UPDATE CONTACTS", ConsoleColor.Green);

            Console.Write(" Enter Contact ID: ");
            Contact contact = _GetContactData(clsUtilities.ReadInt(1));

            if (_PrintContactData(contact))
            {
                Console.WriteLine(" -->(Press Enter to keep the current value)<--\n");
                _ReadContactData(contact);
                _UpdateContactData(contact);
            }
            else
                ShowError("THE CONTACT DOES NOT EXIST");
        }
    }
}
