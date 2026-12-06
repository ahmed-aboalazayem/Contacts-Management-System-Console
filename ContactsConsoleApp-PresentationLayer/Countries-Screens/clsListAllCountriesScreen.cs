using System;
using System.Data;
using ContactsBusinessLayer;

namespace Contacts_Project.Countries_Screens
{
    internal class clsListAllCountriesScreen : clsScreen
    {
        private static int _numOfTabs = 4;
        private static void _PrintCountriesListHeader()
        {
            Console.WriteLine($"{clsUtilities.Tabs(_numOfTabs)}-------------------------------------------");
            Console.Write($"{clsUtilities.Tabs(_numOfTabs)}| {"ID",-3} |");
            Console.Write($"{"Country Name",-15} |");
            Console.Write($"{"Code",-5} |");
            Console.WriteLine($"{"Phone Code",-10} |");
            Console.WriteLine($"{clsUtilities.Tabs(_numOfTabs)}-------------------------------------------");
        }
        private static void _PrintCountry(DataRow country)
        {
            Console.Write($"{clsUtilities.Tabs(_numOfTabs)}| {country["CountryID"],-3} |");
            Console.Write($"{clsUtilities.Truncate(country["CountryName"].ToString(), 15),-15} |");
            Console.Write($"{country["Code"],-5} |");
            Console.WriteLine($"{country["PhoneCode"],-10} |");
        }
        private static void _PrintCountriesList()
        {
            DataTable countries = Country.GetAllCountries();

            if (countries.Rows.Count > 0)
            {
                foreach (DataRow country in countries.Rows)
                    _PrintCountry(country);
            }
            else
                ShowError("THERE IS NO COUNTRIES");

            Console.WriteLine($"{clsUtilities.Tabs(_numOfTabs)}-------------------------------------------");
            Console.WriteLine($"{clsUtilities.Tabs(_numOfTabs + 1)}TOTAL COUNTRIES: ({countries.Rows.Count})");
        }

        public static void ShowListAllCountriesScreen()
        {
            DrawHeaderScreen("ALL COUNTRIES", ConsoleColor.Green, 4);

            _PrintCountriesListHeader();
            _PrintCountriesList();
        }
    }
}
