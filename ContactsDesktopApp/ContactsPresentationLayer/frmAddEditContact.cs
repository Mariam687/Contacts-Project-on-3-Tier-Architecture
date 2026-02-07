using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContactsDesktopApp
{
    public partial class frmAddEditContact : Form
    {

        private enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int _ContactID;
        private clsContact _Contact;

        public frmAddEditContact(int ContactID)
        {
            InitializeComponent();

            _ContactID = ContactID;

            if (_ContactID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;

        }

        private void _LoadData()
        {
            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Contact";
                _Contact = new clsContact(); // This creates the object so it's not null
                return;
            }

            _Contact = clsContact.Find(_ContactID);

            if (_Contact == null)
            {
                MessageBox.Show("This form will be closed because No Contact with ID = " + _ContactID);
                this.Close();
                return;
            }

            lblTitle.Text = "Edit Contact";
            lblContactIDValue.Text = _Contact.ID.ToString();
            txtFirstName.Text = _Contact.FirstName;
            txtLastName.Text = _Contact.LastName;
            txtEmail.Text = _Contact.Email;
            txtPhone.Text = _Contact.Phone;
            txtAddress.Text = _Contact.Address;
            dtpDateOfBirth.Value = _Contact.DateOfBirth;

            // Select the correct country in ComboBox
            cbCountries.SelectedIndex = cbCountries.FindString(clsCountry.Find(_Contact.CountryID).Name);

            if (_Contact.ImagePath != "")
            {
                pbContactImage.Load(_Contact.ImagePath);
            }
        }

        private void _FillCountriesInComboBox()
        {
            DataTable dtCountries = clsCountry.GetAllCountries();

            cbCountries.DataSource = dtCountries;
            cbCountries.DisplayMember = "CountryName"; // What the user sees
            cbCountries.ValueMember = "CountryID";     // The hidden ID we need
        }
        private void frmAddEditContact_Load(object sender, EventArgs e)
        {
            _FillCountriesInComboBox();
            _LoadData();
        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
          
                // 1. Setup the browser to only show images
                openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                openFileDialog1.FilterIndex = 1;
                openFileDialog1.RestoreDirectory = true;

                // 2. Open the file browser
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // 3. Get the path of the selected file
                    string selectedFilePath = openFileDialog1.FileName;

                    // 4. Load it into the PictureBox to show the user
                    pbContactImage.Load(selectedFilePath);

                    llRemoveImage.Visible = true;
                }
            }

        private void btnSave_Click(object sender, EventArgs e)
        {
          
            _Contact.FirstName = txtFirstName.Text.Trim();
            _Contact.LastName = txtLastName.Text.Trim();
            _Contact.Email = txtEmail.Text.Trim();
            _Contact.Phone = txtPhone.Text.Trim();
            _Contact.Address = txtAddress.Text.Trim();
            _Contact.DateOfBirth = dtpDateOfBirth.Value;
            _Contact.CountryID = (int)cbCountries.SelectedValue;




            if (pbContactImage.ImageLocation != null)
            {
                string sourceFile = pbContactImage.ImageLocation;
                string destinationFolder = @"D:\Hadhoud Path\Contacts Project on 3 Tier Architecture\ContactsImages\";

                // Ensure the directory exists
                if (!System.IO.Directory.Exists(destinationFolder))
                {
                    System.IO.Directory.CreateDirectory(destinationFolder);
                }

                // Generate a unique name
                string extension = System.IO.Path.GetExtension(sourceFile);
                string newFileName = Guid.NewGuid().ToString() + extension;
                string destinationPath = System.IO.Path.Combine(destinationFolder, newFileName);

                try
                {
                    System.IO.File.Copy(sourceFile, destinationPath, true);
                    _Contact.ImagePath = destinationPath; // Save the NEW path to the DB
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving image: " + ex.Message);
                }
            }
            else
            {            
                _Contact.ImagePath = "";
            }


            if (_Contact.Save())
            {

                MessageBox.Show("Data Saved Successfully.");              
                _Mode = enMode.Update;             
                lblTitle.Text = "Edit Contact";
                lblContactIDValue.Text = _Contact.ID.ToString();

                // if we click Save again, it will trigger an UPDATE in the DB, not an INSERT
            }
            else
            {
                MessageBox.Show("Error: Data was not saved.");
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbContactImage.ImageLocation = null;
            pbContactImage.Image = null;         
            _Contact.ImagePath = "";         
            llRemoveImage.Visible = false;
        }
        }

    }

