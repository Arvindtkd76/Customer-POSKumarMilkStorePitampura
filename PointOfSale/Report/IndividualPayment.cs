using PointOfSale.DataContext;
using POSApplication.Report;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PointOfSale.Report
{
    public partial class IndividualPayment : Form
    {
        List<IndividualPaymentModel> list = new List<IndividualPaymentModel>();
        public IndividualPayment(string paymentMode, DateTime fromDate, DateTime endDate)
        {
            InitializeComponent();

            dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoGenerateColumns = false;
            //  metroGrid1.DefaultCellStyle.BackColor = VBet.Data.Extension.VBetColor.YellowRow;
            //   metroGrid1.AlternatingRowsDefaultCellStyle.BackColor = VBet.Data.Extension.VBetColor.PinkRow;
            dataGridView1.AllowUserToResizeRows = false;


            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text ="All record of "  + paymentMode + " Mode between " + fromDate.Date + "To"  + endDate.Date;

            using (Context context = new Context())
            {
               // var p = context.ProductTransactions.Where(t => t.PaymentMode == paymentMode && DbFunctions.TruncateTime(t.CreatedOn) >= fromDate.Date && DbFunctions.TruncateTime(t.CreatedOn) <= endDate.Date).ToList();
                var transMaster = context.TransactionMasters.Where(t =>t.PaymentMode.Equals(paymentMode) && DbFunctions.TruncateTime(t.CreatedOn) >= fromDate.Date && DbFunctions.TruncateTime(t.CreatedOn) <= endDate.Date).ToList();
                foreach (var tt in transMaster.ToList())
                {
                    foreach (var item in context.ProductTransactions.Where(t=>t.TransactionMasterId.Equals(tt.ID) && !t.Void).ToList())
                    {
                        list.Add(new IndividualPaymentModel
                        {
                            SL = (list.Count + 1).ToString(),
                            ProductName = item.Product.ProductName,
                            Quantity = item.Quantity,
                            SaleRate = item.SaleRate,
                            Amount = item.AmountWithTax,
                        });
                    }

                    lblTotal.Text = list.Sum(t => t.Amount).ToString();
                }
               

                    //list.Add(new IndividualPaymentModel
                    //{
                    //    ProductName = "Total Amount",
                    //    Amount= p.Sum(t=>t.Amount)
                    //});
                    //grdTransAmount.Rows[p.Count()].Cells[1].Value = "Total Amount";
                    //grdTransAmount.Rows[p.Count()].Cells[4].Value = p.Sum(t => t.Amount);
                    //grdTransAmount.Rows[p.Count()].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    //grdTransAmount.Rows[p.Count()].Cells[1].Style.ForeColor = Color.Blue;
              
            }
            bindingSource1.DataSource = list;
           
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            rptIndividualPayment r = new rptIndividualPayment(list);
            SinglePageHelper.GenerateSinglePageReport(r);
            r.ShowPreview();
          //  r.Print();
        }

    }

    public class IndividualPaymentModel
    {
        public string SL { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }
        public decimal SaleRate { get; set; }
    }
}
