using PointOfSale.DataContext;
using PointOfSale.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PointOfSale
{
    public partial class CustomerDialog : MetroFramework.Forms.MetroForm
    {
        public KeyValuePair<int, string> keyValueCustomer { get; set; }
        public CustomerDialog()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            txtCustomerName.Focus();
            base.OnShown(e);
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtCustomerName.Text))
                {
                    MessageBox.Show("Please Etner Customer Name");
                    txtCustomerName.Focus();
                    return;
                }

                else
                {
                    using (Context context = new Context())
                    {
                        Customer c = new Customer();
                        c.Address = txtCustomerAddress.Text;
                        c.CreditLimit = Convert.ToDecimal(txtCreditLimit.Text);
                        c.CustomerName = txtCustomerName.Text;
                        c.Mobile = txtMobile.Text;
                        //c.Phone = txtPhone.Text;
                        context.Customers.Add(c);
                        context.SaveChanges();
                        keyValueCustomer = new KeyValuePair<int, string>(c.ID, c.CustomerName);
                        MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
            Close();
        }

        private void txtMandatory_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty((sender as MetroFramework.Controls.MetroTextBox).Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }
        }
        private void txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
            }
        }
    }
}
