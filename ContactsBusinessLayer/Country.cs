using ContactsDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ContactsBusinessLayer
{
    public class Country
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }
        public string Code { get; set; }
        public string PhoneCode { get; set; }
        enMood _mood;

        enum enMood { AddNewCountry, UpdateCountry}


        public Country()
        {
            CountryID = -1;
            CountryName = "";
            Code = "";
            PhoneCode = "";

            _mood = enMood.AddNewCountry;
        }
        private Country(int countryId, string countryName, string code, string phoneCode)
        {
            CountryID = countryId;
            CountryName = countryName;
            Code = code;
            PhoneCode = phoneCode;

            _mood = enMood.UpdateCountry;
        }

        public static Country GetCountryByID(int countryId)
        {
            string countryName = "", code = "", phoneCode = "";

            if(CountryData.GetCountryByID(countryId, ref countryName, ref code, ref phoneCode))
            {
                return new Country(countryId, countryName, code, phoneCode);
            }
            
            return null;
        }
        public static Country GetCountryByName(string countryName)
        {
            int countryId = -1;
            string code = "";
            string phoneCode = "";

            if(CountryData.GetCountryByName(countryName, ref countryId, ref code, ref phoneCode))
            {
                return new Country(countryId, countryName, code, phoneCode);
            }
            
            return null;
        }
        public static bool IsCountryExist(int countryId)
        {
            return CountryData.IsCountryExistByID(countryId);
        }
        public static bool IsCountryExist(string countryName)
        {
            return CountryData.IsCountryExistByName(countryName);
        }

        public static DataTable GetAllCountries()
        {
            return CountryData.GetAllCountries();
        }
        private bool _AddNewCountry()
        {
            int countryId = CountryData.AddNewCountry(CountryName, Code, PhoneCode);
            return (countryId != -1);
        }
        private bool _UpdateCountry()
        {
            return CountryData.UpdateCountry(CountryID, CountryName, Code, PhoneCode);
        }
        public static bool DeleteCountry(int countryId)
        {
            return CountryData.DeleteCountry(countryId);
        }

        public bool Save()
        {
            switch(_mood)
            {
                case enMood.AddNewCountry:
                    if(_AddNewCountry())
                    {
                        _mood = enMood.UpdateCountry;
                        return true;
                    }
                    break;
                case enMood.UpdateCountry:
                    return _UpdateCountry();
            }
            return false;
        }

        public override string ToString()
        {
            return $"Country ID  : {this.CountryID}\nCountry Name: {this.CountryName}\nCountry Code: {this.Code}\nPhone Code  : {this.PhoneCode}";
        }
    }
}
