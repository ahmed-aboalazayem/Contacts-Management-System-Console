using System;
using ContactsBusinessLayer;

namespace Contacts_Project
{
    internal class clsFindContactScreen: clsScreen
    {
        public static void ShowFindContactScreen()
        {
            DrawHeaderScreen("FIND CONTACT", ConsoleColor.Green);

            Console.Write(" Enter Contact ID To Search For: ");
            int contactId = clsUtilities.ReadInt(1);
            Contact contact = Contact.Find(contactId);

            if(contact == null)
            {
                ShowError($"CONTACT WITH ID ({contactId}) WAS NOT FOUND");
                return;
            }
            
            PrintContactCard(contact);
        }
    }
}
