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
    public partial class SellerProductBind : Form
    {
        
        public SellerProductBind()
        {
            InitializeComponent();
        }

       
        protected override void OnLoad(EventArgs e)
        {
           
            
            LoadSeller();
            LoadProduct();
            cmbSeller.SelectedIndex = -1;
            //chkProductList.ClearSelected();
          
            
        }
      
        private void LoadSeller()
        {

            using (Context context = new Context())
            {
                List<KeyValuePair<int, string>> seller = context.Vendors.Where(t => !t.Void && t.IsSeller)
  .Select(o => new { o.ID, o.VendorName }) // only two fields
  .AsEnumerable() // to clients memory
  .Select(o => new KeyValuePair<int, string>(o.ID, o.VendorName))
  .ToList();
                //cmbCategory.DataSource = vendornew;
                //cmbCategory.DisplayMember = "Value";
                //cmbCategory.ValueMember = "Key";

                cmbSeller.DataSource = seller;
                cmbSeller.DisplayMember = "Value";
                cmbSeller.ValueMember = "Key";

            }
        }

        private void LoadProduct()
        {
          
            bool str=false;
            using (Context context = new Context())
            {
                foreach (Product item in context.Products.Where(t => !t.Void).OrderByDescending(t => t.ID))
                {
                    dataGridView1.Rows.Add(item.ID, str, item.ProductName);
                }

                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    int id = (int)dataGridView1.Rows[i].Cells[0].Value;
                    var col = context.Products.FirstOrDefault(t => !t.Void && t.ID == id);
                    string colourCode = col.Colour;
                    dataGridView1.Rows[i].Cells["ProductName"].Style.BackColor = ColorTranslator.FromHtml(colourCode); ;

                }
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cmbSeller.Text) || Convert.ToInt32(cmbSeller.SelectedValue) == 0)
                {
                    MessageBox.Show("Please Select Seller Name !! ");
                    cmbSeller.Focus();
                    return;
                }

            else
                {

                    using (Context context = new Context())
                    {
                        bool checkitem = true;
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (Convert.ToBoolean(row.Cells["CheckState"].Value) == true)
                            {
                                checkitem = false;
                            }
                        }
                        if (checkitem == true)
                        {
                            MessageBox.Show("Please Select Product Name !! ");

                            return;
                        }
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (Convert.ToBoolean(row.Cells["CheckState"].Value) == true)
                            {
                                int sellerID = Convert.ToInt32(cmbSeller.SelectedValue);

                                var seller = context.SellerProducts.FirstOrDefault(t => t.SellerID.Equals(sellerID));
                                if (seller != null)
                                {
                                    context.SellerProducts.RemoveRange(context.SellerProducts.Where(x => x.SellerID == seller.SellerID));
                                    context.SaveChanges();
                                }
                            }
                        }
                        
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (Convert.ToBoolean(row.Cells["CheckState"].Value)==true) 
                            {
                                
                                SellerProduct c = new SellerProduct();
                                c.SellerID = Convert.ToInt32(cmbSeller.SelectedValue);
                                c.ProductID = Convert.ToInt32(row.Cells["ID"].Value);
                                if (btnSubmit.Text == "Save")
                                {

                                    context.SellerProducts.Add(c);
                                    context.SaveChanges();
                                }
                            }
                            
                        }
                        MessageBox.Show("Save Successfully !! ");

                    }
            }
        
        }
       
        private void cmbSeller_SelectionChangeCommitted(object sender, EventArgs e)
        {
            using (Context context = new Context())
            {
                dataGridView1.Rows.Clear();
                LoadProduct();
                int productID = 0;
                int sellerID = Convert.ToInt32(cmbSeller.SelectedValue);

                var seller = context.SellerProducts.Where(t => t.SellerID.Equals(sellerID));
              
                foreach (var itemList in seller)
                {
                    productID = itemList.ProductID;
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        
                        int pid = Convert.ToInt32(row.Cells["ID"].Value); 
                        if (productID == pid)
                         row.Cells["CheckState"].Value = true;

                    }


                }




            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cmbSeller.Text) || Convert.ToInt32(cmbSeller.SelectedValue) == 0)
            {
                MessageBox.Show("Please Select Seller Name !! ");
                cmbSeller.Focus();
                return;
            }
            else
            {
                using (Context context = new Context())
                {
                   
                            int sellerID = Convert.ToInt32(cmbSeller.SelectedValue);

                            var seller = context.SellerProducts.FirstOrDefault(t => t.SellerID.Equals(sellerID));
                            if (seller != null)
                            {
                                context.SellerProducts.RemoveRange(context.SellerProducts.Where(x => x.SellerID == seller.SellerID));
                                context.SaveChanges();
                            }

                            cmbSeller.SelectedIndex = -1;
                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                row.Cells["CheckState"].Value = false;

                            }
                    
                }

            }
        }

       

        
    }
}
