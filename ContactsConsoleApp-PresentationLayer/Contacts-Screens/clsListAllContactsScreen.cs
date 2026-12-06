using System;
using System.Data;
using ContactsBusinessLayer;

namespace Contacts_Project
{
    internal class clsListAllContactsScreen : clsScreen
    {
        private static string _separator = "\u001b[32m ----------------------------------------------------------------------------------------------------------------------\u001b[0m";
        private static string _pipLine = "\u001b[32m |\u001b[0m";
        private static void _PrintTableHeader()
        {
            Console.WriteLine(_separator);
            Console.Write($"{_pipLine} {"ID",-3}{_pipLine}");
            Console.Write($"{"First Name",-15}{_pipLine}");
            Console.Write($"{"Last Name",-15}{_pipLine}");
            Console.Write($"{"Email",-20}{_pipLine}");
            Console.Write($"{"Phone",-15}{_pipLine}");
            Console.Write($"{"Address",-20}{_pipLine}");
            Console.WriteLine($"{"Country",-15}{_pipLine}");
            Console.WriteLine(_separator);
        }

        private static void _PrintContact(DataRow contact)
        {
            Console.Write($"{_pipLine} {contact["ContactID"],-3}{_pipLine}");
            Console.Write($"{clsUtilities.Truncate(contact["FirstName"].ToString(), 15),-15}{_pipLine}");
            Console.Write($"{clsUtilities.Truncate(contact["LastName"].ToString(), 15),-15}{_pipLine}");
            Console.Write($"{clsUtilities.Truncate(contact["Email"].ToString(), 20),-20}{_pipLine}");
            Console.Write($"{clsUtilities.Truncate(contact["Phone"].ToString(), 15),-15}{_pipLine}");
            Console.Write($"{clsUtilities.Truncate(contact["Address"].ToString(), 20),-20}{_pipLine}");
            Console.WriteLine($"{clsUtilities.Truncate(contact["CountryName"].ToString(), 15),-15}{_pipLine}");
        }
        private static void _PrintContactData(DataTable contacts)
        {
            foreach (DataRow contact in contacts.Rows)
            {
                _PrintContact(contact);
            }
            Console.WriteLine(_separator);
        }
        public static void ListAllContacts()
        {
            DrawHeaderScreen("ALL CONTACTS", ConsoleColor.Green, 5);

            DataTable contacts = Contact.GetAllContacts();
            if (contacts != null && contacts.Rows.Count > 0)
            {
                Console.WriteLine($"{clsUtilities.Tabs(6)}THERE ARE ({contacts.Rows.Count}) CONTACTS");
                _PrintTableHeader();
                _PrintContactData(contacts);
            }
            else
                ShowError("\t\tNO CONTACTS FOUND");
        }
    }
}
