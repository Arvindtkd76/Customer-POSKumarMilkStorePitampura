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
using PointOfSale.Report;

namespace PointOfSale
{
    public partial class ucGoodsReceipt : MetroFramework.Controls.MetroUserControl
    {
        public ucGoodsReceipt()
        {
            InitializeComponent();
            //Connect();
        }

        int goodReceiptID = 0;

       
        private void ucGoodsReceipt_Load(object sender, EventArgs e)
        {
           // List<string>  str= new List<string>{ "pawan", "krish", "pradeep" ,"krishna"};

            LoadVendor();
          

            LoadProductNew();
            ClearControl();
            VendorCombo.SelectedIndex = -1;
            VendorCombo.Focus();

            metroGrid1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            metroGrid1.AllowUserToAddRows = false;
            metroGrid1.AllowUserToDeleteRows = false;
            metroGrid1.ReadOnly = true;
            metroGrid1.RowHeadersVisible = false;
            metroGrid1.MultiSelect = false;
            metroGrid1.AutoGenerateColumns = false;
            metroGrid1.AllowUserToResizeRows = false;
            LoadReceipt();
        }


        private void LoadVendor()
        {
            
                using (Context context = new Context())
                {
                    List<KeyValuePair<int, string>> vendornew = context.Vendors.Where(t=>!t.Void && !t.IsSeller)
              .Select(o => new { o.ID, o.VendorName }) // only two fields
              .AsEnumerable() // to clients memory
              .Select(o => new KeyValuePair<int, string>(o.ID, o.VendorName))
              .ToList();
                    //cmbCategory.DataSource = vendornew;
                    //cmbCategory.DisplayMember = "Value";
                    //cmbCategory.ValueMember = "Key";

                    VendorCombo.DataSource = vendornew;
                    VendorCombo.DisplayMember = "Value";
                    VendorCombo.ValueMember = "Key";

                }
        }
        private void LoadReceipt()
        {
            try
            {
                
                using (Context context = new Context())
                {
                    metroGrid1.Rows.Clear();
                    foreach (var item in context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit).Where(t => !t.Void && !t.Vendor.IsSeller && DbFunctions.TruncateTime(t.Date) == metroDateTime1.Value.Date))
                    {

                        //goodReceipt.Add(new GoodReceipt
                        //{
                        //    ID = item.ID,
                        //    Date = item.Date,
                        //    Quantity = item.Quantity,
                        //    PurchaseRate = item.PurchaseRate,
                        //    Notes = item.Notes,
                        //    ProductID = item.ProductID,
                        //    VendorID = item.VendorID,
                        //    SN = goodReceipt.Count + 1,
                        //});
                        metroGrid1.Rows.Insert(0, item.ID, metroGrid1.Rows.Count+1, item.Vendor.VendorName, item.Product.ProductName, item.Quantity, item.Product.Unit.Name, item.PurchaseRate, item.Notes, item.PurchaseRate * item.Quantity);
                       
                       
                    }
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //private void LoadProduct()
        //{

        //    using (Context context = new Context())
        //    {
        //        List<KeyValuePair<int, string>> product = context.Products.Where(t=>!t.Void)
        //  .Select(o => new { o.ID, o.ProductName }) // only two fields
        //  .AsEnumerable() // to clients memory
        //  .Select(o => new KeyValuePair<int, string>(o.ID, o.ProductName))
        //  .ToList();
        //        //vendorMetroComboBox.DataSource = product;
        //        //vendorMetroComboBox.DisplayMember = "Value";
        //        //vendorMetroComboBox.ValueMember = "Key";

        //        ProductCombo.DataSource = product;
        //        ProductCombo.DisplayMember = "Value";
        //        ProductCombo.ValueMember = "Key";
        //    }
        //}
        private void LoadProductNew()
        {

            using (Context context = new Context())
            {
                List<KeyValuePair<int, string>> product = context.Products.Where(t => !t.Void).OrderBy(t=>t.OrderValue)
          .Select(o => new { o.ID, o.ProductName }) // only two fields
          .AsEnumerable() // to clients memory
          .Select(o => new KeyValuePair<int, string>(o.ID, o.ProductName))
          .ToList();
                //vendorMetroComboBox.DataSource = product;
                //vendorMetroComboBox.DisplayMember = "Value";
                //vendorMetroComboBox.ValueMember = "Key";

                cmbProduct.DataSource = product;
                cmbProduct.DisplayMember = "Value";
                cmbProduct.ValueMember = "Key";

            }
        }

        void ClearControl()
        {
            txtCaret.TextChanged -= txtCaret_TextChanged;
            txtQuantity.TextChanged -= txtQuantity_TextChanged;

            cmbProduct.SelectedIndex = -1;
            cmbProduct.SelectedItem = null;
            cmbProduct.Text = string.Empty;
            txtUnit.Text = string.Empty;
            txtPurchaseRate.Text = string.Empty;
            txtQuantity.Text = string.Empty;
            txtNotes.Text = string.Empty;
            txtTotal.Text = string.Empty;
            txtCaret.Text = "0";
            cmbProduct.Focus();
            btnAdd.Text = "ADD";
            metroGrid1.ClearSelection();


            txtCaret.TextChanged += txtCaret_TextChanged;
            txtQuantity.TextChanged += txtQuantity_TextChanged;
           
        }

        

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            //if (goodReceipt.Count == 0)
            //    MessageBox.Show("There is no record to Save");
            //else
            //{
            //    try
            //    {
            //        foreach (GoodReceipt item in goodReceipt.Where(t => !t.Void))
            //        {
            //            using (Context context = new Context())
            //            {
            //                context.GoodReceipts.Add(item);
            //                context.SaveChanges();
            //            }
            //        }
            //        metroGrid1.Rows.Clear();
            //        goodReceipt = new List<GoodReceipt>();
            //    }
            //    //catch (Exception ex)
            //    //{
            //    //    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

            //    //}
            //    catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            //    {

            //        Exception raise = dbEx;
            //        foreach (var validationErrors in dbEx.EntityValidationErrors)
            //        {
            //            foreach (var validationError in validationErrors.ValidationErrors)
            //            {
            //                string message = string.Format("{0}:{1}",
            //                    validationErrors.Entry.Entity.ToString(),
            //                    validationError.ErrorMessage);
            //                // raise a new exception nesting  
            //                // the current instance as InnerException  
            //                raise = new InvalidOperationException(message, raise);
            //            }
            //        }

            //    }
               
            //}
        }


        private void metroGrid1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            goodReceiptID = (int)metroGrid1.CurrentRow.Cells[0].Value;
          
        }

        private void metroGrid1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (MetroFramework.MetroMessageBox.Show(this, "Are you sure want to delete this record?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question,MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    using (Context context = new Context())
                    {
                        GoodReceipt item =context.GoodReceipts.FirstOrDefault(t => t.ID.Equals(goodReceiptID));
                        if (item != null)
                        {
                            if (item.Void) { MessageBox.Show("Already Deleted!!"); return; }
                            else
                            {
                                item.Void = true;
                               // goodReceipt.FirstOrDefault(t => t.ID.Equals(goodReceiptID)).Void = true;
                                metroGrid1.CurrentRow.DefaultCellStyle.BackColor = Color.Red;
                                context.SaveChanges();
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


       


       

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtQuantity.Text))
                {
                    e.Handled = true; 
                    //System.Windows.Forms.SendKeys.Send("{TAB}");
                    txtPurchaseRate.Focus();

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


        //List<GoodReceipt> goodReceipt = new List<GoodReceipt>();
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (VendorCombo.SelectedValue == null)
            {
                MessageBox.Show("Please Select Vendor Name.");
                VendorCombo.Focus();
                return;
            }
            if (cmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Please Select Product Name.");
                cmbProduct.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtCaret.Text))
            {
                MessageBox.Show("Please Enter Caret Value. !!");
                txtCaret.Focus();
                return;
            }
             if(!isValid(txtPurchaseRate,"Please Enter Purchase Rate"))
                return;

            if(!isValid(txtQuantity,"Please Enter Quantity Value"))
                return;
            if (Convert.ToDecimal(txtQuantity.Text) < 0)
            {
                MessageBox.Show("Quantity should be atleast 1.");
                return;
            }
            if (Convert.ToDecimal(txtTotal.Text) == 0)
            {
                MessageBox.Show("Total Quantity should be atleast 1. !!");
                txtQuantity.Focus();
                return;
            }

            else
            {
                int pid = (int)cmbProduct.SelectedValue;
                using (Context context = new Context()) {
                    var product = context.Products.FirstOrDefault(t => t.ID.Equals(pid));
                    if (product != null)
                    {


                       int quantity = Convert.ToInt32(txtQuantity.Text) + Convert.ToInt32(txtCaret.Text)*product.CaretValue;
                       if (btnAdd.Text == "ADD")
                       {
                           int vid = (int)VendorCombo.SelectedValue;

                           var item = context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit).Where(t => !t.Void && !t.Vendor.IsSeller && t.ProductID.Equals(pid) && t.VendorID.Equals(vid) && DbFunctions.TruncateTime(t.Date) == metroDateTime1.Value.Date);
                           if (item.Count() > 0)
                           if (MessageBox.Show("This Product Is Allready Added !! " + Environment.NewLine + " Do You want to again Added !!", "Title", MessageBoxButtons.YesNo) == DialogResult.No)
                               return;
                           

                               var x = new GoodReceipt
                                {
                                    Date = metroDateTime1.Value.Date,
                                    Quantity = quantity,
                                    PurchaseRate = Convert.ToDecimal(txtPurchaseRate.Text),
                                    Notes = txtNotes.Text,
                                    ProductID = Convert.ToInt32(cmbProduct.SelectedValue),
                                    VendorID = Convert.ToInt32(VendorCombo.SelectedValue),
                                    //SN = goodReceipt.Count + 1,
                                };
                               context.GoodReceipts.Add(x);
                               // goodReceipt.Add(x);
                               context.SaveChanges();

                               metroGrid1.Rows.Insert(0, x.ID, metroGrid1.Rows.Count + 1, VendorCombo.Text, cmbProduct.Text, quantity, txtUnit.Text, txtPurchaseRate.Text, txtNotes.Text, quantity * Convert.ToDecimal(txtPurchaseRate.Text), Convert.ToInt32(VendorCombo.SelectedValue));

                               ClearControl();
                         
                       }
                       else
                       {
                            GoodReceipt item = context.GoodReceipts.FirstOrDefault(t =>!t.Void && t.ID.Equals(goodReceiptID));
                             if (item != null)
                             {
                                
                                 item.Quantity = quantity;
                                 item.PurchaseRate = Convert.ToDecimal(txtPurchaseRate.Text);
                                 item.Notes = txtNotes.Text;
                                 item.ProductID = Convert.ToInt32(cmbProduct.SelectedValue);
                                 item.VendorID = Convert.ToInt32(VendorCombo.SelectedValue);
                                 context.SaveChanges();

                                 DataGridViewRow row = metroGrid1.SelectedRows[0];
                                 row.Cells[2].Value = VendorCombo.Text;
                                 row.Cells[3].Value = cmbProduct.Text;

                                 row.Cells[4].Value = quantity;
                                 row.Cells[5].Value = txtUnit.Text; //quantity, txtNotes.Text, quantity * x.PurchaseRate
                                 row.Cells[6].Value = txtPurchaseRate.Text;
                                 row.Cells[7].Value = txtNotes.Text;
                                 row.Cells[8].Value = quantity * Convert.ToDecimal(txtPurchaseRate.Text);
                                 row.Cells[9].Value = Convert.ToInt32(VendorCombo.SelectedValue);
                                }

                                ClearControl();


                       }

                        
                    }

                }
               
            }
                
            
        }

       

        private void txtPurchaseRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtPurchaseRate.Text))
                {
                    e.Handled = true; 
                    //System.Windows.Forms.SendKeys.Send("{TAB}");
                    txtNotes.Focus();
                }
            }

            if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && txtPurchaseRate.Text.IndexOf('.') > -1))
                e.Handled = true;
        }

     

       

        private void txtCaret_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtCaret.Text))
                {
                    e.Handled = true; 
                    //System.Windows.Forms.SendKeys.Send("{TAB}");
                    txtQuantity.Focus();
                }
            }

            if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && txtQuantity.Text.IndexOf('.') > -1))
                e.Handled = true;
        }

        private void txtNotes_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                
                    e.Handled = true; 
                    //System.Windows.Forms.SendKeys.Send("{TAB}");
                    btnAdd.Focus();
                
            }
        }




        private void CalculateTotalPacket()
        {
            using (Context context = new Context())
            {
                int pid = (int)cmbProduct.SelectedValue;
                var x = context.Products.FirstOrDefault(t => t.ID.Equals(pid));
                int caretValue, packetValue;
                int.TryParse(txtQuantity.Text, out packetValue);
                int.TryParse(txtCaret.Text, out caretValue);
                if (x != null)
                {
                    txtTotal.Text = (caretValue * x.CaretValue + packetValue).ToString();
                }
            }
        }

        private void txtCaret_TextChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Please Select Product Name. !!");
                cmbProduct.Focus();
                return;
            }
            else CalculateTotalPacket();
            //if (!string.IsNullOrWhiteSpace(txtCaret.Text))
            //{
            //    CalculateTotalPacket();
            //}
            //else
            //{
            //    txtCaret.TextChanged -= txtCaret_TextChanged;
            //    txtCaret.Text = "0";
            //    txtCaret.TextChanged += txtCaret_TextChanged;
            //}
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Please Select Product Name. !!");
                cmbProduct.Focus();
                return;
            }

            else CalculateTotalPacket();
        }

        private void metroGrid1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            using (Context context = new Context())
            {
                GoodReceipt item = context.GoodReceipts.FirstOrDefault(t => !t.Void && t.ID.Equals(goodReceiptID));
                if (item != null)
                {
                    VendorCombo.SelectedValue = item.VendorID;
                    cmbProduct.SelectedValue = item.ProductID;
                    txtQuantity.Text = item.Quantity.ToString();
                    var product = context.Products.FirstOrDefault(t => t.ID.Equals(item.ProductID));
                    if (product != null)
                    {
                        txtUnit.Text = product.Unit.Name;
                    }
                    txtPurchaseRate.Text = item.PurchaseRate.ToString();
                    txtNotes.Text = item.Notes;
                    txtCaret.Text = "0";

                }
            }
            btnAdd.Text = "UPDATE";
        }

        private void cmbProduct_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue != null)
            {
                int pid = Convert.ToInt32(cmbProduct.SelectedValue);
                using (Context context = new Context())
                {
                    var product = context.Products.FirstOrDefault(t => t.ID.Equals(pid));
                    if (product != null)
                    {
                        txtUnit.Text = product.Unit.Name;
                        txtPurchaseRate.Text = product.PurchaseRate.ToString();
                        txtQuantity.Text = "0";
                        txtNotes.Text = "";

                    }
                }
            }
            else
            {
                MessageBox.Show("This Product is not Available!!");
                cmbProduct.SelectedIndex = -1;
                cmbProduct.Focus();
            }
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            //textBox1.Font = new Font(textBox1.Font.FontFamily, Convert.ToInt32(cmbProduct.SelectedItem), textBox1.Font.Style);
            //if (cmbProduct.SelectedValue != null)
            //{
            //    int pid = Convert.ToInt32(cmbProduct.SelectedValue);
            //    using (Context context = new Context())
            //    {
            //        var product = context.Products.FirstOrDefault(t => t.ID.Equals(pid));
            //        if (product != null)
            //        {
            //            txtUnit.Text = product.Unit.Name;
            //            txtPurchaseRate.Text = product.PurchaseRate.ToString();
            //            txtQuantity.Text = "1";
            //            txtNotes.Text = "";

            //        }
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("This Product is not Available!!");
            //    cmbProduct.SelectedIndex = -1;
            //    cmbProduct.Focus();
            //}
        }

        private void cmbProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbProduct.Text != string.Empty)
                {
                    if (cmbProduct.SelectedValue != null)
                    {
                        e.Handled = true; SendKeys.Send("{TAB}");
                        int pid = Convert.ToInt32(cmbProduct.SelectedValue);
                        using (Context context = new Context())
                        {
                            var product = context.Products.FirstOrDefault(t => t.ID.Equals(pid));
                            if (product != null)
                            {
                                txtUnit.Text = product.Unit.Name;
                                txtPurchaseRate.Text = product.PurchaseRate.ToString();
                                txtQuantity.Text = "0";
                                txtNotes.Text = "";
                            }
                        }
                    }

                    else
                    {
                        MessageBox.Show("This Product is not Available!!");
                        cmbProduct.SelectedIndex = -1;
                        cmbProduct.Focus();
                    }

                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {   
            using (Context context = new Context())
            {
                PData = new List<PrintData>(); 
                foreach (var item in context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit).Where(t => !t.Void && !t.Vendor.IsSeller && DbFunctions.TruncateTime(t.Date) == metroDateTime1.Value.Date))
                {
                    PrintData Print = new PrintData();
                    Print.Date = item.Date;
                    Print.ProductName = item.Product.ProductName;
                    Print.PurchaseRate = item.PurchaseRate;
                    Print.Amount = item.PurchaseRate * item.Quantity;
                    Print.Quantity = item.Quantity;
                    Print.Notes = item.Notes;
                    Print.VendorName = item.Vendor.VendorName;
                    Print.VendorID = item.VendorID;
                    Print.Date = metroDateTime1.Value.Date;
                    PData.Add(Print);
                }
                if (PData.Count == 0 )
                {
                    MessageBox.Show("Please Add Product !!");
                    return;
                }

                List<int> comID = PData.Select(t => t.VendorID).Distinct().ToList();
                 foreach (var item in comID)
                 {
                    
                     POSApplication.Report.rptReceiptReport report = new POSApplication.Report.rptReceiptReport(PData.Where(t => t.VendorID.Equals(item)).ToList(),"RECEIPT REPORT");
                     POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);

                     report.PrintingSystem.StartPrint += report_StartPrint;
                     report.Print();
                 }
                 PData = new List<PrintData>(); 
            }
        }
        private void report_StartPrint(object sender, DevExpress.XtraPrinting.PrintDocumentEventArgs e)
        {
            e.PrintDocument.PrinterSettings.Copies =1;
        }

       List<PrintData> PData = new List<PrintData>();
      


    }
}
