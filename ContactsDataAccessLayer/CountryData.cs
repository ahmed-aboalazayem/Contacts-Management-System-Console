using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsDataAccessLayer
{
    public class CountryData
    {
        public static bool GetCountryByID(int countryId, ref string countryName, ref string code, ref string phoneCode)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString))
            {

                string query = @"SELECT * FROM Countries
                                 WHERE CountryID = @CountryID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@CountryID", countryId);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                countryName = (string)reader["CountryName"];
                                code = Convert.ToString(reader["Code"]);
                                phoneCode = Convert.ToString(reader["PhoneCode"]);

                                isFound = true;
                            }
                            else
                            {
                                isFound = false;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        isFound = false;
                    }
                }
            }

            return isFound;
        }
        public static bool GetCountryByName(string countryName, ref int countryId, ref string code, ref string phoneCode)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString))
            {

                string query = @"SELECT * FROM Countries
                                 WHERE CountryName = @CountryName";
                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@CountryName", countryName);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                countryId = (int)reader["CountryID"];
                                code = Convert.ToString(reader["Code"]);
                                phoneCode = Convert.ToString(reader["PhoneCode"]);

                                isFound = true;
                            }
                            else
                            {
                                isFound = false;
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        isFound = false;
                    }
                }
            }

            return isFound;
        }
        public static bool IsCountryExistByID(int countryId)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString))
            {

                string query = @"SELECT Found = 1 
                                 FROM Countries
                                 WHERE CountryID = @CountryID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CountryID", countryId);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        isFound = (result != null);
                    }
                    catch (Exception ex)
                    {
                        isFound = false;
                    }
                }
            }

            return isFound;
        }
        public static bool IsCountryExistByName(string countryName)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString))
            {

                string query = @"SELECT 1 
                                 FROM Countries
                                 WHERE CountryName = @CountryName";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CountryName", countryName);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        isFound = (result != null);
                    }
                    catch (Exception ex)
                    {
                        isFound = false;
                    }
                }
            }

            return isFound;
        }


        public static DataTable GetAllCountries()
        {
            DataTable countries = new DataTable();

            using (SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Countries";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            countries.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }

            return countries;
        }
        public static int AddNewCountry(string countryName, string code, string phoneCode)
        {
            using (SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString))
            {

                string query = @"INSERT INTO Countries (CountryName, Code, PhoneCode)
                             VALUES (@CountryName, @Code, @PhoneCode)
                             SELECT SCOPE_IDENTITY();";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CountryName", countryName);
                    command.Parameters.AddWithValue("@Code", code);
                    command.Parameters.AddWithValue("@PhoneCode", phoneCode);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int newId))
                            return newId;
                        else
                            return -1;
                    }
                    catch (Exception ex)
                    {
                        return -1;
                    }
                }
            }
        }
        public static bool UpdateCountry(int countryId, string countryName, string code, string phoneCode)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString))
            {

                string query = @"UPDATE Countries
                             SET CountryName = @CountryName,
                                 Code = @Code,
                                 PhoneCode = @PhoneCode
                             WHERE CountryID = @CountryID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CountryID", countryId);
                    command.Parameters.AddWithValue("@CountryName", countryName);
                    command.Parameters.AddWithValue("@Code", code);
                    command.Parameters.AddWithValue("@PhoneCode", phoneCode);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                }
            }

            return (rowsAffected > 0);
        }
        public static bool DeleteCountry(int countryId)
        {
            int rowAffected = 0;

            using (SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString))
            {
                string query = @"DELETE FROM Countries
                                WHERE CountryID = @CountryID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CountryID", countryId);

                    try
                    {
                        connection.Open();
                        rowAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                }
            }

            return (rowAffected > 0);
        }
    }
}
