using System;
using System.Collections.Generic;
using POSApplication.Report;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PointOfSale.Models;
using PointOfSale.DataContext;
using System.Data.Entity;
namespace POSApplication.FormReport
{
    public partial class DetailReport : Form
    {
        //  ProductTransaction transactioncollection = new ProductTransaction();
        List<PaymentCollection> list = new List<PaymentCollection>();
        List<DetailSummary> detail = new List<DetailSummary>();
        public DetailReport()
        {
            InitializeComponent();
            grdTransAmount.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            grdTransAmount.AllowUserToAddRows = false;
            grdTransAmount.AllowUserToDeleteRows = false;
            grdTransAmount.ReadOnly = true;
            grdTransAmount.RowHeadersVisible = false;
            grdTransAmount.MultiSelect = false;
            grdTransAmount.AutoGenerateColumns = false;
            //  metroGrid1.DefaultCellStyle.BackColor = VBet.Data.Extension.VBetColor.YellowRow;
            //   metroGrid1.AlternatingRowsDefaultCellStyle.BackColor = VBet.Data.Extension.VBetColor.PinkRow;
            grdTransAmount.AllowUserToResizeRows = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            grdTransAmount.Rows.Clear();
            if (dateTimePicker1.Value > dateTimePicker2.Value)
                MessageBox.Show("End Date Must be greater than Start Date");
            else
            {
                using (Context context = new Context())
                {

                    var transactionMaster = from item in context.TransactionMasters.Where(t => DbFunctions.TruncateTime(t.CreatedOn) >= dateTimePicker1.Value.Date && DbFunctions.TruncateTime(t.CreatedOn) <= dateTimePicker2.Value.Date && !t.Void).ToList()
                                            group item by new { item.PaymentMode, item.ID }
                                                into coll
                                                select new
                                                {
                                                    PaymentMode = coll.Key.PaymentMode,
                                                    TransactionID = coll.Key.ID,
                                                    trans = coll
                                                };
                    if (transactionMaster != null && transactionMaster.Count() > 0)
                    {
                        int i = 0;
                        decimal sum = 0;
                        foreach (var tran in transactionMaster)
                        {
                            foreach (var item in context.ProductTransactions.Where(t => t.TransactionMasterId.Equals(tran.TransactionID) && !t.Void).ToList())
                            {
                                grdTransAmount.Rows.Add(++i, tran.PaymentMode, item.AmountWithTax);
                                sum += item.AmountWithTax;
                                list.Add(new PaymentCollection
                                {
                                    Amount = item.AmountWithTax,
                                    PaymentMode = tran.PaymentMode
                                });
                            }
                        }

                        if (i > 0)
                        {
                            grdTransAmount.Rows.Add();
                            grdTransAmount.Rows[grdTransAmount.RowCount - 1].Cells[1].Value = "Total Amount";
                            grdTransAmount.Rows[grdTransAmount.RowCount - 1].Cells[2].Value = sum;
                            grdTransAmount.Rows[grdTransAmount.RowCount - 1].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                            grdTransAmount.Rows[grdTransAmount.RowCount - 1].Cells[1].Style.ForeColor = Color.Blue;
                        }
                    }

                 

                
                }
            }
        }

        private void btnPriview_Click(object sender, System.EventArgs e)
        {
            using (Context context = new Context())
            {
              //  list;

                try
                {
                //    detail = (from tMaster in context.TransactionMasters
                //              join pTransaction in context.ProductTransactions
                //              on tMaster.ID equals pTransaction.TransactionMasterId
                //              where DbFunctions.TruncateTime(tMaster.CreatedOn) >= dateTimePicker1.Value.Date
                //              && DbFunctions.TruncateTime(tMaster.CreatedOn) <= dateTimePicker2.Value.Date
                //   && !tMaster.Void && !pTransaction.Void
                //              //  group pTransaction by pTransaction.CounterName

                //              select new DetailSummary
                //              {
                //                  CounterName = pTransaction.CounterName,
                //                  ProductName = context.Products.FirstOrDefault(t => t.ID.Equals(pTransaction.ProductID)).ProductName,
                //                  Quantity = pTransaction.Quantity,
                //                  Amount = pTransaction.Quantity * pTransaction.SaleRate
                //              }).ToList();


                    detail = (from tMaster in context.TransactionMasters
                              join pTransaction in context.ProductTransactions
                              on tMaster.ID equals pTransaction.TransactionMasterId
                              where DbFunctions.TruncateTime(tMaster.CreatedOn) >= dateTimePicker1.Value.Date
                              && DbFunctions.TruncateTime(tMaster.CreatedOn) <= dateTimePicker2.Value.Date
                   && !tMaster.Void && !pTransaction.Void
                              group pTransaction by new { pTransaction.CounterName, pTransaction.ProductID }
                                  into final
                                  select new DetailSummary
                                  {
                                      CounterName = final.Key.CounterName,
                                      ProductName = context.Products.FirstOrDefault(t => t.ID.Equals(final.Key.ProductID)).ProductName,
                                      Quantity = final.Sum(t=>t.Quantity),
                                      Amount = final.Sum(t=>t.Quantity * t.SaleRate),
                                  }).ToList();

                    decimal totalAmount = detail.Sum(t => t.Amount);
                    foreach (var item in detail)
                    {
                        item.PercentageAmount = (item.Amount * 100) / totalAmount;
                    }
                 

                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                POSApplication.Report.rptDetailSummery report = new Report.rptDetailSummery(detail);
                POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                report.ShowPreviewDialog();
               // report.Print();
            }
        }

        private void grdTransAmount_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1 && e.RowIndex < list.Count)
            {
                string PaymentMode = grdTransAmount.Rows[e.RowIndex].Cells[1].Value.ToString();
                PointOfSale.Report.IndividualPayment ind = new PointOfSale.Report.IndividualPayment(PaymentMode, dateTimePicker1.Value, dateTimePicker2.Value);
                ind.Show();
            }
        }
    }
}
