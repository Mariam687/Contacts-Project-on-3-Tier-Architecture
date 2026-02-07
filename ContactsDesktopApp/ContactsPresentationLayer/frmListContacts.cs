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
    public partial class frmListContacts : Form
    {
        public frmListContacts()
        {
            InitializeComponent();
        }

        private void _RefreshContactsList()
        {
            // Reuse static method
            dgvAllContacts.DataSource = clsContact.GetAllContacts();
        }

        private void frmListContacts_Load(object sender, EventArgs e)
        {
            _RefreshContactsList();
        }

        private void btnAddContact_Click(object sender, EventArgs e)
        {

            frmAddEditContact frm = new frmAddEditContact(-1);
            frm.ShowDialog();

            // Refresh the grid after closing this form
            _RefreshContactsList();

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
                int contactID = (int)dgvAllContacts.CurrentRow.Cells[0].Value;

                if (MessageBox.Show("Are you sure you want to delete contact [" + contactID + "]?",
                    "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    // Call the Business Layer Delete method
                    if (clsContact.Delete(contactID))
                    {
                        MessageBox.Show("Contact Deleted Successfully.");
                        _RefreshContactsList(); // Reload the grid data
                    }
                    else
                    {
                        MessageBox.Show("Contact was not deleted because it has linked data.");
                    }
                }
           
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int contactID = (int)dgvAllContacts.CurrentRow.Cells[0].Value;

            frmAddEditContact frm = new frmAddEditContact(contactID);
            frm.ShowDialog();

            // Refresh the grid after closing this form
            _RefreshContactsList();

        }
    }
}
