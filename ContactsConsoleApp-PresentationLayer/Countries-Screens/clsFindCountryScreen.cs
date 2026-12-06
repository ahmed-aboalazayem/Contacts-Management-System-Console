using System;
using ContactsBusinessLayer;

namespace Contacts_Project.Countries_Screens
{
    internal class clsFindCountryScreen: clsScreen
    {
        public static void ShowFindCountryByIDScreen()
        {
            DrawHeaderScreen("FIND COUNTRY BY ID");

            Console.Write(" Enter Country ID: ");
            int countryId = clsUtilities.ReadInt();
            Country country = Country.GetCountryByID(countryId);
            
            if (country == null)
            {
                ShowError($"THERE IS NO COUNTRY WITH ID [{countryId}]");
                return;
            }

            PrintCountryCard(country);
        }

        public static void ShowFindCountryByNameScreen()
        {
            DrawHeaderScreen("FIND COUNTRY BY NAME");


            Console.Write(" Enter Country Name: ");
            string countryName = Console.ReadLine();
            Country country = Country.GetCountryByName(countryName);

            if (country == null)
            {
                ShowError($"THERE IS NO COUNTRY WITH NAME '{clsUtilities.NormalizeName(countryName)}'");
                return;
            }

            PrintCountryCard(country);
        }
    }
}
