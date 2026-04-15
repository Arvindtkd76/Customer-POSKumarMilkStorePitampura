using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PointOfSale.DataContext;
namespace PointOfSale
{
    public partial class InvoiceDialogNew : MetroFramework.Forms.MetroForm
    {
        public int invoiceNumber { get; set; }
        int CardNo ;
        public InvoiceDialogNew()
        {
           
            InitializeComponent();
        
            //metroGrid1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            //metroGrid1.AllowUserToAddRows = false;
            //metroGrid1.AllowUserToDeleteRows = false;
            //metroGrid1.ReadOnly = true;
            //metroGrid1.RowHeadersVisible = false;
            //metroGrid1.MultiSelect = false;
            //metroGrid1.AutoGenerateColumns = false;
            //metroGrid1.AllowUserToResizeRows = false;
            //CardNo = NoCard;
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
                    var invoice = context.SmartCardTransactions.Where(t => !t.Void).OrderByDescending(t => t.ID).Select(t => new { t.ID,t.Amount,t.Datetime });

                    //foreach (var item in invoice)
                    //{
                    //    metroGrid1.Rows.Add(item.ID,item.Amount,item.Datetime);
                    //}
                    //if (invoice.Count() > 0)
                    //    metroGrid1.Rows[0].Selected = true;
                    metroGrid1.DataSource = invoice.ToList();
                    //metroGrid1.Columns[0].Width = 100;
                    //metroGrid1.Columns[1].Width = 100;
                    //metroGrid1.Columns[2].Width = 150;   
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
                if (metroGrid1.RowCount > 0)
                    invoiceNumber = Convert.ToInt32(metroGrid1.CurrentRow.Cells[0].Value);
                e.Handled = true;
                this.Close();
            }
            //if (e.KeyCode == Keys.Delete)
            //{
            //    if (MetroFramework.MetroMessageBox.Show(this, "Are you sure want to delete this record?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            //    {
            //        using (Context context = new Context())
            //        { 
            //       var customerDetail = context.Customers.FirstOrDefault(t => t.ID.Equals(CardNo));
            //        if (customerDetail != null)
            //        {
            //            int id = Convert.ToInt32(metroGrid1.CurrentRow.Cells[0].Value);
            //            var smartCardTransaction = context.SmartCardTransactions.FirstOrDefault(t => t.ID.Equals(id));
            //            if (smartCardTransaction != null)
            //            {
                           
            //                smartCardTransaction.Void = true;
            //                customerDetail.CB = customerDetail.CB - smartCardTransaction.Amount;
            //                context.SaveChanges();
            //                metroGrid1.Rows.Remove(metroGrid1.CurrentRow);
            //                MessageBox.Show("Delete Successfully!!!");
            //            }
            //        }
            //        }
            //    }
            //}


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
