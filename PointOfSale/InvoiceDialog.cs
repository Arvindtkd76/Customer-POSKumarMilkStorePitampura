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
    public partial class InvoiceDialog : MetroFramework.Forms.MetroForm
    {
        public int invoiceNumber { get; set; }
       
        public InvoiceDialog()
        {
            InitializeComponent();
        
            metroGrid1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            metroGrid1.AllowUserToAddRows = false;
            metroGrid1.AllowUserToDeleteRows = false;
            metroGrid1.ReadOnly = true;
            metroGrid1.RowHeadersVisible = false;
            metroGrid1.MultiSelect = false;
            metroGrid1.AutoGenerateColumns = false;
            metroGrid1.AllowUserToResizeRows = false;
        }

        protected override void OnShown(EventArgs e)
        {
            LoadGrid();
            base.OnShown(e);
        }

        private void LoadGrid()
        {
            try
            {
                using (Context context = new Context())
                {
                    var invoice = context.GoodReceipts.Where(t => !t.Void && t.Vendor.IsSeller && DbFunctions.TruncateTime(t.Date) == DateTime.Today).GroupBy(t =>t.VendorID).Select(t => t.Key).ToList();
                    //var invoice = context.TransactionMasters.Where(t => !t.Void).OrderByDescending(t=>t.ID).Select(t => t.ID);
                  
                    foreach (var item in invoice)
                    {
                        var vender = context.Vendors.FirstOrDefault(t => t.ID.Equals(item));
                        metroGrid1.Rows.Add(item.ToString(), vender.VendorName);
                    }
                    if(invoice.Count()>0)
                        metroGrid1.Rows[0].Selected = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }

        private void Form_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = System.Windows.Forms.DialogResult.Cancel;
                this.Close();
            }
        }

        private void metroGrid1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DialogResult = System.Windows.Forms.DialogResult.OK;
                if(metroGrid1.RowCount>0)
                 invoiceNumber= Convert.ToInt32(metroGrid1.CurrentRow.Cells[0].Value);
                e.Handled = true;
                this.Close();
            }
        }

        private void metroGrid1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                DialogResult = System.Windows.Forms.DialogResult.OK;
                if (metroGrid1.RowCount > 0)
                    invoiceNumber = Convert.ToInt32(metroGrid1.CurrentRow.Cells[0].Value);
                this.Close();
            }
        }


    }
}
