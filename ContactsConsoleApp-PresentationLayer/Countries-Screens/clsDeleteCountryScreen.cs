using System;
using ContactsBusinessLayer;

namespace Contacts_Project.Countries_Screens
{
    internal class clsDeleteCountryScreen : clsScreen
    {
        public static void ShowDeleteCountryScreen()
        {
            DrawHeaderScreen("DELETE COUNTRY");

            Console.Write(" Enter Country ID: ");
            int countryId = clsUtilities.ReadInt();
            Country country = Country.GetCountryByID(countryId);

            if (country == null)
            {
                ShowError($"THERE IS NO COUNTRY WITH ID ({countryId})");
                return;
            }

            PrintCountryCard(country);

            if (clsUtilities.Confirm("Delete This Country"))
            {
                if (Country.DeleteCountry(countryId))
                {
                    ShowSuccess("COUNTRY DELETED SUCCESSFULLY");
                }
                else
                {
                    ShowError("THERE IS AN ERROR");
                }
            }
            else
                ShowError("OPERATION CANCELED");
        }
    }
}
