using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ContactsDataAccessLayer
{
    public static class ContactData
    {
        public static bool GetContactById(int id, ref string firstName, ref string lastName, ref string email, ref string phone, ref string address, ref int countryId, ref string countryName)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString);
            string query = @"SELECT * FROM Contacts 
                            INNER JOIN Countries
                            ON Contacts.CountryID = Countries.CountryID
                            WHERE ContactID = @ContactID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ContactID", id);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    firstName = (string)reader["FirstName"];
                    lastName = (string)reader["LastName"];
                    email = (string)reader["Email"];
                    phone = (string)reader["Phone"];
                    address = (string)reader["Address"];
                    countryId = (int)reader["CountryID"];
                    countryName = (string)reader["CountryName"];

                    isFound = true;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static int AddNewContact(string firstName, string lastName, string email, string phone, string address, int countryId)
        {
            SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString);
            string query = @"INSERT INTO Contacts (FirstName, LastName, Email, Phone, Address, CountryID)
                            VALUES
                            (@FirstName, @LastName, @Email, @Phone, @Address, @CountryID)
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FirstName", firstName);
            command.Parameters.AddWithValue("@LastName", lastName);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Phone", phone);
            command.Parameters.AddWithValue("@Address", address);
            command.Parameters.AddWithValue("@CountryID", countryId);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int contactId))
                    return contactId;
                else
                    return -1;
            }
            catch (Exception ex)
            {
                return -1;
            }
            finally
            {
                connection.Close();
            }
        }

        public static bool UpdateContact(int contactId, string firstName, string lastName, string email, string phone, string address, int countryId)
        {
            int rowAffected = 0;

            SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString);
            string query = @"UPDATE Contacts
                            SET 
                            FirstName = @FirstName,
                            LastName = @LastName,
                            Email = @Email,
                            Phone = @Phone,
                            Address = @Address,
                            CountryID = @CountryID
                            WHERE ContactID = @ContactID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ContactID", contactId);
            command.Parameters.AddWithValue("@FirstName", firstName);
            command.Parameters.AddWithValue("@LastName", lastName);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Phone", phone);
            command.Parameters.AddWithValue("@Address", address);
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
            finally
            {
                connection.Close();
            }

            return (rowAffected > 0);
        }

        public static bool DeleteContactByID(int contactId)
        {
            int rowAffected = 0;

            SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString);
            string query = @"DELETE FROM Contacts
                            WHERE ContactID = @ContactID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ContactID", contactId);

            try
            {
                connection.Open();

                rowAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                connection.Close();
            }

            return (rowAffected > 0);
        }

        public static DataTable GetAllContacts()
        {
            SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString);
            string query = @"SELECT 
                            	ContactID,
                            	FirstName,
                            	LastName,
                            	Email, 
                            	Phone,
                            	Address,
                            	CountryName
                            FROM Contacts
                            INNER JOIN Countries
                            ON Contacts.CountryID = Countries.CountryID;";
            SqlCommand command = new SqlCommand(query, connection);

            DataTable contacts = new DataTable();
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    contacts.Load(reader);

                reader.Close();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                connection.Close();
            }

            return contacts;
        }

        public static bool IsContactExist(int contactId)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ContactDataAccessSettings.ConnectionString);
            string query = @"SELECT Found = 1 
                             FROM Contacts
                             WHERE ContactID = @ContactID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ContactID", contactId);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                isFound = (result != null ? true : false);
            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }
    }
}