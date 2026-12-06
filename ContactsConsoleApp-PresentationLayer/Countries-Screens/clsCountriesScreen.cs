using System;

namespace Contacts_Project.Countries_Screens
{
    internal class clsCountriesScreen : clsScreen
    {
        private enum enCountriesMenuChoices
        {
            BackToMainMenu = 0,
            ListAllCountries,
            FindCountryByID,
            FindCountryByName,
            AddNewCountry,
            UpdateCountry,
            DeleteCountry,
            CheckIfCountryExists
        }
        private static int _ReadUserChoice(string message)
        {
            Console.Write($" {message}: ");
            return clsUtilities.ReadInt(0, 7);
        }

        private static void BackToCountriesMenu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\nPress any key to go back...");
            Console.ResetColor();
            Console.ReadKey();
        }

        private static void _ShowListAllCountriesScreen()
        {
            clsListAllCountriesScreen.ShowListAllCountriesScreen();
        }
        private static void _ShowFindCountryByIDScreen()
        {
            clsFindCountryScreen.ShowFindCountryByIDScreen();
        }
        private static void _ShowFindCountryByNameScreen()
        {
            clsFindCountryScreen.ShowFindCountryByNameScreen();
        }
        private static void _ShowAddNewCountryScreen()
        {
            clsAddNewCountry.ShowAddNewCountryScreen();
        }
        private static void _ShowUpdateCountryScreen()
        {
            clsUpdateCountryScreen.ShowUpdateCountryScreen();
        }
        private static void _ShowDeleteCountryScreen()
        {
            clsDeleteCountryScreen.ShowDeleteCountryScreen();
        }
        private static void _ShowCheckCountryExistScreen()
        {
            clsCheckCountryExistScreen.ShowCheckCountryExistScreen();
        }

        private static void _PerformCountriesMenuChoices(enCountriesMenuChoices userChoice)
        {
            switch (userChoice)
            {
                case enCountriesMenuChoices.ListAllCountries:
                    _ShowListAllCountriesScreen();
                    break;
                case enCountriesMenuChoices.FindCountryByID:
                    _ShowFindCountryByIDScreen();
                    break;
                case enCountriesMenuChoices.FindCountryByName:
                    _ShowFindCountryByNameScreen();
                    break;
                case enCountriesMenuChoices.AddNewCountry:
                    _ShowAddNewCountryScreen();
                    break;
                case enCountriesMenuChoices.UpdateCountry:
                    _ShowUpdateCountryScreen();
                    break;
                case enCountriesMenuChoices.DeleteCountry:
                    _ShowDeleteCountryScreen();
                    break;
                case enCountriesMenuChoices.CheckIfCountryExists:
                    _ShowCheckCountryExistScreen();
                    break;
                case enCountriesMenuChoices.BackToMainMenu:
                    return;
            }

            BackToCountriesMenu();
        }

        private static void _DrawMenu()
        {
            DrawHeaderScreen("COUNTRIES MENU", ConsoleColor.Green);

            Console.WriteLine(" [1] List All Countries.");
            Console.WriteLine(" [2] Find Country By ID.");
            Console.WriteLine(" [3] Find Country By Name.");
            Console.WriteLine(" [4] Add New Country.");
            Console.WriteLine(" [5] Update Country.");
            Console.WriteLine(" [6] Delete Country.");
            Console.WriteLine(" [7] Check If Country Exists.");
            Console.WriteLine(" [0] Back To Main Menu.");
            Console.WriteLine(" ================================================\n");
        }

        public static void ShowCountriesScreen()
        {
            enCountriesMenuChoices choice;
            do
            {
                _DrawMenu();
                choice = (enCountriesMenuChoices)_ReadUserChoice("Choose an option [0-7]");
                _PerformCountriesMenuChoices(choice);
            } while (choice != enCountriesMenuChoices.BackToMainMenu);
        }
    }
}
