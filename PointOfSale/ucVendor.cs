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
    public partial class ucVendor : MetroFramework.Controls.MetroUserControl
    {
        public ucVendor()
        {
            InitializeComponent();
         
            //Connect();
        }

        int vendorId = 0;
        private void ucVendor_Load(object sender, EventArgs e)
        {
           
            txtVendorName.Focus();

            LoadGrid();
            metroGrid1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            metroGrid1.AllowUserToAddRows = false;
            metroGrid1.AllowUserToDeleteRows = false;
            metroGrid1.ReadOnly = true;
            metroGrid1.RowHeadersVisible = false;
            metroGrid1.MultiSelect = false;
            metroGrid1.AutoGenerateColumns = false;

            metroGrid1.AllowUserToResizeRows = false;
        }
      

        private void LoadGrid()
        {
            using (Context context = new Context())
            {
                foreach (Vendor item in context.Vendors.Where(t => !t.Void).OrderByDescending(t => t.ID))
                {
                    metroGrid1.Rows.Add(item.ID,metroGrid1.Rows.Count, item.VendorName, item.Address, item.VendorMobile);
                }
                //ClearControl();
            }
        }

        void ClearControl()
        {
            txtVendorName.Text = string.Empty;
            txtVendorAddress.Text = string.Empty;
            txtMobile.Text = string.Empty;
            txtNotes.Text = string.Empty;
            txtGstNo.Text = string.Empty;
            txtDealingPersonName.Text = string.Empty;
            txtDealingPersonMobile.Text = string.Empty;
            metroGrid1.ClearSelection();
            pictureBox.Image = null;
            vendorId = 0;
            IsSeller.Checked = false;
            btnSubmit.Text = "Save";
            txtVendorName.Focus();
        }

        private bool isValid(MetroFramework.Controls.MetroTextBox textbox, string message, bool checkMobile = false)
        {
            if (!string.IsNullOrEmpty(textbox.Text))
            {
                if (checkMobile)
                {
                    if (textbox.Text.Length == 10) return true;
                    else
                    {
                        MessageBox.Show("Please Enter 10 digit Mobile Number");
                        textbox.Focus();
                        return false;
                    }
                }
                else return true;
            }
            else
            {
                MessageBox.Show(message);
                textbox.Focus();
                return false;
            }
        }

        byte[] ConvertImageToBinary(Image img)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                Bitmap bm = new Bitmap(img);
                bm.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
                // img.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                //  return ms.ToArray();
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isValid(txtVendorName, "Please Enter Vendor Name"))
                    return;
                if (!isValid(txtVendorAddress, "Please Enter Vendor Address"))
                    return;
                if (!isValid(txtMobile, "Please Enter Vendor Mobile Number", true))
                    return;

                else
                {
                    using (Context context = new Context())
                    {
                        Vendor V = new Vendor();
                        V.VendorName = txtVendorName.Text;
                        V.Address = txtVendorAddress.Text;


                        V.VendorMobile = txtMobile.Text;
                        V.GSTNumber = txtGstNo.Text;
                        V.Notes = txtNotes.Text;
                        V.DealingPerson = txtDealingPersonName.Text;
                        V.DealingPersonMobile = txtDealingPersonMobile.Text;
                        if (IsSeller.Checked == true)
                            V.IsSeller = true;
                        else
                            V.IsSeller = false;

                        V.DateTime = DateTime.Now; 
                        if (pictureBox.Image != null)
                            V.Image = ConvertImageToBinary(pictureBox.Image);

                        if (btnSubmit.Text == "Save")
                        {
                            context.Vendors.Add(V);
                            context.SaveChanges();
                            MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            metroGrid1.Rows.Insert(0, V.ID, V.VendorName, V.Address, V.VendorMobile);


                        }
                        else
                        {
                            // Perform Updatation Here
                            Vendor update = context.Vendors.FirstOrDefault(t => t.ID.Equals(vendorId));
                            if (update != null)
                            {
                                update.VendorName = V.VendorName;
                                update.Address = V.Address;
                               
                                update.VendorMobile = V.VendorMobile;
                                update.GSTNumber = V.GSTNumber;
                                update.Notes = V.Notes;
                                update.DealingPerson= V.DealingPerson;
                                update.DealingPersonMobile = V.DealingPersonMobile;
                                if (IsSeller.Checked == true)
                                    update.IsSeller = true;
                                else
                                    update.IsSeller = false;

                                update.Image = V.Image;
                               


                                context.SaveChanges();
                                DataGridViewRow row = metroGrid1.SelectedRows[0];// metroGrid1.CurrentRow;
                                row.Cells[1].Value =V.VendorName;
                                row.Cells[2].Value = V.Address;
                                row.Cells[3].Value = V.VendorMobile;
                               
                                //btnSubmit.Text = "Save";
                                MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        ClearControl();
                    }
                }
            }
           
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
              //  MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
           
        }

        //private void txtMandatory_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (e.KeyChar == 13)
        //    {
        //        if (!string.IsNullOrEmpty((sender as MetroFramework.Controls.MetroTextBox).Text))
        //        {
        //            e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
        //        }
        //    }
        //}
        //private void txt_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (e.KeyChar == 13)
        //    {
        //        if (!string.IsNullOrEmpty(txtGstNo.Text))
        //        {
        //            e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
        //        }
        //    }

        //    if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && txtGstNo.Text.IndexOf('.') > -1))
        //        e.Handled = true;
        //}
        private void metroGrid1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            vendorId = (int)metroGrid1.CurrentRow.Cells[0].Value;
            using (Context context = new Context())
            {
                Vendor v = context.Vendors.FirstOrDefault(t => t.ID.Equals(vendorId));
                if (v != null)
                {
                    txtVendorName.Text = v.VendorName;
                    txtVendorAddress.Text = v.Address;
                    txtMobile.Text = v.VendorMobile;
                    txtGstNo.Text = v.GSTNumber;
                    txtNotes.Text = v.Notes;
                    txtDealingPersonName.Text = v.DealingPerson;
                    txtDealingPersonMobile.Text=v.DealingPersonMobile;
                    if (v.IsSeller == true)
                        IsSeller.Checked = true;
                    else
                        IsSeller.Checked = false;
                    if (v.Image != null)
                            pictureBox.Image = ConvertBytetoImage(v.Image);
                        else
                            pictureBox.Image = null;

                    btnSubmit.Text = "Update";
                }
            }
        }

        private void metroGrid1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (MetroFramework.MetroMessageBox.Show(this, "Are you sure want to delete this record?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (Context context = new Context())
                    {
                        Vendor v = context.Vendors.FirstOrDefault(t => t.ID.Equals(vendorId));
                        if (v != null)
                        {
                            v.Void = true;
                            context.SaveChanges();
                            metroGrid1.Rows.Remove(metroGrid1.CurrentRow);
                            ClearControl();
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
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "JPEG|*.jpg", ValidateNames = true, Multiselect = false })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                    pictureBox.Image = Image.FromFile(ofd.FileName);
            }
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
            if (!string.IsNullOrEmpty(txtVendorSearch.Text))
            {
                using (Context context = new Context())
                {
                    var vendorDetail = context.Vendors.FirstOrDefault(t => t.VendorName.StartsWith(txtVendorSearch.Text) && !t.Void);
                    if (vendorDetail != null)
                    {
                        vendorId = (int)vendorDetail.ID;
                        txtVendorName.Text = vendorDetail.VendorName;
                        txtVendorAddress.Text = vendorDetail.Address;
                        txtMobile.Text = vendorDetail.VendorMobile;

                        
                        txtGstNo.Text = vendorDetail.GSTNumber;
                        txtNotes.Text = vendorDetail.Notes;
                        txtDealingPersonName.Text = vendorDetail.DealingPerson;
                        txtDealingPersonMobile.Text = vendorDetail.DealingPersonMobile;
                       
                        

                        if (vendorDetail.Image != null)
                            pictureBox.Image = ConvertBytetoImage(vendorDetail.Image);
                        else
                            pictureBox.Image = null;

                        try
                        {
                            foreach (DataGridViewRow row in metroGrid1.Rows)
                            {
                                if (row.Cells[1].Value.ToString().Equals(vendorDetail.VendorName))
                                {
                                    row.Selected = true;
                                    break;
                                }
                            }
                        }
                        catch (Exception exc)
                        {
                            MessageBox.Show(exc.Message);
                        }

                        //metroGrid1.FirstDisplayedScrollingRowIndex=
                        btnSubmit.Text = "Update";

                        txtVendorSearch.Text = string.Empty;
                    }

                    else
                    {
                        MessageBox.Show("Vendor Not Found!!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtVendorSearch.BackColor = Color.Red;
                        txtVendorSearch.Text = string.Empty;// VBet.Data.Extension.VBetColor.RedRow; // System.Drawing.Color.Red;
                    }

                }
            }
            else
            {
                MessageBox.Show("Please Enter Vendor Name.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtVendorSearch.Focus();
            }


        }
        private Image ConvertBytetoImage(byte[] photo)
        {
            Image newImage;
            using (MemoryStream ms = new MemoryStream(photo, 0, photo.Length))
            {
                ms.Write(photo, 0, photo.Length);
                newImage = Image.FromStream(ms, true);
            }
            return newImage;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControl();
        }

        private void txtVendorName_Click(object sender, EventArgs e)
        {

        }

        private void metroLabel2_Click(object sender, EventArgs e)
        {

        }

        private void metroLabel4_Click(object sender, EventArgs e)
        {

        }

        private void metroButton2_Click(object sender, EventArgs e)
        {

        }

        private void txtVendorSearch_Click(object sender, EventArgs e)
        {

        }

    }
}
