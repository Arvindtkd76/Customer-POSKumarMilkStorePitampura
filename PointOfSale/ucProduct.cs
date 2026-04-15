using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MetroFramework.Controls;
using PointOfSale.Models;
using System.IO;
using PointOfSale.DataContext;
using PointOfSale.Extension;
using System.Diagnostics;

namespace PointOfSale
{
    public partial class ucProduct : MetroFramework.Controls.MetroUserControl
    {
        // EntityState objState = new EntityState();
        int productId = 0;
        public ucProduct()
        {
            InitializeComponent();
            LoadCategory();
            LoadCounter();
            LoadUnit();

        }

        protected override void OnLoad(EventArgs e)
        {
            txtProductName.Focus();
            base.OnLoad(e);
        }

        private void LoadCategory()
        {
            using (Context context = new Context())
            {
                cmbCategory.DataSource = context.Categories.OrderByDescending(t => t.ID).ToList();
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "ID";
            }
        }

        private void LoadCounter()
        {
            using (Context context = new Context())
            {
                cmbCounter.DataSource = context.Counters.OrderByDescending(t => t.ID).ToList();
                cmbCounter.DisplayMember = "Name";
                cmbCounter.ValueMember = "ID";
            }
        }

        private void LoadUnit()
        {
            using (Context context = new Context())
            {
                cmbUnit.DataSource = context.Units.OrderByDescending(t => t.ID).ToList();
                cmbUnit.DisplayMember = "Name";
                cmbUnit.ValueMember = "ID";
            }
        }

        private void metroLink1_Click(object sender, EventArgs e)
        {

            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "JPEG|*.jpg", ValidateNames = true, Multiselect = false })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox.Image = Image.FromFile(ofd.FileName);
                    //  Product obj = productBindingSource.Current as Product;
                    //if(obj!= null)
                    //    obj.Image  = ofd.FileName;
                }
            }


        }

        private string ColorCode(System.Drawing.Color color)
        {
            return "#" + color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");
        }

        private byte[] ConvertFileToByte(string path)
        {
            byte[] data = null;
            FileInfo fInfo = new FileInfo(path);
            long numBytes = fInfo.Length;
            FileStream fStream = new FileStream(path, FileMode.Open, FileAccess.Read);
            BinaryReader br = new BinaryReader(fStream);
            data = br.ReadBytes((int)numBytes);
            return data;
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
        private void save()
        {
            byte[] b = ConvertFileToByte(this.pictureBox.ImageLocation);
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

        private void Fetch(byte[] image)
        {
            this.pictureBox.Image = ConvertBytetoImage(image);
        }

        private void ucProduct_Load(object sender, EventArgs e)
        {
            LoadGrid();
            cmbCategory.SelectedIndex = -1;
            cmbCounter.SelectedIndex = -1;
            cmbUnit.SelectedIndex = -1;
            metroGrid1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            metroGrid1.AllowUserToAddRows = false;
            metroGrid1.AllowUserToDeleteRows = false;
            metroGrid1.ReadOnly = true;
            metroGrid1.RowHeadersVisible = false;
            metroGrid1.MultiSelect = false;
            metroGrid1.AutoGenerateColumns = false;
            //  metroGrid1.DefaultCellStyle.BackColor = VBet.Data.Extension.VBetColor.YellowRow;
            //   metroGrid1.AlternatingRowsDefaultCellStyle.BackColor = VBet.Data.Extension.VBetColor.PinkRow;
            metroGrid1.AllowUserToResizeRows = false;
            //panel.Enabled = false;


            int counter = 0;

            foreach (TaxMaster tax in GlobalData.TaxValues.Where(t => t.IsTaxApplied))
            {
                counter++;
                if (counter == 1)
                {
                    metroCheckBox1.Text = tax.TaxName + " (" + tax.TaxValue + "%)";
                    metroCheckBox1.Tag = tax.ID;
                }
                else if (counter == 2)
                {
                    metroCheckBox2.Text = tax.TaxName + " (" + tax.TaxValue + "%)";
                    metroCheckBox2.Tag = tax.ID;
                }
                else if (counter == 3)
                {
                    metroCheckBox3.Text = tax.TaxName + " (" + tax.TaxValue + "%)";
                    metroCheckBox3.Tag = tax.ID;
                }
                else if (counter == 4)
                {
                    metroCheckBox4.Text = tax.TaxName + " (" + tax.TaxValue + "%)";
                    metroCheckBox4.Tag = tax.ID;
                }
                else
                {
                    metroCheckBox5.Text = tax.TaxName + " (" + tax.TaxValue + "%)";
                    metroCheckBox5.Tag = tax.ID;
                }

                //flowLayoutPanel1.Controls.OfType<MetroCheckBox>().First(t => t.Name == string.Format("metroCheckBox{0}", counter)).Text = tax.TaxName + " (" + tax.TaxValue + "%)";
                //flowLayoutPanel1.Controls.OfType<MetroCheckBox>().First(t => t.Name == string.Format("metroCheckBox{0}", counter)).Tag = tax.ID;
            }
            while ((++counter) <= 5)
            {
                if (counter == 1)
                {
                    metroCheckBox1.Visible = false;
                    layoutControlItem18.Visible = false;

                }
                else if (counter == 2)
                {
                    metroCheckBox2.Visible = false;
                    layoutControlItem19.Visible = false;

                }
                else if (counter == 3)
                {
                    metroCheckBox3.Visible = false;
                    layoutControlItem20.Visible = false;

                }
                else if (counter == 4)
                {
                    metroCheckBox4.Visible = false;
                    layoutControlItem21.Visible = false;

                }
                else
                {
                    metroCheckBox5.Visible = false;
                    layoutControlItem22.Visible = false;

                }
                //flowLayoutPanel1.Controls.OfType<MetroCheckBox>().First(t => t.Name == string.Format("metroCheckBox{0}", counter)).Visible = false;
                
            }

        }

        private void LoadGrid()
        {
            using (Context context = new Context())
            {
                
                foreach (Product item in context.Products.Where(t => !t.Void).OrderBy(t => t.OrderValue))
                {
                    //string col = item.Colour;
                    //metroGrid1.DefaultCellStyle.BackColor = ColorTranslator.FromHtml(item.Colour);
                    metroGrid1.Rows.Add(item.ID,item.ProductName, item.SaleRate, item.IsFastMovingItem,item.OrderValue);
                   
                }

                for (int i = 0; i < metroGrid1.Rows.Count - 1; i++)
                {
                    int id=(int)metroGrid1.Rows[i].Cells[0].Value;
                    var col = context.Products.FirstOrDefault(t => !t.Void && t.ID == id);
                    string colourCode = col.Colour;
                    metroGrid1.Rows[i].Cells["ProductName"].Style.BackColor = ColorTranslator.FromHtml(colourCode); ;
                
                }


            }
        }

        void ClearControl()
        {
            txtProductName.Text = string.Empty;
            cmbCategory.SelectedIndex = -1;
            cmbCounter.SelectedIndex = -1;
            cmbUnit.SelectedIndex = -1;
            pictureBox.Image = null;
            txtSaleRate.Text = string.Empty;
            txtPurchaseRate.Text = string.Empty;
            chkFastMovingItem.Checked = false;
            metroGrid1.ClearSelection();
            cmbSubCategory.DataSource = null;
            txtCaretValue.Text = string.Empty;
            productId = 0;
            metroCheckBox1.Checked = false;
            metroCheckBox2.Checked = false;
            metroCheckBox3.Checked = false;
            metroCheckBox4.Checked = false;
            metroCheckBox5.Checked = false;
            clrColor.SelectedColor = ColorTranslator.FromHtml("#FFFFFF");
            txtOrderBy.Text = string.Empty;
            //foreach (var item in flowLayoutPanel1.Controls.OfType<MetroCheckBox>().Where(t => t.Visible))
            //{
            //    item.Checked = false;
            //}

            txtProductName.Focus();
        }

        private void metroButton1_Click(object sender, EventArgs e)
        {
            SaveRecord();
        }

        private void SaveRecord()
        {
            try
            {
                if (string.IsNullOrEmpty(txtProductName.Text))
                {
                    MessageBox.Show("Please Etner Product Name !!");
                    txtProductName.Focus();
                    return;
                }
               
                else if (cmbCategory.SelectedValue == null)
                {
                    MessageBox.Show("Please Select Category First !!");
                    cmbCategory.Focus();
                    return;
                }

                else if (cmbCategory.SelectedValue == null)
                {
                    MessageBox.Show("Please Select Counter First !! ");
                    cmbCounter.Focus();
                    return;
                }
                else if (cmbUnit.SelectedValue == null)
                {
                    MessageBox.Show("Please Select Unit First !! ");
                    cmbUnit.Focus();
                    return;
                }

                else if (string.IsNullOrEmpty(txtSaleRate.Text))
                {
                    MessageBox.Show("Please Enter Sale Rate !! ");
                    txtSaleRate.Focus();
                    return;
                }

                else if (txtSaleRate.Text == "0")
                {
                    MessageBox.Show("Please Enter Sale Rate Is Greater then Zero !!");
                    txtSaleRate.Focus();
                    return;
                }
               
                else if (string.IsNullOrEmpty(txtPurchaseRate.Text))
                {
                    MessageBox.Show("Please Enter Purchase Rate !! ");
                    txtPurchaseRate.Focus();
                    return;
                }
                else if (txtPurchaseRate.Text == "0")
                {
                    MessageBox.Show("Please Enter Purchase Rate Is Greater then Zero !!");
                    txtPurchaseRate.Focus();
                    return;
                }


                else
                {
                    string taxID = null;
                    if (metroCheckBox1.Checked == true)
                        taxID += metroCheckBox1.Tag.ToString() + ",";
                    else if (metroCheckBox2.Checked == true)
                        taxID += metroCheckBox2.Tag.ToString() + ",";
                    else if (metroCheckBox3.Checked == true)
                        taxID += metroCheckBox3.Tag.ToString() + ",";
                    else if (metroCheckBox4.Checked == true)
                        taxID += metroCheckBox4.Tag.ToString() + ",";
                    else if (metroCheckBox5.Checked == true)
                        taxID += metroCheckBox5.Tag.ToString() + ",";
                    //foreach (MetroCheckBox checkBox in flowLayoutPanel1.Controls.OfType<MetroCheckBox>().Where(t => t.Visible && t.Checked))
                    //{
                    //    taxID += checkBox.Tag.ToString() + ",";
                    //}
                    if (!string.IsNullOrEmpty(taxID))
                        taxID = taxID.Remove(taxID.LastIndexOf(','));


                    using (Context context = new Context())
                    {
                       

                        Product p = new Product();
                        p.ProductName = txtProductName.Text;
                        p.CategoryId = (int)cmbCategory.SelectedValue;
                        if (cmbCounter.SelectedValue != null)
                        p.CounterId = (int)cmbCounter.SelectedValue;
                        p.UnitId = (int)cmbUnit.SelectedValue;
                        if (cmbSubCategory.SelectedValue != null)
                            p.SubCategoryId = (int)cmbSubCategory.SelectedValue;

                       
                           

                        p.SaleRate = Convert.ToDecimal(txtSaleRate.Text);
                        p.PurchaseRate = Convert.ToDecimal(txtPurchaseRate.Text);

                        p.TaxID = taxID;
                        p.IsFastMovingItem = chkFastMovingItem.Checked;
                        if (!string.IsNullOrEmpty(txtCaretValue.Text))
                            p.CaretValue = Convert.ToInt32(txtCaretValue.Text);
                        if (pictureBox.Image != null)
                            p.Image = ConvertImageToBinary(pictureBox.Image);


                        p.Colour = ColorCode(clrColor.SelectedColor);
                        if (!string.IsNullOrEmpty(txtOrderBy.Text))
                        p.OrderValue = Convert.ToInt32(txtOrderBy.Text);

                        if (btnSubmit.Text == "Save( Ctrl + S)")
                        {
                            p.DateTime = DateTime.Now;
                            context.Products.Add(p);
                            context.SaveChanges();
                            MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            metroGrid1.Rows.Insert(0, p.ID, p.ProductName, p.SaleRate, p.IsFastMovingItem,p.OrderValue);
                        }
                        else
                        {
                            // Perform Updatation Here
                            Product update = context.Products.FirstOrDefault(t => t.ID.Equals(productId));
                            if (update != null)
                            {
                                update.ProductName = p.ProductName;
                                update.SaleRate = p.SaleRate;
                                update.PurchaseRate = p.PurchaseRate;
                                update.IsFastMovingItem = p.IsFastMovingItem;
                                update.CategoryId = p.CategoryId;
                                update.SubCategoryId = p.SubCategoryId;
                                update.CounterId = p.CounterId;
                                update.UnitId = p.UnitId;
                                update.Image = p.Image;
                                update.TaxID = taxID;
                                update.CaretValue = p.CaretValue;
                                update.Colour = p.Colour;
                                update.OrderValue = p.OrderValue;
                                context.SaveChanges();
                                DataGridViewRow row = metroGrid1.CurrentRow;
                                row.Cells[1].Value = p.ProductName;
                                row.Cells[2].Value = p.SaleRate;
                                row.Cells[3].Value = p.IsFastMovingItem;
                                row.Cells[4].Value = p.OrderValue;
                                btnSubmit.Text = "Save( Ctrl + S)";
                                MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                        }
                        ClearControl();
                        for (int i = 0; i < metroGrid1.Rows.Count - 1; i++)
                        {
                            int id = (int)metroGrid1.Rows[i].Cells[0].Value;
                            var col = context.Products.FirstOrDefault(t => !t.Void && t.ID == id);
                            string colourCode = col.Colour;
                            metroGrid1.Rows[i].Cells["ProductName"].Style.BackColor = ColorTranslator.FromHtml(colourCode); ;

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        void Edit()
        {
            // objState = EntityState.Changed;
            //panel.Enabled =true;
            txtProductName.Focus();
        }

        //void Delete()
        //{
        //    if(MetroFramework.MetroMessageBox.Show(this, "Are you sure want to delete this record?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        //    {
        //        objState = EntityState.Deleted;
        //        try{
        //            Product  obj = productBindingSource.Current as Product;
        //            if(obj != null)
        //            {
        //                productBindingSource.RemoveCurrent();
        //                //panel enabled = false;
        //                ClearInput();
        //                objState= EntityState.Unchanged;  
        //            }
        //        }
        //        catch(Exception ex){
        //             MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }
        //}

        //void cancel()
        //{
        //    //panel enabled =false;
        //    productBindingSource.ResetBindings(false);
        //    ClearInput();
        //}

        //void add()
        //{
        //    objState = EntityState.Added;
        //    pictureBox.Image = null;
        //    productBindingSource.Add(new Product());
        //    productBindingSource.MoveLast();
        //    txtProductName.Focus();
        //    //panel enabled =true;
        //}

        private void btnCategory_Click(object sender, EventArgs e)
        {
            using (AddCategoryDialog dialog = new AddCategoryDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    using (Context context = new Context())
                    {
                        LoadCategory();
                    }
                }

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ClearControl();
            btnSubmit.Text = "Save( Ctrl + S)";
            
        }

        private void metroGrid1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            productId = (int)metroGrid1.CurrentRow.Cells[0].Value;
            using (Context context = new Context())
            {

                //foreach (MetroCheckBox item in flowLayoutPanel1.Controls.OfType<MetroCheckBox>().Where(t => t.Visible))
                //{
                //    item.Checked = false;
                //}
                Product p = context.Products.FirstOrDefault(t => t.ID.Equals(productId));
                if (p != null)
                {
                    txtSaleRate.Text = p.SaleRate.ToString();
                    txtPurchaseRate.Text = p.PurchaseRate.ToString();
                    txtProductName.Text = p.ProductName;

                    cmbCategory.SelectedValue = p.CategoryId;
                    if (p.CounterId!=null)
                    cmbCounter.SelectedValue = p.CounterId;
                    cmbUnit.SelectedValue = p.UnitId;

                    string col = p.Colour;
                    clrColor.SelectedColor = ColorTranslator.FromHtml(col);

                    BindSubCategory(Convert.ToInt32(cmbCategory.SelectedValue));
                    cmbSubCategory.SelectedValue= p.SubCategoryId;
                    txtCaretValue.Text = p.CaretValue.ToString();
                    if (p.Image != null)
                        pictureBox.Image = ConvertBytetoImage(p.Image);
                    else
                        pictureBox.Image = null;
                    chkFastMovingItem.Checked = p.IsFastMovingItem;
                    txtOrderBy.Text = p.OrderValue.ToString();
                    string taxId = p.TaxID;
                    string[] taxAllId;
                    if (!string.IsNullOrEmpty(taxId))
                    {
                        taxAllId = taxId.Split(',');
                        if (taxAllId.Contains(metroCheckBox1.Tag.ToString()))
                            metroCheckBox1.Checked = true;
                        else if (taxAllId.Contains(metroCheckBox2.Tag.ToString()))
                            metroCheckBox2.Checked = true;
                        else if (taxAllId.Contains(metroCheckBox3.Tag.ToString()))
                            metroCheckBox3.Checked = true;
                        else if (taxAllId.Contains(metroCheckBox4.Tag.ToString()))
                            metroCheckBox4.Checked = true;
                        else
                            metroCheckBox5.Checked = true;
                        //foreach (MetroCheckBox item in flowLayoutPanel1.Controls.OfType<MetroCheckBox>().Where(t => t.Visible))
                        //{
                        //    if (taxAllId.Contains(item.Tag.ToString()))
                        //    {
                        //        item.Checked = true;
                        //    }
                        //}
                    }
                    btnSubmit.Text = "Update";
                }
            }

        }

        private void txtProductName_Click(object sender, EventArgs e)
        {

        }

        private void btnNewSave_Click(object sender, EventArgs e)
        {
            if (productId != 0)
            {
                if (string.IsNullOrEmpty(txtProductName.Text))
                {
                    MessageBox.Show("Please Etner Product Name !!");
                    txtProductName.Focus();
                    return;
                }
                else if (cmbCategory.SelectedValue == null)
                {
                    MessageBox.Show("Please Select Category First !!");
                    cmbCategory.Focus();
                    return;
                }

                else if (cmbCategory.SelectedValue == null)
                {
                    MessageBox.Show("Please Select Counter First !!");
                    cmbCounter.Focus();
                    return;
                }
                else if (cmbUnit.SelectedValue == null)
                {
                    MessageBox.Show("Please Select Unit First !1");
                    cmbUnit.Focus();
                    return;
                }

                else if (string.IsNullOrEmpty(txtSaleRate.Text))
                {
                    MessageBox.Show("Please Enter Sale Rate !!");
                    txtSaleRate.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(txtPurchaseRate.Text))
                {
                    MessageBox.Show("Please Enter Purchase Rate !!");
                    txtPurchaseRate.Focus();
                    return;
                }
                else
                {
                    string taxID = null;
                    if (metroCheckBox1.Checked == true)
                        taxID += metroCheckBox1.Tag.ToString() + ",";
                    else if (metroCheckBox2.Checked == true)
                        taxID += metroCheckBox2.Tag.ToString() + ",";
                    else if (metroCheckBox3.Checked == true)
                        taxID += metroCheckBox3.Tag.ToString() + ",";
                    else if (metroCheckBox4.Checked == true)
                        taxID += metroCheckBox4.Tag.ToString() + ",";
                    else if (metroCheckBox5.Checked == true)
                        taxID += metroCheckBox5.Tag.ToString() + ",";
                    //foreach (MetroCheckBox checkBox in flowLayoutPanel1.Controls.OfType<MetroCheckBox>().Where(t => t.Visible && t.Checked))
                    //{
                    //    taxID += checkBox.Tag.ToString() + ",";
                    //}
                    if (!string.IsNullOrEmpty(taxID))
                        taxID = taxID.Remove(taxID.LastIndexOf(','));


                    using (Context context = new Context())
                    {
                        Product p = new Product();
                        p.ProductName = txtProductName.Text;
                        p.CategoryId = (int)cmbCategory.SelectedValue;
                        if (cmbSubCategory.SelectedValue != null)
                        p.SubCategoryId = (int)cmbSubCategory.SelectedValue;
                        if (cmbCounter.SelectedValue != null)
                        p.CounterId = (int)cmbCounter.SelectedValue;

                        p.UnitId = (int)cmbUnit.SelectedValue;
                        p.SaleRate = Convert.ToDecimal(txtSaleRate.Text);
                        p.PurchaseRate = Convert.ToDecimal(txtPurchaseRate.Text);
                        p.DateTime = DateTime.Now;
                        if (!string.IsNullOrEmpty(txtCaretValue.Text))
                        p.CaretValue = Convert.ToInt32(txtCaretValue.Text);
                        p.TaxID = taxID;
                        p.IsFastMovingItem = chkFastMovingItem.Checked;
                        if (pictureBox.Image != null)
                            p.Image = ConvertImageToBinary(pictureBox.Image);

                        p.Colour = ColorCode(clrColor.SelectedColor);

                        if (!string.IsNullOrEmpty(txtOrderBy.Text))
                            p.OrderValue = Convert.ToInt32(txtOrderBy.Text);

                        context.Products.Add(p);
                        context.SaveChanges();
                        MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        metroGrid1.Rows.Insert(0, p.ID, p.ProductName, p.SaleRate, p.IsFastMovingItem,p.OrderValue);
                    }
                }
            }
            ClearControl();
            using (Context context = new Context())
            {
                for (int i = 0; i < metroGrid1.Rows.Count - 1; i++)
                {
                    int id = (int)metroGrid1.Rows[i].Cells[0].Value;
                    var col = context.Products.FirstOrDefault(t => !t.Void && t.ID == id);
                    string colourCode = col.Colour;
                    metroGrid1.Rows[i].Cells["ProductName"].Style.BackColor = ColorTranslator.FromHtml(colourCode); ;

                }
            }
            btnSubmit.Text = "Save( Ctrl + S)";
            productId = 0;
        }

        private void metroGrid1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (MetroFramework.MetroMessageBox.Show(this, "Are you sure want to delete this record?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (Context context = new Context())
                    {
                        Product p = context.Products.FirstOrDefault(t => t.ID.Equals(productId));
                        if (p != null)
                        {

                            //  context.Products.Remove(p);
                            p.Void = true;
                            context.SaveChanges();
                            metroGrid1.Rows.Remove(metroGrid1.CurrentRow);
                            ClearControl();
                        }
                    }
                }
            }
        }

        private void btnCounter_Click(object sender, EventArgs e)
        {
            using (AddCounterDialog dialog = new AddCounterDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    using (Context context = new Context())
                    {
                        LoadCounter();
                    }
                }

            }
        }

        private void btnUnit_Click(object sender, EventArgs e)
        {
            using (AddUnitDialog dialog = new AddUnitDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    using (Context context = new Context())
                    {
                        LoadUnit();
                    }
                }

            }
        }

        private void txtProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtProductName.Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }
        }

        private void cmb_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbCategory.Text != string.Empty)
                {
                    { e.Handled = true; SendKeys.Send("{TAB}"); }
                }
            }
        }

        private void txtSaleRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtSaleRate.Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }

            if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && txtSaleRate.Text.IndexOf('.') > -1))
                e.Handled = true;
        }

        private void cmb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.KeyChar = e.KeyChar.ToString().ToUpper()[0];
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                SaveRecord();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void metroLabel6_Click(object sender, EventArgs e)
        {

        }

        private void cmbCounter_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void metroComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void cmbCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedValue != null)
            {
                BindSubCategory((int)cmbCategory.SelectedValue);
            }
        }


        private void BindSubCategory(int value)
        {
            using (Context context = new Context())
            {
                cmbSubCategory.DataSource = null;
                cmbSubCategory.DataSource = context.SubCategories.Where(t => t.CategoryId.Equals(value)).OrderByDescending(t => t.ID).ToList();
                cmbSubCategory.DisplayMember = "Name";
                cmbSubCategory.ValueMember = "ID";
            }
        }

        private void btnSubCategoryNew_Click(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedValue != null)
            {
                using (AddSubCategoryDialog dialog = new AddSubCategoryDialog(Convert.ToInt32(cmbCategory.SelectedValue), cmbCategory.Text))
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        using (Context context = new Context())
                        {
                            BindSubCategory(Convert.ToInt32(cmbCategory.SelectedValue));
                        }
                    }

                }
            }
            else
                MessageBox.Show("Please select Category First");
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

        private void txtCaretValue_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtCaretValue.Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }

            //if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && txtSaleRate.Text.IndexOf('.') > -1))
            //    e.Handled = true;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
       (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtProductName_Click_1(object sender, EventArgs e)
        {
            //Process process = Process.Start(new ProcessStartInfo(
            //((Environment.GetFolderPath(Environment.SpecialFolder.System) + @"\osk.exe"))));
            //Process.Start(Application.StartupPath + "\\osk.exe");

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (Context context = new Context())
            {
                var result = context.Products.Where(t => t.ProductName.Contains(txtSearch.Text)).OrderBy(t => t.OrderValue).Select(t => new { t.ID, t.ProductName, t.SaleRate, t.IsFastMovingItem, t.Void,t.Colour,t.OrderValue }).ToList();   // New changes
                metroGrid1.Rows.Clear();
               
                foreach (var item in result)
                {
                    if (!item.Void)
                    {

                        metroGrid1.Rows.Add(item.ID, item.ProductName, item.SaleRate, item.IsFastMovingItem,item.OrderValue);
                    }
                }

                for (int i = 0; i < metroGrid1.Rows.Count - 1; i++)
                {
                    int id = (int)metroGrid1.Rows[i].Cells[0].Value;
                    var col = context.Products.FirstOrDefault(t => !t.Void && t.ID == id);
                    string colourCode = col.Colour;
                    metroGrid1.Rows[i].Cells["ProductName"].Style.BackColor = ColorTranslator.FromHtml(colourCode); ;

                }
                metroGrid1.ClearSelection();
            }
        }

      

      


    }
}
