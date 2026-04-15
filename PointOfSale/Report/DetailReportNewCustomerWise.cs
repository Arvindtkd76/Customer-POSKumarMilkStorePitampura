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
    public partial class DetailReportNewCustomerWise : Form
    {
        //  ProductTransaction transactioncollection = new ProductTransaction();
        List<PaymentCollection> list = new List<PaymentCollection>();
        List<DetailSummary> detail = new List<DetailSummary>();
        List<DetailSummaryCustomerWiseNew> detailcustomer = new List<DetailSummaryCustomerWiseNew>();
        DateTime startDate;
        DateTime endDate;
        int CustID;
        string CustName;
        decimal TotalAmount;
        public DetailReportNewCustomerWise(int IDCUST, string nameCust, DateTime dateStart, DateTime dateend,decimal Amount)
        {
            InitializeComponent();
            grdTransAmountDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            grdTransAmountDetail.AllowUserToAddRows = false;
            grdTransAmountDetail.AllowUserToDeleteRows = false;
            grdTransAmountDetail.ReadOnly = true;
            grdTransAmountDetail.RowHeadersVisible = false;
            grdTransAmountDetail.MultiSelect = false;
            grdTransAmountDetail.AutoGenerateColumns = false;
            //  metroGrid1.DefaultCellStyle.BackColor = VBet.Data.Extension.VBetColor.YellowRow;
            //   metroGrid1.AlternatingRowsDefaultCellStyle.BackColor = VBet.Data.Extension.VBetColor.PinkRow;
            grdTransAmountDetail.AllowUserToResizeRows = false;
            startDate = dateStart;
            endDate = dateend;
            CustID = IDCUST;
            CustName = nameCust;
            TotalAmount = Amount;
        }
        protected override void OnShown(EventArgs e)
        {
            grdTransAmountDetail.Rows.Clear();
            if (startDate > endDate)
                MessageBox.Show("End Date Must be greater than Start Date");
            else
            {
                using (Context context = new Context())
                {
                    groupBox2.Text = CustName +"="+ TotalAmount ;
                    int sn = 1;
                    int index = 0;
                    decimal creditAmount = 0;
                    decimal debitAmount = 0;
                    foreach (SmartCardTransaction trans in context.SmartCardTransactions.Where(t => !t.Void && t.CustomerID == CustID && DbFunctions.TruncateTime(t.Datetime) >= startDate && DbFunctions.TruncateTime(t.Datetime) <= endDate))
                    {
                        if (trans.IsCredit == true)
                        {
                            grdTransAmountDetail.Rows.Add(trans.ID, sn++, trans.Datetime, trans.Amount, trans.Remark, "Debit");
                            grdTransAmountDetail.Rows[index].DefaultCellStyle.BackColor = Color.LightBlue;
                            debitAmount += trans.Amount;
                        }
                        else
                        {
                            grdTransAmountDetail.Rows.Add(trans.ID, sn++, trans.Datetime, trans.Amount, trans.Remark, "Credit");
                            grdTransAmountDetail.Rows[index].DefaultCellStyle.BackColor = Color.LightSalmon;
                            creditAmount += trans.Amount;
                        }
                        index += 1;
                    }
                    grdTransAmountDetail.Rows.Add("", "", "", "Due Amount="+creditAmount,"" , "");
                    grdTransAmountDetail.Rows.Add("", "", "", "Paid Amount="+debitAmount,"" , "");
                    grdTransAmountDetail.Rows.Add("", "", "", "Outstanding Amount="+(creditAmount - debitAmount),"" , "");
                }
            }
        }
        
        private void button2_Click(object sender, EventArgs e)
        {
           
                using (Context context = new Context())
                {

                    //grdTransAmount.Rows.Clear();
                    //int sn = 1;
                    //foreach (Customer cust in context.Customers.Where(t=>t.ID!=1 && !t.Void &&  DbFunctions.TruncateTime(t.DateTime) >= dateTimePicker1.Value.Date && DbFunctions.TruncateTime(t.DateTime) <= dateTimePicker2.Value.Date))
                    //{
                    //    grdTransAmount.Rows.Add(cust.ID, sn++, cust.CustomerName, cust.CB < 0? cust.CB *-1 : cust.CB);
                    //}
                }
        
        }

        private void btnPriview_Click(object sender, System.EventArgs e)
        {
            using (Context context = new Context())
            {
            //  //  list;

                try
                {
            //    //    detail = (from tMaster in context.TransactionMasters
            //    //              join pTransaction in context.ProductTransactions
            //    //              on tMaster.ID equals pTransaction.TransactionMasterId
            //    //              where DbFunctions.TruncateTime(tMaster.CreatedOn) >= dateTimePicker1.Value.Date
            //    //              && DbFunctions.TruncateTime(tMaster.CreatedOn) <= dateTimePicker2.Value.Date
            //    //   && !tMaster.Void && !pTransaction.Void
            //    //              //  group pTransaction by pTransaction.CounterName

            //    //              select new DetailSummary
            //    //              {
            //    //                  CounterName = pTransaction.CounterName,
            //    //                  ProductName = context.Products.FirstOrDefault(t => t.ID.Equals(pTransaction.ProductID)).ProductName,
            //    //                  Quantity = pTransaction.Quantity,
            //    //                  Amount = pTransaction.Quantity * pTransaction.SaleRate
            //    //              }).ToList();


            //       // detail = (from tMaster in context.TransactionMasters
            //       //           join pTransaction in context.ProductTransactions
            //       //           on tMaster.ID equals pTransaction.TransactionMasterId
            //       //           where DbFunctions.TruncateTime(tMaster.CreatedOn) >= dateTimePicker1.Value.Date
            //       //           && DbFunctions.TruncateTime(tMaster.CreatedOn) <= dateTimePicker2.Value.Date
            //       //&& !tMaster.Void && !pTransaction.Void
            //       //           group pTransaction by new { pTransaction.CounterName, pTransaction.ProductID }
            //       //               into final
            //       //               select new DetailSummary
            //       //               {
            //       //                   CounterName = final.Key.CounterName,
            //       //                   ProductName = context.Products.FirstOrDefault(t => t.ID.Equals(final.Key.ProductID)).ProductName,
            //       //                   Quantity = final.Sum(t=>t.Quantity),
            //       //                   Amount = final.Sum(t=>t.Quantity * t.SaleRate),
            //       //               }).ToList();

            //       // decimal totalAmount = detail.Sum(t => t.Amount);
            //       // foreach (var item in detail)
            //       // {
            //       //     item.PercentageAmount = (item.Amount * 100) / totalAmount;
            //       // }
                    int sn = 1;
                    detailcustomer = new List<DetailSummaryCustomerWiseNew>();
                    foreach (SmartCardTransaction trans in context.SmartCardTransactions.Where(t => !t.Void && t.CustomerID == CustID && DbFunctions.TruncateTime(t.Datetime) >= startDate && DbFunctions.TruncateTime(t.Datetime) <= endDate))
                    {

                        //grdTransAmountDetail.Rows.Add(trans.ID, sn++, trans.Datetime, trans.Amount, trans.Remark);
                        detailcustomer.Add(new DetailSummaryCustomerWiseNew
                        {
                            date = trans.Datetime,
                            Remark=trans.Remark,
                            TransType=trans.IsCredit==true?"Debit":"Credit",
                          
                            SL = sn++,
                            Amount = trans.Amount
                        });

                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                POSApplication.Report.rptDetailSummeryCustomerWiseNew report = new Report.rptDetailSummeryCustomerWiseNew(detailcustomer, groupBox2.Text);
                POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
               report.ShowPreviewDialog();
            //   // report.Print();
            }
        }

        private void grdTransAmount_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex > -1 && e.RowIndex < list.Count)
            //{
            //    string PaymentMode = grdTransAmount.Rows[e.RowIndex].Cells[1].Value.ToString();
            //    PointOfSale.Report.IndividualPayment ind = new PointOfSale.Report.IndividualPayment(PaymentMode, dateTimePicker1.Value, dateTimePicker2.Value);
            //    ind.Show();
            //}
        }
    }
}
