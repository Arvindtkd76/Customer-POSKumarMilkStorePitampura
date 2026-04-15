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
    public partial class GoodsIssue : Form
    {
        int goodReceiptID = 0;

        List<GoodReceipt> goodReceipt = new List<GoodReceipt>();
        List<Inventory> inventories = new List<Inventory>();
        public GoodsIssue()
        {
            InitializeComponent();

        }
        protected override void OnShown(EventArgs e)
        {
            LoadInventory();
            LoadVendor();
            LoadProduct();
            LoadReceipt();
            

            ClearControl();
            grdReceipt.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            grdReceipt.AllowUserToAddRows = false;
            grdReceipt.AllowUserToDeleteRows = false;
            grdReceipt.ReadOnly = true;
            grdReceipt.RowHeadersVisible = false;
            grdReceipt.MultiSelect = false;
            grdReceipt.AutoGenerateColumns = false;
            grdReceipt.AllowUserToResizeRows = false;

            grdIssue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            grdIssue.AllowUserToAddRows = false;
            grdIssue.AllowUserToDeleteRows = false;
            grdIssue.ReadOnly = true;
            grdIssue.RowHeadersVisible = false;
            grdIssue.MultiSelect = false;
            grdIssue.AutoGenerateColumns = false;
            grdIssue.AllowUserToResizeRows = false;
            LoadReceiptIssueQty();
        }

        private void LoadInventory()
        {
            using (Context context = new Context())
            {
                grdReceipt.Rows.Clear();
                //foreach (var item in context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit).Where(t => !t.Void && !t.Vendor.IsSeller && DbFunctions.TruncateTime(t.Date) == dtpDate.Value.Date))
                //{
                    
                //    grdReceipt.Rows.Add(item.ID, item.Vendor.VendorName, item.Product.ProductName, item.Product.Unit.Name, item.PurchaseRate, item.Quantity, item.Notes, item.PurchaseRate * item.Quantity);
                //}

                var itemNew = (from t in context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit)
                               where !t.Void && !t.Vendor.IsSeller && DbFunctions.TruncateTime(t.Date) == dtpDate.Value.Date
                               group t by t.ProductID into ttt
                               select new { PID = ttt.Key,pName= context.Products.FirstOrDefault(t => t.ID.Equals(ttt.Key)).ProductName,QTY = ttt.Sum(t => t.Quantity), TotalAmount = ttt.Sum(t => t.Quantity * t.PurchaseRate) }).ToList();
                foreach (var p in itemNew)
                {

                    grdReceipt.Rows.Add(grdReceipt.RowCount, p.PID, p.pName, p.QTY, p.TotalAmount);
                }

               
                try
                {

                    inventories = (from t in context.GoodReceipts.Include(t => t.Vendor).ToList()
                                  where !t.Void && !t.Vendor.IsSeller && t.Date == dtpDate.Value.Date
                                   group t by t.ProductID into tt
                                   select new Inventory { ProductID = tt.Key, QuantityInStock = tt.Sum(t => t.Quantity) }).ToList();
                    
                }
                catch (Exception ex)
                {
                    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

               
            }
        }

        private void LoadReceipt()
        {
            try
            {
                // inventories = new List<Inventory>();
                using (Context context = new Context())
                {
                    grdIssue.Rows.Clear();
                    foreach (var item in context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit).Where(t => !t.Void && t.Vendor.IsSeller && DbFunctions.TruncateTime(t.Date) == dtpDate.Value.Date))
                    {
                        // int quantity = Convert.ToInt32(txtQty.Text) + Convert.ToInt32(txtCaret.Text) * product.CaretValue;
                        Inventory i = inventories.FirstOrDefault(t => t.ProductID.Equals(item.ProductID));
                        if (i != null)
                        {
                            i.QuantityInStock -= item.Quantity;
                        }
                        goodReceipt.Add(new GoodReceipt
                        {
                            ID = item.ID,
                            Date = item.Date,
                            Quantity = item.Quantity,
                            PurchaseRate = item.PurchaseRate,
                            Notes = item.Notes,
                            ProductID = item.ProductID,
                            VendorID = item.VendorID,
                            SN = goodReceipt.Count + 1,
                        });


                        grdIssue.Rows.Insert(0, item.ID, goodReceipt.Count, item.Vendor.VendorName, item.Product.ProductName, item.Product.Unit.Name, item.PurchaseRate, item.Quantity, item.Notes, item.PurchaseRate * item.Quantity);
                        //grdIssue.Rows.Insert(0, goodReceipt.Count, cmbSeller.Text, cmbProduct.Text, txtUnit.Text, txtRate.Text, quantity, txtNotes.Text, quantity * Convert.ToDecimal(txtRate.Text));
                    }
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadReceiptIssueQty()
        {
            try
            {
                using (Context context = new Context())
                {
                    for (int j = 0; j < grdReceipt.Rows.Count; j++)
                    {
                        int id = (int)grdReceipt.Rows[j].Cells[1].Value;
                        var issueQty = context.GoodReceipts.Where(t => !t.Void && t.ProductID.Equals(id) && t.Vendor.IsSeller && DbFunctions.TruncateTime(t.Date) == dtpDate.Value.Date).GroupBy(t => t.ProductID).Select(c => new { TotalQty = c.Sum(p => p.Quantity),TotalAmount=c.Sum(p=>p.PurchaseRate * p.Quantity) }).ToList();
                        if (issueQty.Count() > 0)
                        {
                            int RecQty = (int)grdReceipt.Rows[j].Cells["ReceiveQty"].Value;
                            grdReceipt.Rows[j].Cells["IssueQty"].Value = issueQty[0].TotalQty.ToString();
                            grdReceipt.Rows[j].Cells["IssueAmount"].Value = issueQty[0].TotalAmount.ToString();
                            if (RecQty == issueQty[0].TotalQty)
                                grdReceipt.Rows[j].Visible = false;
                            else
                                grdReceipt.Rows[j].Visible = true;

                        }
                        else
                        {
                            grdReceipt.Rows[j].Cells["IssueQty"].Value = 0;
                            grdReceipt.Rows[j].Cells["IssueAmount"].Value = 0;
                        }
                           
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
            txtCaret.TextChanged -= txtCaret_TextChanged;
            txtQty.TextChanged -= txtQty_TextChanged;

            cmbSeller.SelectedIndex = -1;
            cmbProduct.SelectedItem = null;
            cmbProduct.Text = string.Empty;
            txtUnit.Text = string.Empty;
            txtRate.Text = string.Empty;
            txtQty.Text = string.Empty;
            txtNotes.Text = string.Empty;
            txtTotal.Text = string.Empty;
            txtCaret.Text = "0";
            btnAdd.Text = "ADD";
            cmbSeller.Focus();
            grdIssue.ClearSelection();

            txtCaret.TextChanged += txtCaret_TextChanged;
            txtQty.TextChanged += txtQty_TextChanged;
        }
        private void LoadVendor()
        {

            using (Context context = new Context())
            {
                List<KeyValuePair<int, string>> vendornew = context.Vendors.Where(t => !t.Void && t.IsSeller)
          .Select(o => new { o.ID, o.VendorName }) // only two fields
          .AsEnumerable() // to clients memory
          .Select(o => new KeyValuePair<int, string>(o.ID, o.VendorName))
          .ToList();
                //cmbCategory.DataSource = vendornew;
                //cmbCategory.DisplayMember = "Value";
                //cmbCategory.ValueMember = "Key";

                cmbSeller.DataSource = vendornew;
                cmbSeller.DisplayMember = "Value";
                cmbSeller.ValueMember = "Key";

            }
        }

        private void LoadProduct()
        {
            using (Context context = new Context())
            {
                List<KeyValuePair<int, string>> product = context.Products.Where(t => !t.Void).OrderBy(t => t.OrderValue)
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
                                Inventory i = inventories.FirstOrDefault(t => t.ProductID.Equals(pid));
                                if (i != null)
                                {
                                    string remqty = i.QuantityInStock.ToString();
                                    txtRemQty.Text = remqty;
                                }
                                else
                                {
                                    txtRemQty.Text = "";
                                }
                                txtUnit.Text = product.Unit.Name;
                                txtRate.Text = product.SaleRate.ToString();
                                txtQty.Text = "0";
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

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtQty.Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }

            if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && txtQty.Text.IndexOf('.') > -1))
                e.Handled = true;
        }
        private bool isValid(TextBox textbox, string message)
        {
            if (!string.IsNullOrEmpty(textbox.Text))
                return true;
            MessageBox.Show(message);
            textbox.Focus();
            return false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbSeller.SelectedValue == null)
            {
                MessageBox.Show("Please Select Seller Name. !! ");
                cmbSeller.Focus();
                return;
            }
            if (cmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Please Select Product Name. !!");
                cmbProduct.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtCaret.Text))
            {
                MessageBox.Show("Please Enter Caret Value. !!");
                txtCaret.Focus();
                return;
            }

            if (!isValid(txtRate, "Please Enter  Rate !!"))
                return;

            if (!isValid(txtQty, "Please Enter Quantity Value !!"))
                return;
            if (Convert.ToDecimal(txtQty.Text) < 0)
            {
                MessageBox.Show("Quantity should be atleast 1. !!");
                txtQty.Focus();
                return;
            }
            if (Convert.ToDecimal(txtTotal.Text) == 0)
            {
                MessageBox.Show("Total Quantity should be atleast 1. !!");
                txtQty.Focus();
                return;
            }
            else
            {
                int pID = (int)cmbProduct.SelectedValue;
                using (Context context = new Context())
                {
                    var product = context.Products.FirstOrDefault(t => t.ID.Equals(pID));
                    if (product != null)
                    {
                        int quantity = Convert.ToInt32(txtQty.Text) + Convert.ToInt32(txtCaret.Text) * product.CaretValue;
                        if (btnAdd.Text == "ADD")
                        {
                            int vid = (int)cmbSeller.SelectedValue;
                            var item = context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit).Where(t => !t.Void && t.Vendor.IsSeller && t.ProductID.Equals(pID) && t.VendorID.Equals(vid) && DbFunctions.TruncateTime(t.Date) == dtpDate.Value.Date);
                            if (item.Count() > 0)
                                if (MessageBox.Show("This Product Is Allready Added !! " + Environment.NewLine + " Do You want to again Added !!", "Title", MessageBoxButtons.YesNo) == DialogResult.No)
                                    return;

                            Inventory i = inventories.FirstOrDefault(t => t.ProductID.Equals(pID));
                            if (i != null && i.QuantityInStock >= quantity)
                            {
                                i.QuantityInStock -= quantity;
                                var x = new GoodReceipt
                                {
                                    Date = dtpDate.Value.Date,
                                    Quantity = quantity,
                                    PurchaseRate = Convert.ToDecimal(txtRate.Text),
                                    Notes = txtNotes.Text,
                                    ProductID = Convert.ToInt32(cmbProduct.SelectedValue),
                                    VendorID = Convert.ToInt32(cmbSeller.SelectedValue),
                                    SN = goodReceipt.Count + 1,
                                };
                                context.GoodReceipts.Add(x);
                                context.SaveChanges();
                                grdIssue.Rows.Insert(0, x.ID, grdIssue.Rows.Count + 1, cmbSeller.Text, cmbProduct.Text, txtUnit.Text, txtRate.Text, quantity, txtNotes.Text, quantity * x.PurchaseRate);
                                ClearControlNew();
                                LoadReceiptIssueQty();


                            }
                            else
                                MessageBox.Show("Available Stock for this product is " + (i == null ? "0" : i.QuantityInStock.ToString()));
                        }

                        else
                        {

                            GoodReceipt item = context.GoodReceipts.FirstOrDefault(t => !t.Void && t.ID.Equals(goodReceiptID));
                            if (item != null)
                            {
                                Inventory i = inventories.FirstOrDefault(t => t.ProductID.Equals(pID));
                                if (i != null)
                                {
                                    i.QuantityInStock += item.Quantity;
                                    if (i.QuantityInStock >= quantity)
                                    {
                                        i.QuantityInStock -= quantity;
                                        item.Quantity = quantity;
                                        item.PurchaseRate = Convert.ToDecimal(txtRate.Text);
                                        item.Notes = txtNotes.Text;
                                        item.ProductID = Convert.ToInt32(cmbProduct.SelectedValue);
                                        item.VendorID = Convert.ToInt32(cmbSeller.SelectedValue);
                                        context.SaveChanges();
                                        DataGridViewRow row = grdIssue.SelectedRows[0];
                                        row.Cells[2].Value = cmbSeller.Text;
                                        row.Cells[3].Value = cmbProduct.Text;
                                        row.Cells[4].Value = txtUnit.Text;
                                        row.Cells[5].Value = txtRate.Text; //quantity, txtNotes.Text, quantity * x.PurchaseRate
                                        row.Cells[6].Value = quantity;
                                        row.Cells[7].Value = txtNotes.Text;
                                        row.Cells[8].Value = quantity * Convert.ToDecimal(txtRate.Text);
                                    }
                                    else
                                    {
                                        MessageBox.Show("Available Stock for this product is " + i.QuantityInStock.ToString());
                                        i.QuantityInStock -= item.Quantity;
                                    }

                                }
                                ClearControlNew();
                                LoadReceiptIssueQty();

                               
                                
                            }
                            
                           
                        }
                    }
                }
            }

        }
        void ClearControlNew()
        {
            txtCaret.TextChanged -= txtCaret_TextChanged;
            txtQty.TextChanged -= txtQty_TextChanged;
            cmbProduct.SelectedItem = null;
            cmbProduct.Text = string.Empty;
            txtUnit.Text = string.Empty;
            txtRate.Text = string.Empty;
            txtQty.Text = string.Empty;
            txtNotes.Text = string.Empty;
            txtTotal.Text = string.Empty;
            txtRemQty.Text = string.Empty;
            txtCaret.Text = "0";
            btnAdd.Text = "ADD";
            cmbProduct.Focus();
            grdIssue.ClearSelection();

            txtCaret.TextChanged += txtCaret_TextChanged;
            txtQty.TextChanged += txtQty_TextChanged;
            //using (Context context = new Context())
            //{
            //    for (int j = 0; j < grdReceipt.Rows.Count - 1; j++)
            //    {
            //        int id = (int)grdReceipt.Rows[j].Cells[1].Value;
            //        var issueQty = context.GoodReceipts.Where(t => !t.Void && t.ProductID.Equals(id) && t.Vendor.IsSeller && DbFunctions.TruncateTime(t.Date) == dtpDate.Value.Date).GroupBy(t => t.ProductID).Select(c => new { TotalQty = c.Sum(p => p.Quantity) });


            //        grdReceipt.Rows[j].Cells["IssueQty"].Value = 0;

            //    }
            //}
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
                        Inventory i = inventories.FirstOrDefault(t => t.ProductID.Equals(pid));
                        if (i != null)
                        {
                            string remqty = i.QuantityInStock.ToString();
                            txtRemQty.Text = remqty;
                        }
                        else
                        {
                            txtRemQty.Text = "";
                        }
                        txtUnit.Text = product.Unit.Name;
                        txtRate.Text = product.SaleRate.ToString();
                        txtQty.Text = "0";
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

        private void txtRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtRate.Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }

            if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && txtRate.Text.IndexOf('.') > -1))
                e.Handled = true;
        }

        //private void btnClose_Click(object sender, EventArgs e)
        //{
        //    this.Close();
        //}

        //private void btnSubmit_Click(object sender, EventArgs e)
        //{
        //    if (goodReceipt.Count == 0)
        //        MessageBox.Show("There is no record to Save");
        //    else
        //    {
        //        try
        //        {
        //            foreach (GoodReceipt item in goodReceipt)
        //            {
        //                using (Context context = new Context())
        //                {
        //                    if (item.ID == 0 && !item.Void)
        //                        context.GoodReceipts.Add(item);
        //                    else if(item.ID!=0)
        //                    {
        //                        GoodReceipt g = context.GoodReceipts.FirstOrDefault(t => t.ID.Equals(item.ID));
        //                        g.Notes = item.Notes;
        //                        g.ProductID= item.ProductID;
        //                        g.PurchaseRate = item.PurchaseRate;
        //                        g.Quantity = item.Quantity;
        //                        g.VendorID = item.VendorID;
        //                        g.Void = item.Void;
        //                    }
        //                    context.SaveChanges();
        //                    MessageBox.Show("Record Saved Successfully");
        //                }
        //            }
        //            //grdIssue.Rows.Clear();
        //            // goodReceipt = new List<GoodReceipt>();
        //        }
        //        //catch (Exception ex)
        //        //{
        //        //    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

        //        //}
        //        catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
        //        {

        //            Exception raise = dbEx;
        //            foreach (var validationErrors in dbEx.EntityValidationErrors)
        //            {
        //                foreach (var validationError in validationErrors.ValidationErrors)
        //                {
        //                    string message = string.Format("{0}:{1}",
        //                        validationErrors.Entry.Entity.ToString(),
        //                        validationError.ErrorMessage);
        //                    // raise a new exception nesting  
        //                    // the current instance as InnerException  
        //                    raise = new InvalidOperationException(message, raise);
        //                }
        //            }

        //        }

        //    }
        //}

        //private void btnClear_Click(object sender, EventArgs e)
        //{
        //    ClearControl();
        //}



        private void txtCaret_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtCaret.Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }

            if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && txtQty.Text.IndexOf('.') > -1))
                e.Handled = true;
        }

        private void txtNotes_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {

                e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");

            }
        }

        private void cmbSeller_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbSeller.Text != string.Empty)
                {
                    if (cmbSeller.SelectedValue != null)
                    {
                        using (Context context = new Context())
                        {
                            e.Handled = true; SendKeys.Send("{TAB}");
                            int sellerID = Convert.ToInt32(cmbSeller.SelectedValue);

                            var seller = context.SellerProducts.FirstOrDefault(t => t.SellerID.Equals(sellerID));
                            if (seller != null)
                            {
                                List<KeyValuePair<int, string>> product = (from s in context.Products
                                                                           join c in context.SellerProducts on s.ID equals c.ProductID
                                                                           where s.Void == false && c.SellerID == seller.SellerID
                                                                           orderby s.OrderValue
                                                                           select new
                                                                           {
                                                                               s.ID,
                                                                               s.ProductName
                                                                           }).AsEnumerable().Select(o => new KeyValuePair<int, string>(o.ID, o.ProductName)).ToList();



                                cmbProduct.DataSource = product;
                                cmbProduct.DisplayMember = "Value";
                                cmbProduct.ValueMember = "Key";

                                
                            }
                            else
                                LoadProduct();

                        }
                        cmbProduct.SelectedIndex = -1;

                    }

                    else
                    {
                        MessageBox.Show("This Seller is not Available!!");
                        cmbSeller.SelectedIndex = -1;
                        cmbSeller.Focus();
                    }

                }
            }
        }

        private void grdIssue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (MessageBox.Show(this, "Are you sure want to delete this record?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    using (Context context = new Context())
                    {
                        GoodReceipt item = context.GoodReceipts.FirstOrDefault(t => t.ID.Equals(goodReceiptID));

                        if (item != null)
                        {
                            if (item.Void) { MessageBox.Show("Already Deleted!!"); return; }
                            else
                            {

                                item.Void = true;
                                grdIssue.CurrentRow.DefaultCellStyle.BackColor = Color.Red;

                                 Inventory i = inventories.FirstOrDefault(t => t.ProductID.Equals(item.ProductID));
                                 if (i != null)
                                 {
                                     i.QuantityInStock += item.Quantity;
                                 }
                                 context.SaveChanges();
                                ClearControl();
                            }
                        }
                    }
                }
            }
        }

        private void grdIssue_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            goodReceiptID = (int)grdIssue.CurrentRow.Cells[0].Value;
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
            //    txtCaret.Text = "0";
            //}

        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Please Select Product Name. !!");
                cmbProduct.Focus();
                return;
            }
            else CalculateTotalPacket();

        }

        private void CalculateTotalPacket()
        {
            using (Context context = new Context())
            {
                int pid = (int)cmbProduct.SelectedValue;
                var x = context.Products.FirstOrDefault(t => t.ID.Equals(pid));
                int caretValue, packetValue;
                int.TryParse(txtQty.Text, out packetValue);
                int.TryParse(txtCaret.Text, out caretValue);
                if (x != null)
                {
                    txtTotal.Text = (caretValue * x.CaretValue + packetValue).ToString();
                }
            }
        }

        private void grdIssue_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            using (Context context = new Context())
            {
                int sellerID = 0;
                GoodReceipt item = context.GoodReceipts.FirstOrDefault(t =>!t.Void && t.ID.Equals(goodReceiptID));
                if (item != null)
                {
                   
                    cmbSeller.SelectedValue = item.VendorID;
                    sellerID = item.VendorID;
                    var seller = context.SellerProducts.FirstOrDefault(t => t.SellerID.Equals(sellerID));
                    if (seller != null)
                    {
                        List<KeyValuePair<int, string>> product = (from s in context.Products
                                                                   join c in context.SellerProducts on s.ID equals c.ProductID
                                                                   where s.Void == false && c.SellerID == seller.SellerID
                                                                   orderby s.OrderValue
                                                                   select new
                                                                   {
                                                                       s.ID,
                                                                       s.ProductName
                                                                   }).AsEnumerable().Select(o => new KeyValuePair<int, string>(o.ID, o.ProductName)).ToList();



                        cmbProduct.DataSource = product;
                        cmbProduct.DisplayMember = "Value";
                        cmbProduct.ValueMember = "Key";
                    }
                    else
                        LoadProduct();



                    cmbProduct.SelectedValue = item.ProductID;
                   
                    

                    txtQty.Text = item.Quantity.ToString();
                    var p = context.Products.FirstOrDefault(t => t.ID.Equals(item.ProductID));
                    if (p != null)
                     {
                         txtUnit.Text = p.Unit.Name;
                     }
                    txtRate.Text = item.PurchaseRate.ToString();
                    txtNotes.Text = item.Notes;
                    txtCaret.Text = "0";
                    txtRemQty.Text = "";
                   
                }
              



            }
            //cmbProduct.SelectedIndex = -1;
            btnAdd.Text = "UPDATE";
            cmbSeller.Focus();

        }

        private void cmbSeller_SelectionChangeCommitted(object sender, EventArgs e)
        {
            using (Context context = new Context())
            {
                int sellerID = Convert.ToInt32(cmbSeller.SelectedValue);

                var seller = context.SellerProducts.FirstOrDefault(t => t.SellerID.Equals(sellerID));
                if (seller != null)
                {
                    List<KeyValuePair<int, string>> product = (from s in context.Products
                                                               join c in context.SellerProducts on s.ID equals c.ProductID
                                                               where s.Void == false && c.SellerID == seller.SellerID
                                                               orderby s.OrderValue
                                                               select new
                                                               {
                                                                   s.ID,
                                                                   s.ProductName
                                                               }).AsEnumerable().Select(o => new KeyValuePair<int, string>(o.ID, o.ProductName)).ToList();



                    cmbProduct.DataSource = product;
                    cmbProduct.DisplayMember = "Value";
                    cmbProduct.ValueMember = "Key";
                }
                else
                    LoadProduct();
            }
            cmbProduct.SelectedIndex = -1;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            using (InvoiceDialog inv = new InvoiceDialog())
            {
                if (grdIssue.RowCount > 0)
                {
                    if (inv.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        using (Context context = new Context())
                        {
                            int vID = inv.invoiceNumber;
                            PData = new List<PrintData>();
                            foreach (var item in context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit).Where(t => !t.Void && t.Vendor.IsSeller && t.VendorID.Equals(vID) && DbFunctions.TruncateTime(t.Date) == dtpDate.Value.Date))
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
                                Print.Date = dtpDate.Value.Date;
                                PData.Add(Print);
                            }
                           

                            List<int> comID = PData.Select(t => t.VendorID).Distinct().ToList();
                            foreach (var item in comID)
                            {

                                POSApplication.Report.rptReceiptReport report = new POSApplication.Report.rptReceiptReport(PData.Where(t => t.VendorID.Equals(item)).ToList(), "ISSUE REPORT");
                                POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);

                                report.PrintingSystem.StartPrint += report_StartPrint;
                                report.Print();
                            }
                            PData = new List<PrintData>();
                        }

                    }
                }
                else
                {
                    if (PData.Count == 0)
                    {
                        MessageBox.Show("Please Add Product !!");
                        return;
                    }
                }
            }
           
        }
        private void report_StartPrint(object sender, DevExpress.XtraPrinting.PrintDocumentEventArgs e)
        {
            e.PrintDocument.PrinterSettings.Copies = 1;
        }

        List<PrintData> PData = new List<PrintData>();


    }
}
