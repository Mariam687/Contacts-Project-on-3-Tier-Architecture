using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using DataLayer;
using System.Data;

namespace BusinessLayer
{
    public class clsContact
    {

        public enum enMode
        {
            AddNew, Update
        }

        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int CountryID { get; set; }
        public string ImagePath { get; set; }

        public enMode Mode { get; set; }


    public clsContact()
            {
                this.ID = -1;
                this.FirstName = "";
                this.LastName = "";
                this.Email = "";
                this.Phone = "";
                this.Address = "";
                this.DateOfBirth = DateTime.Now;
                this.CountryID = -1;
                this.ImagePath = "";

                Mode = enMode.AddNew;

            }

        //parameterized constructor
        private clsContact(int ID, string FirstName, string LastName,
            string Email, string Phone, string Address,
            DateTime DateOfBirth, int CountryID, string ImagePath)
        {
            this.ID = ID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Email = Email;
            this.Phone = Phone;
            this.Address = Address;
            this.DateOfBirth = DateOfBirth;
            this.CountryID = CountryID;
            this.ImagePath = ImagePath;

            Mode = enMode.Update;
        }


        public static clsContact Find(int ID)
        {

            string FirstName = "", LastName = "", Email = "", Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int CountryID = -1;

            if (clsContactDataAccess.GetContactInfoByID(ID, ref FirstName, ref LastName,
                    ref Email, ref Phone, ref Address, ref DateOfBirth, ref CountryID, ref ImagePath))
            {
                return new clsContact(ID, FirstName, LastName,
                    Email, Phone, Address, DateOfBirth, CountryID, ImagePath);
            }
            else
            {
                return null;
            }
        }

        public bool Save()
        {


            switch (Mode)
            {

                case enMode.AddNew:
                    if (_AddNewContact())
                    {
                        Mode = enMode.Update;
                        return true;

                    }
                    else
                        return false;

                default:

                    return _UpdateContact();
                      

            }



        }


        private bool _AddNewContact()
        {

            this.ID = clsContactDataAccess.AddNewContact(this.FirstName, this.LastName, this.Email, this.Phone, this.Address, this.DateOfBirth, this.CountryID, this.ImagePath);

            // If ID is not -1, it means the insertion succeeded
            return (this.ID != -1);

        }


        private bool _UpdateContact()
        {

            return clsContactDataAccess.UpdateContact(this.ID,this.FirstName, this.LastName, this.Email, this.Phone, this.Address, this.DateOfBirth, this.CountryID, this.ImagePath);

        }

        public static bool Delete(int ContactID)
        {
            return clsContactDataAccess.DeleteContact(ContactID);
        }


        public static DataTable GetAllContacts()
        {
            return clsContactDataAccess.GetAllContacts();
        }


        public static bool isContactExist(int ContactID)
        {

            return clsContactDataAccess.isContactExist(ContactID);

        }



    }

    public class clsCountry
    {

        public enum enMode
        {
            AddNew, Update
        }

        public int ID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string PhoneCode { get; set; }
        public enMode Mode { get; set; }


        public clsCountry()
        {
            this.ID = -1;
            this.Name = "";
            this.Code = null;
            this.PhoneCode = null;

            Mode = enMode.AddNew;

        }

        //parameterized constructor
        private clsCountry(int ID, string Name,string Code,string PhoneCode)
        {
            this.ID = ID;
            this.Name = Name;
            this.Code = Code;
            this.PhoneCode=PhoneCode;
            this.Mode = enMode.Update;
        }


        public static clsCountry Find(int ID)
        {

            string Name = "", Code="", PhoneCode="";
       

            if (clsCountryDataAccess.GetCountrytInfoByID(ID, ref Name, ref Code, ref PhoneCode))
            {
                return new clsCountry(ID, Name,Code,PhoneCode);
            }
            else
            {
                return null;
            }
        }

        public static clsCountry Find(string CountryName)
        {

            int ID=-1;
            string Name = "", Code = "", PhoneCode = "";

            if (clsCountryDataAccess.GetCountrytInfoByName(CountryName, ref ID,ref Code, ref PhoneCode))
            {
                return new clsCountry(ID, Name, Code, PhoneCode);
            }
            else
            {
                return null;
            }

        }

        public bool Save()
        {


            switch (Mode)
            {

                case enMode.AddNew:
                    if (_AddNewCountry())
                    {
                        Mode = enMode.Update;
                        return true;

                    }
                    else
                        return false;

                default:

                    return _UpdateCountry();


            }



        }


        private bool _AddNewCountry()
        {

            this.ID = clsCountryDataAccess.AddNewCountry(this.Name,this.Code,this.PhoneCode);

            // If ID is not -1, it means the insertion succeeded
            return (this.ID != -1);

        }


        private bool _UpdateCountry()
        {

            return clsCountryDataAccess.UpdateCountry(this.ID, this.Name, this.Code, this.PhoneCode);

        }

        public static bool Delete(int CountryID)
        {
            return clsCountryDataAccess.DeleteCountry(CountryID);
        }


        public static DataTable GetAllCountries()
        {
            return clsCountryDataAccess.GetAllCountries();
        }


        public static bool isCountryExist(int CountryID)
        {

            return clsCountryDataAccess.isCountryExist(CountryID);

        }


    
}


}
