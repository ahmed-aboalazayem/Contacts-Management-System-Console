using System;
using ContactsBusinessLayer;

namespace Contacts_Project
{
    internal class clsDeleteContactScreen : clsScreen
    {
        private static void _PrintCurrentData(Contact contact)
        {
            Console.WriteLine("\n--------------------------------------------------");
            Console.WriteLine("\t\tCURRENT DATA");
            Console.WriteLine("--------------------------------------------------");
            PrintContactCard(contact);
        }
        public static void ShowDeleteContactScreen()
        {
            DrawHeaderScreen("DELETE CONTACT");

            Console.Write(" Enter Contact ID: ");
            int contactId = clsUtilities.ReadInt(1);
            Contact contact = Contact.Find(contactId);


            if (contact == null)
            {
                ShowError($"CONTACT WITH ID ({contactId}) DOES NOT FOUND");
                return;
            }

            _PrintCurrentData(contact);

            if (!clsUtilities.Confirm("Delete This Contact"))
            {
                ShowError("OPERATION IS CANCELD");
                return;
            }


            if (Contact.DeleteContact(contactId))
                ShowSuccess("CONTACT DELETED SUCCESSFULLY");
            else
                ShowError("SOMETHING WENT WRONG");
        }
    }
}
