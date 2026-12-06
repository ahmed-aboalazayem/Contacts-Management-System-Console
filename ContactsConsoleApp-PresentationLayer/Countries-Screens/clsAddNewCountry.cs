using System;
using ContactsBusinessLayer;

namespace Contacts_Project.Countries_Screens
{
    internal class clsAddNewCountry : clsScreen
    {
        private static Country _ReadCountryData()
        {
            Country country = new Country();

            Console.WriteLine("\n-------------------------------------------");
            country.CountryName = clsUtilities.NormalizeName(clsUtilities.ReadUserInput("Country Name"));
            while (Country.IsCountryExist(country.CountryName))
            {
                ShowError($"THE COUNTRY '{clsUtilities.NormalizeName(country.CountryName)}' ALREADY EXISTS");
                country.CountryName = clsUtilities.NormalizeName(clsUtilities.ReadUserInput("Country Name"));
            }

            country.Code = clsUtilities.ReadUserInput("Country Code").ToUpper();
            country.PhoneCode = clsUtilities.ReadUserInput("Phone Code  ");
            Console.WriteLine("-------------------------------------------");

            return country;
        }
        public static void ShowAddNewCountryScreen()
        {
            DrawHeaderScreen("ADD NEW COUNTRY", ConsoleColor.Green);

            Country country = _ReadCountryData();
            if (clsUtilities.Confirm("Add This Country"))
            {
                if (country.Save())
                {
                    ShowSuccess("COUNTRY ADDED SUCCESSFULLY");
                }
                else
                {
                    ShowError("THERE IS AN ERROR");
                }

            }
            else
            {
                ShowError("OPERATION CANCELED");
            }
        }
    }
}
