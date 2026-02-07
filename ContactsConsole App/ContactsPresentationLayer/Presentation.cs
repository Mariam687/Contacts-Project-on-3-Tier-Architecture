using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLayer;
using System.Data;



namespace ContactsConsoleApp
{
    internal class Presentation
    { 
        static clsContact testFindContact(int ID)
        {
            clsContact Contact1 = clsContact.Find(ID);

            if (Contact1 != null)
            {
                Console.WriteLine(Contact1.FirstName + " " + Contact1.LastName);
                Console.WriteLine(Contact1.Email);
                Console.WriteLine(Contact1.Phone);
                Console.WriteLine(Contact1.Address);
                Console.WriteLine(Contact1.DateOfBirth);
                Console.WriteLine(Contact1.CountryID);
                Console.WriteLine(Contact1.ImagePath);

               
            }
            else
            {
                Console.WriteLine("Contact [" + ID + "] Not found!");
            }


            return Contact1;

        }
        static void testAddContact()
        {
           
            clsContact Contact1 = new clsContact();

            // Collect Data from the User
            Console.Write("Enter First Name: ");
            Contact1.FirstName = Console.ReadLine();

            Console.Write("Enter Last Name: ");
            Contact1.LastName = Console.ReadLine();

            Console.Write("Enter Email: ");
            Contact1.Email = Console.ReadLine();

            Console.Write("Enter Phone: ");
            Contact1.Phone = Console.ReadLine();

            Console.Write("Enter Address: ");
            Contact1.Address = Console.ReadLine();

            Console.Write("Enter Date of Birth (yyyy-mm-dd): ");
            // Parsing the date safely
            DateTime dob;
            if (DateTime.TryParse(Console.ReadLine(), out dob))
            {
                Contact1.DateOfBirth = dob;
            }
            else
            {
                Contact1.DateOfBirth = DateTime.Now; // Default value if parsing fails
            }

            Console.Write("Enter Country ID: ");
            Contact1.CountryID = int.Parse(Console.ReadLine());

            Console.Write("Enter Image Path: ");
            Contact1.ImagePath = Console.ReadLine();

          
            if (Contact1.Save()) 
            {
                Console.WriteLine("Added Successfully! New ID is: " + Contact1.ID);
            }
            else
            {
                Console.WriteLine("Failed to Add New Contact.");
            }

        }
        static void testUpdateContact()
        {

          

            Console.Write("Enter Contact ID: ");

            int ID = int.Parse(Console.ReadLine());

            clsContact Contact1 = testFindContact(ID);

            if (Contact1!= null)
            {

             
                Console.Write("Enter First Name: ");
                Contact1.FirstName = Console.ReadLine();


                Console.Write("Enter Last Name: ");
                Contact1.LastName = Console.ReadLine();

                Console.Write("Enter Email: ");
                Contact1.Email = Console.ReadLine();

                Console.Write("Enter Phone: ");
                Contact1.Phone = Console.ReadLine();

                Console.Write("Enter Address: ");
                Contact1.Address = Console.ReadLine();

                Console.Write("Enter Date of Birth (yyyy-mm-dd): ");
                // Parsing the date safely
                DateTime dob;
                if (DateTime.TryParse(Console.ReadLine(), out dob))
                {
                    Contact1.DateOfBirth = dob;
                }


                Console.Write("Enter Country ID: ");
                Contact1.CountryID = int.Parse(Console.ReadLine());

                Console.Write("Enter Image Path: ");
                Contact1.ImagePath = Console.ReadLine();


                if (Contact1.Save())
                {
                    Console.WriteLine("Contact ID " + Contact1.ID + " is Updated Successfully!");
                }
                else
                {
                    Console.WriteLine("Failed to Update Contact.");
                }




            }


            

        }
        static void testDeleteContact()
        {

            Console.Write("Enter Contact ID: ");

            int ID = int.Parse(Console.ReadLine());

          

            if (clsContact.isContactExist(ID))
                if(clsContact.Delete(ID))
                    Console.WriteLine("Deleted Successfully!");
                else
                    Console.WriteLine("Operation Failed!");
            else
                Console.WriteLine("Contact not exists");


        }
        static void testListContacts()
        {

            DataTable dataTable = clsContact.GetAllContacts();
            Console.WriteLine("Contacts Data:");

            foreach(DataRow row in dataTable.Rows)
            {
                Console.WriteLine($"{row["ContactID"]}:  {row["FirstName"]} {row["LastName"]}");
            }


        }
        static bool testIsContactExist(int ID)
        {
            return clsContact.isContactExist(ID);

        }


        static clsCountry testFindCountry(int ID)
        {
            clsCountry Country1 = clsCountry.Find(ID);

            if (Country1 != null)
            {
                Console.WriteLine(Country1.Name);
              

            }
            else
            {
                Console.WriteLine("Country [" + ID + "] Not found!");
            }


            return Country1;

        }
        static void testAddCountry()
        {

            clsCountry Country1 = new clsCountry();

            // Collect Data from the User
            Console.Write("Enter Country Name: ");
            Country1.Name = Console.ReadLine();

            Console.Write("Enter Country Code: ");
            string codeInput = Console.ReadLine();
            // If input is empty or whitespace, set it to null
            Country1.Code = string.IsNullOrWhiteSpace(codeInput) ? null : codeInput;

            Console.Write("Enter Country Phone: ");
            string phoneInput = Console.ReadLine();
            Country1.PhoneCode = string.IsNullOrWhiteSpace(phoneInput) ? null : phoneInput;


            if (Country1.Save())
            {
                Console.WriteLine("Added Successfully! New ID is: " + Country1.ID);
            }
            else
            {
                Console.WriteLine("Failed to Add New Country.");
            }

        }
        static void testUpdateCountry()
        {

            Console.Write("Enter Country ID: ");

            int ID = int.Parse(Console.ReadLine());

            clsCountry Country1 = testFindCountry(ID);

            if (Country1 != null)
            {


                Console.Write("Enter Country Name: ");
                Country1.Name = Console.ReadLine();

                Console.Write("Enter Country Code: ");
                string codeInput = Console.ReadLine();
                // If input is empty or whitespace, set it to null
                Country1.Code = string.IsNullOrWhiteSpace(codeInput) ? null : codeInput;

                Console.Write("Enter Country Phone: ");
                string phoneInput = Console.ReadLine();
                Country1.PhoneCode = string.IsNullOrWhiteSpace(phoneInput) ? null : phoneInput;




                if (Country1.Save())
                {
                    Console.WriteLine("Country ID " + Country1.ID + " is Updated Successfully!");
                }
                else
                {
                    Console.WriteLine("Failed to Update Country.");
                }




            }




        }
        static void testDeleteCountry()
        {

            Console.Write("Enter Country ID: ");

            int ID = int.Parse(Console.ReadLine());


            if (clsCountry.isCountryExist(ID))
            
                if (clsCountry.Delete(ID)) 
                        Console.WriteLine("Deleted Successfully!");
                    else
                        Console.WriteLine("Operation Failed");
                
                
            else
                Console.WriteLine("Country not exists");



        }
        static void testListCountries()
        {
            DataTable dataTable = clsCountry.GetAllCountries();
            Console.WriteLine("Countries Data:");

            foreach (DataRow row in dataTable.Rows)
            {
                // Use the ternary operator to check for DBNull.Value
                string code = (row["Code"] == DBNull.Value) ? "N/A" : row["Code"].ToString();
                string phoneCode = (row["PhoneCode"] == DBNull.Value) ? "N/A" : row["PhoneCode"].ToString();

                Console.WriteLine($"ID: {row["CountryID"],-5} Name: {row["CountryName"],-15} Code: {code,-8} PhoneCode: {phoneCode}");
            }
        }
        static bool testIsCountryExist(int ID)
        {
            return clsCountry.isCountryExist(ID);

        }

        static void Main(string[] args)
        {

            //testFindContact(1);
            //testAddContact();
            //testUpdateContact();
            //testDeleteContact();
            //testListContacts();
            //testIsContactExist(6);

            //testFindCountry(111);
            //testAddCountry();
            //testUpdateCountry();
            //testDeleteCountry();
            //testListCountries();
            //testIsCountryExist(23)
           

            Console.ReadKey();

        }
    }
}
