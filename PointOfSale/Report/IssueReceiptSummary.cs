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
    public partial class IssueReceiptSummary : Form
    {
        List<ReceiptReport> detailGroupby = new List<ReceiptReport>();
        List<IssueReport> detailNewGroupby = new List<IssueReport>();
      
        public IssueReceiptSummary()
        {
            InitializeComponent();
        }

        private void btnPriview_Click(object sender, System.EventArgs e)
        {
            if (dateTimePicker1.Value > dateTimePicker2.Value)
                MessageBox.Show("End Date Must be greater than Start Date");
            else
            {
                using (Context context = new Context())
                {

                    int sn = 1;
                    var item = (from t in context.GoodReceipts.Include(t => t.Vendor).Include(t => t.Product).ToList()
                                where !t.Void && t.Vendor.IsSeller && t.Date >= dateTimePicker1.Value.Date && t.Date <= dateTimePicker2.Value.Date
                                group t by new { t.Vendor.VendorName, t.Product.ProductName, t.PurchaseRate, t.VendorID } into tt
                                select new { tt.Key.VendorName, tt.Key.ProductName, Quantity = tt.Sum(t => t.Quantity), tt.Key.PurchaseRate, tt.Key.VendorID }).ToList().OrderByDescending(t => t.VendorName);



                    detailNewGroupby = new List<IssueReport>();
                    foreach (var tt in item)
                    {


                        detailNewGroupby.Add(new IssueReport
                        {

                            VendorSellerName = tt.VendorName,
                            ProductName = tt.ProductName,
                            Quantity = tt.Quantity,
                            Rate = tt.PurchaseRate,

                            SL = sn++

                        });


                    }

                    POSApplication.Report.rptIssueSummaryGroupBy report = new Report.rptIssueSummaryGroupBy(detailNewGroupby);
                    POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                    report.ShowPreviewDialog();
                }
            }
        }

        private void btnsubmit_Click(object sender, System.EventArgs e)
        {
            grdReceiptAmount.Rows.Clear();
            grdIssueAmount.Rows.Clear();
            if (dateTimePicker1.Value > dateTimePicker2.Value)
                MessageBox.Show("End Date Must be greater than Start Date");
            else
            {
                using (Context context = new Context())
                {

                    int sn = 1;
                    int snNew = 1;

                    decimal receipttotalQty = 0;
                    decimal receipttotalAmount = 0;
                    //foreach (GoodReceipt trans in context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit).Where(t => !t.Void && !t.Vendor.IsSeller && DbFunctions.TruncateTime(t.Date) >= dateTimePicker1.Value.Date && DbFunctions.TruncateTime(t.Date) <= dateTimePicker2.Value.Date))
                    //{

                    //    grdReceiptAmount.Rows.Add(sn++,trans.Vendor.VendorName, trans.Product.ProductName, trans.Quantity, trans.PurchaseRate, trans.Quantity*trans.PurchaseRate);
                    //    receipttotalQty += trans.Quantity;
                    //    receipttotalAmount += trans.Quantity * trans.PurchaseRate;
                    //}
                    //grdReceiptAmount.Rows.Add("", "", "Total", receipttotalQty, "", receipttotalAmount);
                    var item = (from t in context.GoodReceipts.Include(t => t.Vendor).Include(t => t.Product).ToList()
                                where !t.Void && !t.Vendor.IsSeller && t.Date >= dateTimePicker1.Value.Date && t.Date <= dateTimePicker2.Value.Date
                                group t by new { t.Vendor.VendorName, t.Product.ProductName, t.PurchaseRate,t.VendorID } into tt
                                select new { tt.Key.VendorName, tt.Key.ProductName, Quantity = tt.Sum(t => t.Quantity), tt.Key.PurchaseRate,tt.Key.VendorID }).ToList().OrderByDescending(t=>t.VendorName);
                   
                    foreach (var ttt in item)
                    {
                        grdReceiptAmount.Rows.Add(ttt.VendorID,sn++, ttt.VendorName, ttt.ProductName, ttt.Quantity, ttt.PurchaseRate, ttt.Quantity * ttt.PurchaseRate);
                        receipttotalQty += ttt.Quantity;
                        receipttotalAmount += ttt.Quantity * ttt.PurchaseRate;
                    }
                   if (receipttotalQty>0)
                    grdReceiptAmount.Rows.Add("","", "", "Total", receipttotalQty, "", receipttotalAmount);




                    decimal issuetotalQty = 0;
                    decimal issuetotalAmount = 0;
                    //foreach (GoodReceipt trans in context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit).Where(t => !t.Void && t.Vendor.IsSeller && DbFunctions.TruncateTime(t.Date) >= dateTimePicker1.Value.Date && DbFunctions.TruncateTime(t.Date) <= dateTimePicker2.Value.Date))
                    //{

                    //    grdIssueAmount.Rows.Add(snNew++, trans.Vendor.VendorName, trans.Product.ProductName, trans.Quantity, trans.PurchaseRate, trans.Quantity * trans.PurchaseRate);
                    //    issuetotalQty += trans.Quantity;
                    //    issuetotalAmount += trans.Quantity * trans.PurchaseRate;
                    //}
                    //grdIssueAmount.Rows.Add("", "", "Total", issuetotalQty, "", issuetotalAmount);

                    var itemNew = (from t in context.GoodReceipts.Include(t => t.Vendor).Include(t => t.Product).ToList()
                                where !t.Void && t.Vendor.IsSeller && t.Date >= dateTimePicker1.Value.Date && t.Date <= dateTimePicker2.Value.Date
                                group t by new { t.Vendor.VendorName, t.Product.ProductName, t.PurchaseRate, t.VendorID } into tt
                                select new { tt.Key.VendorName, tt.Key.ProductName, Quantity = tt.Sum(t => t.Quantity), tt.Key.PurchaseRate, tt.Key.VendorID }).ToList().OrderByDescending(t => t.VendorName);

                    foreach (var tttt in itemNew)
                    {
                        grdIssueAmount.Rows.Add(tttt.VendorID, snNew++, tttt.VendorName, tttt.ProductName, tttt.Quantity, tttt.PurchaseRate, tttt.Quantity * tttt.PurchaseRate);
                        issuetotalQty += tttt.Quantity;
                        issuetotalAmount += tttt.Quantity * tttt.PurchaseRate;
                    }
                    if(issuetotalQty>0)
                    grdIssueAmount.Rows.Add("", "", "", "Total", issuetotalQty, "", issuetotalAmount);

                }
            }
           
        }

        private void btnReceiptPriview_Click(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value > dateTimePicker2.Value)
                MessageBox.Show("End Date Must be greater than Start Date");
            else
            {
                using (Context context = new Context())
                {

                    int sn = 1;
                    var item = (from t in context.GoodReceipts.Include(t => t.Vendor).Include(t => t.Product).ToList()
                                where !t.Void && !t.Vendor.IsSeller && t.Date >= dateTimePicker1.Value.Date && t.Date <= dateTimePicker2.Value.Date
                                group t by new { t.Vendor.VendorName, t.Product.ProductName, t.PurchaseRate, t.VendorID } into tt
                                select new { tt.Key.VendorName, tt.Key.ProductName, Quantity = tt.Sum(t => t.Quantity), tt.Key.PurchaseRate, tt.Key.VendorID }).ToList().OrderByDescending(t => t.VendorName);



                    detailGroupby = new List<ReceiptReport>();
                    foreach (var tt in item)
                    {


                        detailGroupby.Add(new ReceiptReport
                        {

                            VendorSellerName = tt.VendorName,
                            ProductName = tt.ProductName,
                            Quantity = tt.Quantity,
                            Rate = tt.PurchaseRate,

                            SL = sn++

                        });


                    }

                    POSApplication.Report.rptReceiptSummaryGroupBy report = new Report.rptReceiptSummaryGroupBy(detailGroupby);
                    POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                    report.ShowPreviewDialog();
                }
            }
        }

        private void grdReceiptAmount_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1 && !string.IsNullOrEmpty(grdReceiptAmount.CurrentRow.Cells[0].Value.ToString())) 
            {
                //string PaymentMode = grdTransAmount.Rows[e.RowIndex].Cells[1].Value.ToString();
                //PointOfSale.Report.IndividualPayment ind = new PointOfSale.Report.IndividualPayment(PaymentMode, dateTimePicker1.Value, dateTimePicker2.Value);
                //ind.Show();
              

                POSApplication.FormReport.ReceiptSummaryVendorWise t = new POSApplication.FormReport.ReceiptSummaryVendorWise(Convert.ToInt32(grdReceiptAmount.CurrentRow.Cells[0].Value), Convert.ToString(grdReceiptAmount.CurrentRow.Cells[2].Value), dateTimePicker1.Value.Date, dateTimePicker2.Value.Date);
                t.ShowDialog();

            }
        }

      

        private void grdIssueAmount_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1 && !string.IsNullOrEmpty(grdIssueAmount.CurrentRow.Cells[0].Value.ToString()))
            {
                POSApplication.FormReport.IssueSummarySellerWise t = new POSApplication.FormReport.IssueSummarySellerWise(Convert.ToInt32(grdIssueAmount.CurrentRow.Cells[0].Value), Convert.ToString(grdIssueAmount.CurrentRow.Cells[2].Value), dateTimePicker1.Value.Date, dateTimePicker2.Value.Date);
                t.ShowDialog();

            }
        }

      
    

       
    }
}
