using Contacts_Project.Countries_Screens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contacts_Project
{
    internal class clsMainMenuScreen: clsScreen
    {
        private enum enMainMenuOptions { Exit = 0, ManageContacts = 1, ManageCountries = 2}
        private static int _ReadUserChoice()
        {
            return clsUtilities.ReadInt(0, 2);
        }

        private static void _GoodByeScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\t\t\t\t== GOODBYE :-) ==");
            Console.ResetColor();
        }
        
        private static void _ShowContactsManagementScreen()
        {
            clsContactsScreen.ShowContactsScreen();
        }
        private static void _ShowCountriesManagementScreen()
        {
            clsCountriesScreen.ShowCountriesScreen();
        }

        private static void _PerformUserChoice(enMainMenuOptions userChoice)
        {
            switch(userChoice)
            {
                case enMainMenuOptions.ManageContacts:
                    _ShowContactsManagementScreen();
                    break;
                case enMainMenuOptions.ManageCountries:
                    _ShowCountriesManagementScreen();
                    break;
                case enMainMenuOptions.Exit:
                    _GoodByeScreen();
                    break;
            }
        }

        private static void _DrawMenu()
        {
            DrawHeaderScreen("CONTACTS MANAGEMENT", ConsoleColor.Green);

            Console.WriteLine("\t[1] Manage Contacts.");
            Console.WriteLine("\t[2] Manage Countries.");
            Console.WriteLine("\t[0] Exit.\n");
            Console.WriteLine(" ===================================================");
        }
        public static void ShowMainMenuScreen()
        {
            enMainMenuOptions choice;
            do
            {
                _DrawMenu();
                Console.Write(" Choose an Option [0-2]: ");
                choice = (enMainMenuOptions)_ReadUserChoice();
                _PerformUserChoice(choice);
            } while (choice != enMainMenuOptions.Exit);
        }
    }
}
