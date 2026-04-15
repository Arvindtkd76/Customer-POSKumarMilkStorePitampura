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
    public partial class DetailReportNew : Form
    {
        //  ProductTransaction transactioncollection = new ProductTransaction();
        List<PaymentCollection> list = new List<PaymentCollection>();
        List<DetailSummary> detail = new List<DetailSummary>();
        List<DetailSummaryNew> detailnew = new List<DetailSummaryNew>();
        DateTime startDate;
        DateTime endDate;
       
        public DetailReportNew()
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

                    grdTransAmount.Rows.Clear();
                    int sn = 1;
                    decimal dueAmount = 0;
                    decimal paidAmount = 0;
                    var item = (from t in context.SmartCardTransactions.Include(t => t.Customer).ToList()
                                where (!t.Void && t.Datetime >= dateTimePicker1.Value.Date && t.Datetime < dateTimePicker2.Value.AddDays(1))
                                group t by new { t.Customer.CustomerName, t.Customer.ID } into tt
                                select new { tt.Key.CustomerName, tt.Key.ID, Amount = tt.Where(t => !t.IsCredit).Sum(t => t.Amount) - tt.Where(t => t.IsCredit).Sum(t => t.Amount) }).ToList().OrderByDescending(t => t.CustomerName);
                    foreach (var ttt in item)
                    {
                        if (ttt.Amount > 0)
                            dueAmount += ttt.Amount;
                        else
                            paidAmount += ttt.Amount;

                        grdTransAmount.Rows.Add(ttt.ID, sn++, ttt.CustomerName, ttt.Amount, ttt.Amount>0?"Due Amount":"Paid Amount");

                    }
                    grdTransAmount.Rows.Add("", "", "", "Total Due Amount=" + dueAmount, "");
                    grdTransAmount.Rows.Add("", "", "", "Total Paid Amount=" + paidAmount, "");
                    decimal  finalAmount=dueAmount-(paidAmount*-1);
                    string final;
                    if (finalAmount>0)
                        final="Final Due Amount="+finalAmount;
                    else
                          final="Final Paid Amount="+finalAmount;
                    grdTransAmount.Rows.Add("", "", "", final, "");

                    //foreach (SmartCardTransaction trans in context.SmartCardTransactions.Include(t => t.Customer).Where(t => DbFunctions.TruncateTime(t.Datetime) >= dateTimePicker1.Value.Date && DbFunctions.TruncateTime(t.Datetime) <= dateTimePicker2.Value.Date))
                    ////foreach (Customer cust in context.Customers.Where(t=>t.ID!=1 && !t.Void &&  DbFunctions.TruncateTime(t.DateTime) >= dateTimePicker1.Value.Date && DbFunctions.TruncateTime(t.DateTime) <= dateTimePicker2.Value.Date))
                    //{
                    //    if (trans.IsCredit == true)
                    //        debitAmount += trans.Amount;
                    //    else
                    //        creditAmount += trans.Amount;

                    //    grdTransAmount.Rows.Add(trans.Customer.ID, sn++, trans.Customer.CustomerName, creditAmount - debitAmount);
                    //}
                    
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


                   // detail = (from tMaster in context.TransactionMasters
                   //           join pTransaction in context.ProductTransactions
                   //           on tMaster.ID equals pTransaction.TransactionMasterId
                   //           where DbFunctions.TruncateTime(tMaster.CreatedOn) >= dateTimePicker1.Value.Date
                   //           && DbFunctions.TruncateTime(tMaster.CreatedOn) <= dateTimePicker2.Value.Date
                   //&& !tMaster.Void && !pTransaction.Void
                   //           group pTransaction by new { pTransaction.CounterName, pTransaction.ProductID }
                   //               into final
                   //               select new DetailSummary
                   //               {
                   //                   CounterName = final.Key.CounterName,
                   //                   ProductName = context.Products.FirstOrDefault(t => t.ID.Equals(final.Key.ProductID)).ProductName,
                   //                   Quantity = final.Sum(t=>t.Quantity),
                   //                   Amount = final.Sum(t=>t.Quantity * t.SaleRate),
                   //               }).ToList();

                   // decimal totalAmount = detail.Sum(t => t.Amount);
                   // foreach (var item in detail)
                   // {
                   //     item.PercentageAmount = (item.Amount * 100) / totalAmount;
                   // }
                    if (dateTimePicker1.Value > dateTimePicker2.Value)
                        MessageBox.Show("End Date Must be greater than Start Date");
                    else
                    {

                        int sn = 1;

                        var item = (from t in context.SmartCardTransactions.Include(t => t.Customer).ToList()
                                    where (!t.Void && t.Datetime >= dateTimePicker1.Value.Date && t.Datetime < dateTimePicker2.Value.AddDays(1))
                                    group t by new { t.Customer.CustomerName, t.Customer.ID } into tt
                                    select new { tt.Key.CustomerName, tt.Key.ID, Amount = tt.Where(t => !t.IsCredit).Sum(t => t.Amount) - tt.Where(t => t.IsCredit).Sum(t => t.Amount) }).ToList().OrderByDescending(t => t.CustomerName);
                        
                        detailnew = new List<DetailSummaryNew>();
                        foreach (var ttt in item)
                        {

                            //grdTransAmount.Rows.Add(ttt.ID, sn++, ttt.CustomerName, ttt.CB);
                                detailnew.Add(new DetailSummaryNew
                                {
                                    CustomerName = ttt.CustomerName,
                                    AmountType=ttt.Amount>0?"Due":"Paid",
                                    SL=sn++,
                                    Amount = ttt.Amount
                                });
                         }

                        


                            //int sn = 1;
                            
                            //foreach (Customer cust in context.Customers.Where(t => t.ID != 1 && !t.Void && DbFunctions.TruncateTime(t.DateTime) >= dateTimePicker1.Value.Date && DbFunctions.TruncateTime(t.DateTime) <= dateTimePicker2.Value.Date))
                            //{
                            //    //grdTransAmount.Rows.Add(cust.ID, sn++, cust.CustomerName, cust.CB);
                            //    detailnew.Add(new DetailSummaryNew
                            //    {
                            //        CustomerName = cust.CustomerName,
                            //        SL=sn++,
                            //        Amount = cust.CB
                            //    });
                            //}
                           
                        
                    }
                 

                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                POSApplication.Report.rptDetailSummeryNew report = new Report.rptDetailSummeryNew(detailnew);
                //POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                report.ShowPreviewDialog();
               // report.Print();
            }
        }

        private void grdTransAmount_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1 && !string.IsNullOrEmpty(grdTransAmount.CurrentRow.Cells[0].Value.ToString()))
            {
                POSApplication.FormReport.DetailReportNewCustomerWise t = new POSApplication.FormReport.DetailReportNewCustomerWise(Convert.ToInt32(grdTransAmount.CurrentRow.Cells[0].Value), Convert.ToString(grdTransAmount.CurrentRow.Cells[2].Value), dateTimePicker1.Value.Date, dateTimePicker2.Value.Date, Convert.ToDecimal(grdTransAmount.CurrentRow.Cells[3].Value));
                t.ShowDialog();
            }
        }
    }
}
