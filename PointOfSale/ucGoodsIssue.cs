using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PointOfSale.DataContext;
using PointOfSale.Models;
using System.IO;
using System.Data.Entity;

namespace PointOfSale
{
    public partial class ucGoodsIssue : MetroFramework.Controls.MetroUserControl
    {
        public ucGoodsIssue()
        {
            InitializeComponent();
            //Connect();
        }

        int SN = 0;

        private void txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty((sender as MetroFramework.Controls.MetroTextBox).Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }
        }
        private void ucGoodsIssue_Load(object sender, EventArgs e)
        {
           // List<string>  str= new List<string>{ "pawan", "krish", "pradeep" ,"krishna"};

            LoadVendor();
            LoadProduct();
            LoadReceipt();

            ClearControl();
            autoCompleteMetroComboBox1.SelectedIndex = -1;
            autoCompleteMetroComboBox1.Focus();

            metroGrid1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            metroGrid1.AllowUserToAddRows = false;
            metroGrid1.AllowUserToDeleteRows = false;
            metroGrid1.ReadOnly = true;
            metroGrid1.RowHeadersVisible = false;
            metroGrid1.MultiSelect = false;
            metroGrid1.AutoGenerateColumns = false;
            metroGrid1.AllowUserToResizeRows = false;
        }


        private void LoadVendor()
        {
            
                using (Context context = new Context())
                {
                    List<KeyValuePair<int, string>> vendornew = context.Vendors.Where(t=>!t.Void && t.IsSeller)
              .Select(o => new { o.ID, o.VendorName }) // only two fields
              .AsEnumerable() // to clients memory
              .Select(o => new KeyValuePair<int, string>(o.ID, o.VendorName))
              .ToList();
                    //cmbCategory.DataSource = vendornew;
                    //cmbCategory.DisplayMember = "Value";
                    //cmbCategory.ValueMember = "Key";

                    autoCompleteMetroComboBox1.DataSource = vendornew;
                    autoCompleteMetroComboBox1.DisplayMember = "Value";
                    autoCompleteMetroComboBox1.ValueMember = "Key";

                }
        }

        private void LoadProduct()
        {

            using (Context context = new Context())
            {
                List<KeyValuePair<int, string>> product = context.Products.Where(t=>!t.Void)
          .Select(o => new { o.ID, o.ProductName }) // only two fields
          .AsEnumerable() // to clients memory
          .Select(o => new KeyValuePair<int, string>(o.ID, o.ProductName))
          .ToList();
                //vendorMetroComboBox.DataSource = product;
                //vendorMetroComboBox.DisplayMember = "Value";
                //vendorMetroComboBox.ValueMember = "Key";

                autoCompleteComboBox1.DataSource = product;
                autoCompleteComboBox1.DisplayMember = "Value";
                autoCompleteComboBox1.ValueMember = "Key";
            }
            
        }
        private void LoadReceipt()
        {
            try
            {
                using (Context context = new Context())
                {
                    foreach (var item in context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit).Where(t => !t.Void && !t.Vendor.IsSeller &&  DbFunctions.TruncateTime(t.Date) == metroDateTime1.Value.Date))
                    {
                     metroGrid2.Rows.Add(item.ID, item.Vendor.VendorName, item.Product.ProductName, item.Product.Unit.Name, item.PurchaseRate, item.Quantity, item.Notes, item.PurchaseRate*item.Quantity);
                    }
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }


        void ClearControl()
        {
            autoCompleteComboBox1.SelectedIndex = -1;
            autoCompleteComboBox1.SelectedItem = null;
            autoCompleteComboBox1.Text = string.Empty;
            txtUnit.Text = string.Empty;
            txtPurchaseRate.Text = string.Empty;
            txtQuantity.Text = string.Empty;
            txtNotes.Text = string.Empty;
            autoCompleteComboBox1.Focus();
            metroGrid1.ClearSelection();
           
        }

        

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (goodReceipt.Count == 0)
                MessageBox.Show("There is no record to Save");
            else
            {
                try
                {
                    foreach (GoodReceipt item in goodReceipt.Where(t => !t.Void))
                    {
                        using (Context context = new Context())
                        {
                            context.GoodReceipts.Add(item);
                            context.SaveChanges();
                        }
                    }
                    metroGrid1.Rows.Clear();
                    goodReceipt = new List<GoodReceipt>();
                }
                //catch (Exception ex)
                //{
                //    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                //}
                catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                {

                    Exception raise = dbEx;
                    foreach (var validationErrors in dbEx.EntityValidationErrors)
                    {
                        foreach (var validationError in validationErrors.ValidationErrors)
                        {
                            string message = string.Format("{0}:{1}",
                                validationErrors.Entry.Entity.ToString(),
                                validationError.ErrorMessage);
                            // raise a new exception nesting  
                            // the current instance as InnerException  
                            raise = new InvalidOperationException(message, raise);
                        }
                    }

                }
               
            }
        }


        private void metroGrid1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SN = (int)metroGrid1.CurrentRow.Cells[0].Value;
          
        }

        private void metroGrid1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (MetroFramework.MetroMessageBox.Show(this, "Are you sure want to delete this record?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question,MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    using (Context context = new Context())
                    {
                        GoodReceipt item = goodReceipt.FirstOrDefault(t => t.SN.Equals(SN));
                        if (item != null)
                        {
                            if (item.Void) { MessageBox.Show("Already Deleted!!"); return; }
                            else
                            {
                                item.Void = true;
                                metroGrid1.CurrentRow.DefaultCellStyle.BackColor = Color.Red;
                                ClearControl();
                            }
                        }
                    }
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    FolderBrowserDialog f = new FolderBrowserDialog();// { Description = "Select File Location", ShowNewFolderButton = true };
            //    if (f.ShowDialog() == DialogResult.OK)
            //    {
            //        using (Context context = new Context())
            //        {
            //            StringBuilder csv = new StringBuilder();
            //            csv.AppendLine("ID, Name, Address, Mobile, Phone, Credit Limit");
            //            foreach (Customer cust in context.Customers)
            //            {
            //                string customerAddress = string.Empty;
            //                if (cust.Address.Contains(','))
            //                    customerAddress = String.Format("\"{0}\"", cust.Address);
            //                else
            //                    customerAddress = cust.Address;

            //                customerAddress = customerAddress.Replace(Environment.NewLine, "\t");
            //                var newLine = string.Format("{0},{1},{2},{3},{4},{5}", cust.ID, cust.CustomerName, customerAddress, cust.Mobile, cust.CreditLimit);
            //                csv.AppendLine(newLine);
            //            }
            //            string path = f.SelectedPath + "\\Customer" + DateTime.Now.ToString().Replace(":", string.Empty).Replace("\\", "_").Replace("/", string.Empty) + ".csv";
            //            File.AppendAllText(path, csv.ToString());
            //            MetroFramework.MetroMessageBox.Show(this, "Exported Successfully On Location " + f.SelectedPath, "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
        }



        private void metroLink1_Click(object sender, EventArgs e)
        {
            //using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "JPEG|*.jpg", ValidateNames = true, Multiselect = false })
            //{
            //    if (ofd.ShowDialog() == DialogResult.OK)
            //        pictureBox.Image = Image.FromFile(ofd.FileName);
            //}
        }

       // private void txtMobile_KeyPress(object sender, KeyPressEventArgs e)
       // {
       //     if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
       //(e.KeyChar != '.'))
       //     {
       //         e.Handled = true;
       //     }
       // }

        private void autoCompleteComboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (autoCompleteComboBox1.Text != string.Empty)
                {
                    if (autoCompleteComboBox1.SelectedValue != null)
                    {
                        e.Handled = true; SendKeys.Send("{TAB}");
                        int pid = Convert.ToInt32(autoCompleteComboBox1.SelectedValue);
                        using (Context context = new Context())
                        {
                            var product = context.Products.FirstOrDefault(t => t.ID.Equals(pid));
                            if (product != null)
                            {
                                txtUnit.Text = product.Unit.Name;
                                txtPurchaseRate.Text = product.PurchaseRate.ToString();
                                txtQuantity.Text = "1";
                                txtNotes.Text = "";
                            }
                        }
                    }

                    else
                    {
                        MessageBox.Show("This Product is not Available!!");
                        autoCompleteComboBox1.SelectedIndex = -1;
                        autoCompleteComboBox1.Focus();
                    }
                
                }
            }
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtQuantity.Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }

            if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && txtQuantity.Text.IndexOf('.') > -1))
                e.Handled = true;
        }

         private bool isValid(MetroFramework.Controls.MetroTextBox textbox, string message)
        {
            if (!string.IsNullOrEmpty(textbox.Text))
                return true;
            MessageBox.Show(message);
            textbox.Focus();
            return false;
        }


        List<GoodReceipt> goodReceipt = new List<GoodReceipt>();
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (autoCompleteMetroComboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please Select Seller Name.");
                autoCompleteMetroComboBox1.Focus();
                return;
            }
            if (autoCompleteComboBox1.SelectedValue == null)
            {
                MessageBox.Show("Please Select Product Name.");
                autoCompleteComboBox1.Focus();
                return;
            }
             if(!isValid(txtPurchaseRate,"Please Enter  Rate"))
                return;

            if(!isValid(txtQuantity,"Please Enter Quantity Value"))
                return;
            if (Convert.ToDecimal(txtQuantity.Text) < 0)
            {
                MessageBox.Show("Quantity should be atleast 1.");
                return;
            }
            else
            {   
                goodReceipt.Add(new GoodReceipt
                {
                    Date = metroDateTime1.Value.Date,
                    Quantity =Convert.ToInt32(txtQuantity.Text),
                    PurchaseRate =Convert.ToDecimal(txtPurchaseRate.Text),
                    Notes = txtNotes.Text,
                    ProductID = Convert.ToInt32(autoCompleteComboBox1.SelectedValue),
                    VendorID = Convert.ToInt32(autoCompleteMetroComboBox1.SelectedValue),
                    SN = goodReceipt.Count +1,
                    
                });
                metroGrid1.Rows.Insert(0, goodReceipt.Count, autoCompleteComboBox1.Text, txtUnit.Text, txtPurchaseRate.Text, txtQuantity.Text, autoCompleteMetroComboBox1.Text, txtNotes.Text, Convert.ToDecimal(txtQuantity.Text) * Convert.ToDecimal(txtPurchaseRate.Text));
                ClearControl();
            }
               
            
        }

        private void autoCompleteComboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (autoCompleteComboBox1.SelectedValue != null)
            {
                int pid = Convert.ToInt32(autoCompleteComboBox1.SelectedValue);
                using (Context context = new Context())
                {
                    var product = context.Products.FirstOrDefault(t => t.ID.Equals(pid));
                    if (product != null)
                    {
                        txtUnit.Text = product.Unit.Name;
                        txtPurchaseRate.Text = product.PurchaseRate.ToString();
                        txtQuantity.Text = "1";
                        txtNotes.Text = "";

                    }
                }
            }
            else
            {
                MessageBox.Show("This Product is not Available!!");
                autoCompleteComboBox1.SelectedIndex = -1;
                autoCompleteComboBox1.Focus();
            }
        }

        private void txtPurchaseRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtPurchaseRate.Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }

            if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && txtPurchaseRate.Text.IndexOf('.') > -1))
                e.Handled = true;
        }

       
      
        //private Image ConvertBytetoImage(byte[] photo)
        //{
        //    Image newImage;
        //    using (MemoryStream ms = new MemoryStream(photo, 0, photo.Length))
        //    {
        //        ms.Write(photo, 0, photo.Length);
        //        newImage = Image.FromStream(ms, true);
        //    }
        //    return newImage;
        //}

    }
}
