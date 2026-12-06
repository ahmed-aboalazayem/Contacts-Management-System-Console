using ContactsBusinessLayer;
using System;
using System.Data;

namespace Contacts_Project
{
    internal class clsScreen
    {
        protected static void DrawHeaderScreen(string title, ConsoleColor color = ConsoleColor.White, int NumTabs = 1, string subTitle = "")
        {
            Console.Clear();

            Console.WriteLine(clsUtilities.Tabs(NumTabs) + "\u001b[31m================" + "\u001b[32m=================" + "\u001b[34m=================\u001b[0m");
            Console.ForegroundColor = color;
            Console.WriteLine($"{clsUtilities.Tabs(NumTabs)}\t\t{title}");
            if (subTitle != "")
                Console.WriteLine($"{clsUtilities.Tabs(NumTabs)}\t\t{subTitle}");
            Console.ResetColor(); 
            Console.WriteLine(clsUtilities.Tabs(NumTabs) + "\u001b[31m================" + "\u001b[32m=================" + "\u001b[34m=================\u001b[0m\n");
        }
        

        protected static void PrintCountryCard(Country country)
        {
            Console.WriteLine("\n -------------------------------------------");
            Console.WriteLine($"\tCountry ID  : {country.CountryID}");
            Console.WriteLine($"\tCountry Name: {clsUtilities.NormalizeName(country.CountryName)}");
            Console.WriteLine($"\tCountry Code: {country.Code}");
            Console.WriteLine($"\tPhone Code  : {country.PhoneCode}");
            Console.WriteLine(" -------------------------------------------");
        }
        protected static void PrintCountry(DataRow country)
        {
            Console.WriteLine($"{country["CountryID"]:00}  - {country["CountryName"]}");
        }
        protected static void PrintCountriesList()
        {
            DataTable countries = Country.GetAllCountries();

            foreach (DataRow country in countries.Rows)
            {
                PrintCountry(country);
            }
        }

        protected static void PrintContactCard(Contact contact, bool isNewContact = false)
        {
            Console.WriteLine("\n----------------------------------------------");

            Console.ForegroundColor = ConsoleColor.Green;
            if(!isNewContact)
                Console.WriteLine($" Contact ID: {contact.ContactID}");
            Console.WriteLine($" First Name: {contact.FirstName}");
            Console.WriteLine($" Last Name : {contact.LastName}");
            Console.WriteLine($" Email     : {contact.Email}");
            Console.WriteLine($" Phone     : {contact.Phone}");
            Console.WriteLine($" Address   : {contact.Address}");
            Console.WriteLine($" Country ID: {contact.CountryID}");
            if (!isNewContact)
                Console.WriteLine($" Country   : {contact.CountryName}");
            Console.ResetColor();

            Console.WriteLine("----------------------------------------------");
        }
        public static void ShowAvailableCountries()
        {
            Console.WriteLine("\n------------------------------");
            Console.WriteLine("     Available Countries");
            Console.WriteLine("------------------------------");

            PrintCountriesList();
            Console.WriteLine("------------------------------");
        }

        private static void _Show(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine($"\n {message}!!\n");
            Console.ResetColor();
        }
        protected static void ShowSuccess(string message) => _Show(string.Concat("[+] ", message), ConsoleColor.Green);
        protected static void ShowError(string message) => _Show(string.Concat("[!] ", message), ConsoleColor.Red);
    }
}
