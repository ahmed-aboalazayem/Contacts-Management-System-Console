using System;
using ContactsBusinessLayer;

namespace Contacts_Project.Countries_Screens
{
    internal class clsCheckCountryExistScreen : clsScreen
    {
        private enum enCountryExistOptions { CheckByID = 1, CheckByName }

        private static int _ReadUserChoice()
        {
            return clsUtilities.ReadInt(1, 2);
        }

        private static void _CheckCountryByID()
        {
            Console.WriteLine("\n--------------------------------------------------------");
            Console.Write(" Enter Country ID: ");
            int countryId = clsUtilities.ReadInt(1);

            if (Country.IsCountryExist(countryId))
                ShowSuccess($"Country With ID ({countryId}) Exist");
            else
                ShowError($"Country With ID ({countryId}) DOES NOT Exist");

            Console.WriteLine("--------------------------------------------------------");
        }
        private static void _CheckCountryByName()
        {
            Console.WriteLine("\n--------------------------------------------------------");
            string countryName = clsUtilities.ReadUserInput("Enter Country Name");

            if (Country.IsCountryExist(countryName))
                ShowSuccess($"Country With Name '{clsUtilities.NormalizeName(countryName)}' Exist");
            else
                ShowError($"Country With Name '{clsUtilities.NormalizeName(countryName)}' DOES NOT Exist");

            Console.WriteLine("--------------------------------------------------------");
        }
        private static void _PerformCheckCountryOptions(enCountryExistOptions option)
        {
            switch (option)
            {
                case enCountryExistOptions.CheckByID:
                    _CheckCountryByID();
                    break;
                case enCountryExistOptions.CheckByName:
                    _CheckCountryByName();
                    break;
            }
        }
        public static void ShowCheckCountryExistScreen()
        {
            DrawHeaderScreen("CHECK COUNTRY EXISTANCE", ConsoleColor.Green);

            Console.WriteLine(" [1] Check By ID.");
            Console.WriteLine(" [2] Check By Name.");
            Console.WriteLine(" ================================================\n");

            Console.Write(" Choose an Option: ");
            _PerformCheckCountryOptions((enCountryExistOptions)_ReadUserChoice());
        }
    }
}
