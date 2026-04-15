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

namespace PointOfSale
{
    public partial class ucGoodsReceiptList : MetroFramework.Controls.MetroUserControl
    {
        public ucGoodsReceiptList()
        {
            InitializeComponent();
            //Connect();
        }


        public int ID { get; set; }

        public DateTime Date { get; set; }

        public decimal PurchaseRate { get; set; }

        public decimal Quantity { get; set; }

        //[MaxLength(25)]
        public string Notes { get; set; }

        public int ProductID { get; set; }

        public int VendorID { get; set; }

        public bool Void { get; set; }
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
        private void ucGoodsReceipt_Load(object sender, EventArgs e)
        {
            using (Context context = new Context())
            {
                var x = context.GoodReceipts.ToList();
                foreach (var item in context.GoodReceipts.Include("Product").OrderByDescending(t => t.ID).ToList())
                {
                    var product = context.Products.FirstOrDefault(t => t.ID.Equals(item.ProductID));
                    string productName = product.ProductName;
                    string unitName = product.Unit.Name;
                    string VendorName = context.Vendors.FirstOrDefault(t => t.ID.Equals(item.VendorID)).VendorName;
                    


                   // metroGrid1.Rows.Add(item.ID, item.Product.ProductName, "Unit", item.PurchaseRate, item.Quantity, item.Notes, item.Date);
                   // id, pname, unit,rate, qty, vname, notes, vendorid

                    metroGrid1.Rows.Add(item.ID, item.Product.ProductName, unitName, item.PurchaseRate, item.Quantity, VendorName, item.Notes, item.Date);
                }
            }
            metroGrid1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            metroGrid1.AllowUserToAddRows = false;
            metroGrid1.AllowUserToDeleteRows = false;
            metroGrid1.ReadOnly = true;
            metroGrid1.RowHeadersVisible = false;
            metroGrid1.MultiSelect = false;
            metroGrid1.AutoGenerateColumns = false;
            metroGrid1.AllowUserToResizeRows = false;
        }


      

       

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (goodReceipt.Count == 0)
                MessageBox.Show("There is no record to Save");
            else
            {
                foreach (GoodReceipt item in goodReceipt.Where(t=>!t.Void))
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
            //try
            //{
            //    if (!isValid(txtVendorName, "Please Enter Vendor Name"))
            //        return;
            //    if (!isValid(txtVendorAddress, "Please Enter Vendor Address"))
            //        return;
            //    if (!isValid(txtMobile, "Please Enter Vendor Mobile Number"))
            //        return;



            //    else
            //    {
            //        using (Context context = new Context())
            //        {
            //            Vendor V = new Vendor();
            //            V.VendorName = txtVendorName.Text;
            //            V.Address = txtVendorAddress.Text;


            //            V.VendorMobile = txtMobile.Text;
            //            V.GSTNumber = txtGstNo.Text;
            //            V.Notes = txtNotes.Text;
            //            V.DealingPerson = txtDealingPersonName.Text;
            //            V.DealingPersonMobile = txtDealingPersonMobile.Text;

            //            if (pictureBox.Image != null)
            //                V.Image = ConvertImageToBinary(pictureBox.Image);

            //            if (btnSubmit.Text == "Save")
            //            {
            //                context.Vendors.Add(V);
            //                context.SaveChanges();
            //                MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                metroGrid1.Rows.Insert(0, V.ID, V.VendorName, V.Address, V.VendorMobile);


            //            }
            //            else
            //            {
            //                // Perform Updatation Here
            //                Vendor update = context.Vendors.FirstOrDefault(t => t.ID.Equals(vendorId));
            //                if (update != null)
            //                {
            //                    update.VendorName = V.VendorName;
            //                    update.Address = V.Address;

            //                    update.VendorMobile = V.VendorMobile;
            //                    update.GSTNumber = V.GSTNumber;
            //                    update.Notes = V.Notes;
            //                    update.DealingPerson= V.DealingPerson;
            //                    update.DealingPersonMobile = V.DealingPersonMobile;
            //                    update.Image = V.Image;



            //                    context.SaveChanges();
            //                    DataGridViewRow row = metroGrid1.SelectedRows[0];// metroGrid1.CurrentRow;
            //                    row.Cells[1].Value =V.VendorName;
            //                    row.Cells[2].Value = V.Address;
            //                    row.Cells[3].Value = V.VendorMobile;

            //                    btnSubmit.Text = "Save";
            //                    MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                }
            //            }
            //            ClearControl();
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }


        private void metroGrid1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //SN = (int)metroGrid1.CurrentRow.Cells[0].Value;
            //using (Context context = new Context())
            //{
            //    Vendor v = context.Vendors.FirstOrDefault(t => t.ID.Equals(vendorId));
            //    if (v != null)
            //    {
            //        txtVendorName.Text = v.VendorName;
            //        txtVendorAddress.Text = v.Address;
            //        txtMobile.Text = v.VendorMobile;
            //        txtGstNo.Text = v.GSTNumber;
            //        txtNotes.Text = v.Notes;
            //        txtDealingPersonName.Text = v.DealingPerson;
            //        txtDealingPersonMobile.Text = v.DealingPersonMobile;


            //        if (v.Image != null)
            //            pictureBox.Image = ConvertBytetoImage(v.Image);
            //        else
            //            pictureBox.Image = null;

            //        btnSubmit.Text = "Update";
            //    }
            //}
        }

        private void metroGrid1_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Delete)
            //{
            //    if (MetroFramework.MetroMessageBox.Show(this, "Are you sure want to delete this record?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question,MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            //    {
            //        using (Context context = new Context())
            //        {
            //            GoodReceipt item = goodReceipt.FirstOrDefault(t => t.SN.Equals(SN));
            //            if (item != null)
            //            {
            //                item.Void = true;
            //                metroGrid1.CurrentRow.DefaultCellStyle.BackColor = Color.Red;
            //                ClearControl();
            //            }
            //        }
            //    }
            //}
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

        private void txtMobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
       (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(txtVendorSearch.Text))
            //{
            //    using (Context context = new Context())
            //    {
            //        var vendorDetail = context.Vendors.FirstOrDefault(t => t.VendorName.StartsWith(txtVendorSearch.Text));
            //        if (vendorDetail != null)
            //        {
            //            vendorId = (int)vendorDetail.ID;
            //            txtVendorName.Text = vendorDetail.VendorName;
            //            txtVendorAddress.Text = vendorDetail.Address;
            //            txtMobile.Text = vendorDetail.VendorMobile;


            //            txtGstNo.Text = vendorDetail.GSTNumber;
            //            txtNotes.Text = vendorDetail.Notes;
            //            txtDealingPersonName.Text = vendorDetail.DealingPerson;
            //            txtDealingPersonMobile.Text = vendorDetail.DealingPersonMobile;



            //            if (vendorDetail.Image != null)
            //                pictureBox.Image = ConvertBytetoImage(vendorDetail.Image);
            //            else
            //                pictureBox.Image = null;

            //            try
            //            {
            //                foreach (DataGridViewRow row in metroGrid1.Rows)
            //                {
            //                    if (row.Cells[1].Value.ToString().Equals(vendorDetail.VendorName))
            //                    {
            //                        row.Selected = true;
            //                        break;
            //                    }
            //                }
            //            }
            //            catch (Exception exc)
            //            {
            //                MessageBox.Show(exc.Message);
            //            }

            //            //metroGrid1.FirstDisplayedScrollingRowIndex=
            //            btnSubmit.Text = "Update";

            //            txtVendorSearch.Text = string.Empty;
            //        }

            //        else
            //        {
            //            MessageBox.Show("Vendor Not Found!!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //            txtVendorSearch.BackColor = Color.Red;
            //            txtVendorSearch.Text = string.Empty;// VBet.Data.Extension.VBetColor.RedRow; // System.Drawing.Color.Red;
            //        }

            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Please Enter Vendor Name.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    txtVendorSearch.Focus();
            //}


        }

        private void txtVendorAddress_Click(object sender, EventArgs e)
        {

        }

        private void metroLabel2_Click(object sender, EventArgs e)
        {

        }

        private void metroComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void autoCompleteComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void autoCompleteComboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    if (autoCompleteComboBox1.Text != string.Empty)
            //    {


            //        if (autoCompleteComboBox1.SelectedValue != null)
            //        {
            //            e.Handled = true; SendKeys.Send("{TAB}");
            //            int pid = Convert.ToInt32(autoCompleteComboBox1.SelectedValue);
            //            using (Context context = new Context())
            //            {
            //                var product = context.Products.FirstOrDefault(t => t.ID.Equals(pid));
            //                if (product != null)
            //                {
            //                    txtUnit.Text = product.Unit.Name;
            //                    txtPurchaseRate.Text = product.PurchaseRate.ToString();
            //                    txtQuantity.Text = "1";
            //                    txtNotes.Text = "";

            //                }
            //            }
            //        }

            //        else
            //        {
            //            MessageBox.Show("This Product is not Available!!");
            //            autoCompleteComboBox1.SelectedIndex = -1;
            //            autoCompleteComboBox1.Focus();
            //        }
                   
            //       // string str=   autoCompleteComboBox1.Text;
                   
            //        //string s = autoCompleteComboBox1.SelectedValue.ToString();
            //      //  string ss = autoCompleteComboBox1.SelectedItem.ToString();
            //    }
            //}
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (e.KeyChar == 13)
            //{
            //    if (!string.IsNullOrEmpty(txtQuantity.Text))
            //    {
            //        e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
            //    }
            //}

            //if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && txtQuantity.Text.IndexOf('.') > -1))
            //    e.Handled = true;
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
