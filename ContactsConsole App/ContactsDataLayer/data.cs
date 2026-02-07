using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Collections;
using System.Runtime.Remoting.Messaging;

namespace DataLayer
{
    public static class clsContactDataAccess
    {


        public static bool GetContactInfoByID(int ID, ref string FirstName, ref string LastName,
        ref string Email, ref string Phone, ref string Address,
        ref DateTime DateOfBirth, ref int CountryID, ref string ImagePath)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {



                string query = "SELECT * FROM Contacts WHERE ContactID = @ContactID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@ContactID", ID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {


                            if (reader.Read())
                            {
                                // The record was found
                                isFound = true;

                                FirstName = (string)reader["FirstName"];
                                LastName = (string)reader["LastName"];
                                Email = (string)reader["Email"];
                                Phone = (string)reader["Phone"];
                                Address = (string)reader["Address"];
                                DateOfBirth = (DateTime)reader["DateOfBirth"];
                                CountryID = (int)reader["CountryID"];

                                if (reader["ImagePath"] != DBNull.Value)
                                    ImagePath = (string)reader["ImagePath"];
                                else
                                    ImagePath = "";



                            }
                            else
                            {
                                // The record was not found
                                isFound = false;
                            }

                        }
                    }
                    catch
                    {
                        // Log error here if needed
                        isFound = false;
                    }


                    return isFound;

                }


            }



        }



        public static int AddNewContact(string FirstName, string LastName,
      string Email, string Phone, string Address,
      DateTime DateOfBirth, int CountryID, string ImagePath)
        {
            int ContactID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                
                string Query = "INSERT INTO Contacts (FirstName, LastName, Email, Phone, Address, DateOfBirth, CountryID, ImagePath) " +
                               "VALUES (@FirstName, @LastName, @Email, @Phone, @Address, @DateOfBirth, @CountryID, @ImagePath); " +
                               "SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(Query, connection))
                {
                    command.Parameters.AddWithValue("@FirstName", FirstName);
                    command.Parameters.AddWithValue("@LastName", LastName);
                    command.Parameters.AddWithValue("@Email", Email);
                    command.Parameters.AddWithValue("@Phone", Phone );
                    command.Parameters.AddWithValue("@Address", Address);
                    command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                    command.Parameters.AddWithValue("@CountryID", CountryID);

                    // Using IsNullOrWhiteSpace handles "" (Enter key) AND null safely
                    if (string.IsNullOrWhiteSpace(ImagePath))
                        command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@ImagePath", ImagePath);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            // Convert.ToInt32 is safer for the decimal returned by SCOPE_IDENTITY
                            ContactID = Convert.ToInt32(result);
                        }
                    }
                    catch (Exception ex)
                    {
                        // This will print the EXACT reason to the console
                        Console.WriteLine("--- DATABASE ERROR ---");
                        Console.WriteLine(ex.Message);
                        Console.WriteLine("-----------------------");
                        ContactID = -1;
                    }
                }
            }
            return ContactID;
        }


        public static bool UpdateContact(int ID,string FirstName, string LastName,
    string Email, string Phone, string Address,
    DateTime DateOfBirth, int CountryID, string ImagePath)
        {
          
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {

                string Query = @"Update  Contacts   
                            set FirstName = @FirstName,  
                                LastName = @LastName,  
                                Email = @Email,  
                                Phone = @Phone,  
                                Address = @Address,  
                                DateOfBirth = @DateOfBirth, 
                                CountryID = @CountryID, 
                                ImagePath =@ImagePath 
                                where ContactID = @ContactID"; ;

                using (SqlCommand command = new SqlCommand(Query, connection))
                {
                    command.Parameters.AddWithValue("@ContactID", ID);
                    command.Parameters.AddWithValue("@FirstName", FirstName);
                    command.Parameters.AddWithValue("@LastName", LastName);
                    command.Parameters.AddWithValue("@Email", Email);
                    command.Parameters.AddWithValue("@Phone", Phone);
                    command.Parameters.AddWithValue("@Address", Address);
                    command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                    command.Parameters.AddWithValue("@CountryID", CountryID);

                    if (ImagePath != "")
                        command.Parameters.AddWithValue("@ImagePath", ImagePath);
                    else
                        command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        // In a real app, log the error: Console.WriteLine(ex.Message);
                        return false;
                    }
                }
            }

          
        }


        public static bool DeleteContact(int ContactID)
        {

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {

                string query = @"Delete Contacts  
                                where ContactID = @ContactID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@ContactID", ContactID);

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        return (rowsAffected > 0);
                        
                    }
                    catch
                    {
                        return false;
                    }
                }

            }



        }

        public static DataTable GetAllContacts()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Contacts";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();

                        
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // In debugging, you might want to see the error:
                        // Console.WriteLine("Error: " + ex.Message);
                    }
                } // Command is disposed here
            } // Connection is closed here

            return dt;
        }

        public static bool isContactExist(int ContactID)
        {

            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {

                string query = @"select Found=1 from Contacts  
                                where ContactID = @ContactID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@ContactID", ContactID);

                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        isFound = reader.HasRows;
                        reader.Close();
                    }
                    catch
                    {
                        isFound = false;
                    }

                    return isFound;


                }

            }

        }
    }



    public static class clsCountryDataAccess
    {


        public static bool GetCountrytInfoByID(int ID, ref string Name,ref string Code, ref string PhoneCode)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {



                string query = "SELECT * FROM Countries WHERE CountryID = @CountryID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@CountryID", ID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {


                            if (reader.Read())
                            {
                                isFound = true;
                                Name = (string)reader["CountryName"];

                                // Check for DBNull before casting
                                Code = (reader["Code"] == DBNull.Value) ? null : (string)reader["Code"];
                                PhoneCode = (reader["PhoneCode"] == DBNull.Value) ? null : (string)reader["PhoneCode"];
                            }
                            else
                            {
                                // The record was not found
                                isFound = false;
                            }

                        }
                    }
                    catch
                    {
                        // Log error here if needed
                        isFound = false;
                    }


                    return isFound;

                }


            }



        }

        public static bool GetCountrytInfoByName(string Name,ref int ID, ref string Code, ref string PhoneCode)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {



                string query = "SELECT * FROM Countries WHERE CountryName = @CountryName";

                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@CountryName", Name);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {


                            if (reader.Read())
                            {
                                isFound = true;
                                Name = (string)reader["CountryName"];

                                // Check for DBNull before casting
                                Code = (reader["Code"] == DBNull.Value) ? null : (string)reader["Code"];
                                PhoneCode = (reader["PhoneCode"] == DBNull.Value) ? null : (string)reader["PhoneCode"];
                            }
                            else
                            {
                                // The record was not found
                                isFound = false;
                            }

                        }
                    }
                    catch
                    {
                        // Log error here if needed
                        isFound = false;
                    }


                    return isFound;

                }


            }



        }



        public static int AddNewCountry(string CountryName,string Code, string PhoneCode)
        {
            int CountryID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {

                string Query = "INSERT INTO Countries (CountryName,Code,PhoneCode) " +
                               "VALUES (@CountryName,@Code,@PhoneCode); " +
                               "SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(Query, connection))
                {
                    command.Parameters.AddWithValue("@CountryName", CountryName);
                    command.Parameters.AddWithValue("@Code", (object)Code ?? DBNull.Value);
                    command.Parameters.AddWithValue("@PhoneCode", (object)PhoneCode ?? DBNull.Value);




                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            // Convert.ToInt32 is safer for the decimal returned by SCOPE_IDENTITY
                            CountryID = Convert.ToInt32(result);
                        }
                    }
                    catch (Exception ex)
                    {
                        // This will print the EXACT reason to the console
                        Console.WriteLine("--- DATABASE ERROR ---");
                        Console.WriteLine(ex.Message);
                        Console.WriteLine("-----------------------");
                      
                    }
                }
            }
            return CountryID;
        }


        public static bool UpdateCountry(int ID, string CountryName, string Code, string PhoneCode)
        {

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {

                string Query = @"UPDATE Countries  
                 SET CountryName = @CountryName,Code=@Code,PhoneCode=@PhoneCode
                 WHERE CountryID = @CountryID";

                using (SqlCommand command = new SqlCommand(Query, connection))
                {
                    command.Parameters.AddWithValue("@CountryID", ID);
                    command.Parameters.AddWithValue("@CountryName", CountryName);
                    command.Parameters.AddWithValue("@Code", (object)Code ?? DBNull.Value);
                    command.Parameters.AddWithValue("@PhoneCode", (object)PhoneCode ?? DBNull.Value);



                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        // This will print the EXACT reason to the console
                        Console.WriteLine("--- DATABASE ERROR ---");
                        Console.WriteLine(ex.Message);
                        Console.WriteLine("-----------------------");
                        return false;
                    }
                }
            }


        }

        public static bool DeleteCountry(int CountryID) //this country shouldn't be used by any contact or the operation will fail
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                // Added 'FROM' keyword
                string query = @"DELETE FROM Countries 
                         WHERE CountryID = @CountryID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CountryID", CountryID);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                       Console.WriteLine(ex.Message);
                    }
                }
            }

            return (rowsAffected > 0);
        }

        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Countries";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();


                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // In debugging, you might want to see the error:
                        // Console.WriteLine("Error: " + ex.Message);
                    }
                } // Command is disposed here
            } // Connection is closed here

            return dt;
        }

        public static bool isCountryExist(int CountryID)
        {

            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {

                string query = @"select Found=1 from Countries  
                                where CountryID = @CountryID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@CountryID", CountryID);

                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        isFound = reader.HasRows;
                        reader.Close();
                    }
                    catch
                    {
                        isFound = false;
                    }

                    return isFound;


                }

            }

        }
    }

}




