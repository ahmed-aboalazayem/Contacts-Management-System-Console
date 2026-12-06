using System;
using ContactsBusinessLayer;

namespace Contacts_Project.Countries_Screens
{
    internal class clsUpdateCountryScreen : clsScreen
    {
        private static string _ReadUserInput(string message, string oldValue)
        {
            Console.Write($" {message}: ");
            string userInput = Console.ReadLine();

            return string.IsNullOrWhiteSpace(userInput) ? oldValue : userInput;
        }
        private static void _ReadCountryData(Country country)
        {
            string newName = clsUtilities.NormalizeName(clsUtilities.ReadOrKeep("Country Name", country.CountryName));

            while (!newName.Equals(country.CountryName, StringComparison.OrdinalIgnoreCase)
                   && Country.IsCountryExist(newName))
            {
                ShowError($"THE COUNTRY '{newName}' ALREADY EXISTS");
                newName = clsUtilities.NormalizeName(clsUtilities.ReadOrKeep("Country Name", country.CountryName));
            }

            country.CountryName = newName;
            country.Code = clsUtilities.ReadOrKeep("Country Code", country.Code).ToUpper();
            country.PhoneCode = clsUtilities.ReadOrKeep("Phone Code ", country.PhoneCode);
        }

        private static int _ReadCountryID()
        {
            return clsUtilities.ReadInt(1, int.MaxValue, "Please Enter a Valid ID");
        }

        public static void ShowUpdateCountryScreen()
        {
            DrawHeaderScreen("UPDATE COUNTRY");

            Console.Write(" Enter Country ID: ");
            int countryId = _ReadCountryID();
            Country country = Country.GetCountryByID(countryId);

            if (country == null)
            {
                ShowError($"THERE IS NO COUNTRY WITH ID ({countryId})");
                return;
            }

            PrintCountryCard(country);
            Console.WriteLine(" -->(Press Enter to keep the current value)<--\n");

            _ReadCountryData(country);

            if (!clsUtilities.Confirm("Update This Country"))
            {
                ShowError("OPERATION CANCELED");
                return;
            }

            if (country.Save()) ShowSuccess("COUNTRY UPDATED SUCCESSFULLY");
            else ShowError("SOMETHING WENT WRONG");
        }
    }
}
