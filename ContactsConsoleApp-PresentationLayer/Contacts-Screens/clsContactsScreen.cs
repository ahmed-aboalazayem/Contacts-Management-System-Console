using System;

namespace Contacts_Project
{
    internal class clsContactsScreen : clsScreen
    {
        private enum enContactsMenuOptions { BackToMainMenu = 0, ListAllContacts, FindContact, AddNewContact, UpdateContact, DeleteContact }
        private static int _ReadUserChoice()
        {
            return clsUtilities.ReadInt(0, 5);
        }

        private static void _GoBackToContactsMenuScreen()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\nPress Any Key To Go Back...");
            Console.ResetColor();
            Console.ReadKey();
        }

        private static void _ShowListAllContactsScreen()
        {
            clsListAllContactsScreen.ListAllContacts();
        }
        private static void _ShowFindContactsScreen()
        {
            clsFindContactScreen.ShowFindContactScreen();
        }
        private static void _ShowAddNewContactScreen()
        {
            clsAddNewContact.ShowAddNewContactScreen();
        }
        private static void _ShowUpdateContactScreen()
        {
            clsUpdateContactScreen.ShowUpdateContactScreen();
        }
        private static void _ShowDeleteContactScreen()
        {
            clsDeleteContactScreen.ShowDeleteContactScreen();
        }

        private static void _PerformUserChoice(enContactsMenuOptions userChoice)
        {
            switch (userChoice)
            {
                case enContactsMenuOptions.ListAllContacts:
                    _ShowListAllContactsScreen();
                    break;
                case enContactsMenuOptions.FindContact:
                    _ShowFindContactsScreen();
                    break;
                case enContactsMenuOptions.AddNewContact:
                    _ShowAddNewContactScreen();
                    break;
                case enContactsMenuOptions.UpdateContact:
                    _ShowUpdateContactScreen();
                    break;
                case enContactsMenuOptions.DeleteContact:
                    _ShowDeleteContactScreen();
                    break;
                case enContactsMenuOptions.BackToMainMenu:
                    return;
            }
            _GoBackToContactsMenuScreen();
        }
        private static void _DrawMenu()
        {
            DrawHeaderScreen("CONTACTS MENU", ConsoleColor.Green);

            Console.WriteLine("\t[1] List All Contacts.");
            Console.WriteLine("\t[2] Find Contact.");
            Console.WriteLine("\t[3] Add New Contact.");
            Console.WriteLine("\t[4] Update Contact.");
            Console.WriteLine("\t[5] Delete Contact.");
            Console.WriteLine("\t[0] Back To Main Menu.\n");
            Console.WriteLine(" ===================================================");
        }
        public static void ShowContactsScreen()
        {
            enContactsMenuOptions choice;

            do
            {
                _DrawMenu();

                Console.Write(" Choose an Option [0-5]: ");
                choice = (enContactsMenuOptions)_ReadUserChoice();
                _PerformUserChoice(choice);
            } while (choice != enContactsMenuOptions.BackToMainMenu);
        }
    }
}
