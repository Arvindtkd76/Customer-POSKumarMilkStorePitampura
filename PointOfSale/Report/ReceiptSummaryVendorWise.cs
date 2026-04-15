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
    public partial class ReceiptSummaryVendorWise : Form
    {
        List<ReceiptReportVendorWise> detailVendorby = new List<ReceiptReportVendorWise>();
       
        DateTime startDate;
        DateTime endDate;
        int VenderID;
        string VenderName;
       
        public ReceiptSummaryVendorWise(int IDVendor, string nameVendor, DateTime dateStart, DateTime dateend)
        {
            InitializeComponent();
            grdTransAmountDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            grdTransAmountDetail.AllowUserToAddRows = false;
            grdTransAmountDetail.AllowUserToDeleteRows = false;
            grdTransAmountDetail.ReadOnly = true;
            grdTransAmountDetail.RowHeadersVisible = false;
            grdTransAmountDetail.MultiSelect = false;
            grdTransAmountDetail.AutoGenerateColumns = false;
        
            grdTransAmountDetail.AllowUserToResizeRows = false;
            startDate = dateStart;
            endDate = dateend;
            VenderID = IDVendor;
            VenderName = nameVendor;
            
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
                    groupBox2.Text = VenderName;
                    int sn = 1;
                    decimal receipttotalQty = 0;
                    decimal receipttotalAmount = 0;
                    foreach (GoodReceipt trans in context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit).Where(t => !t.Void && !t.Vendor.IsSeller && t.VendorID==VenderID && DbFunctions.TruncateTime(t.Date) >= startDate && DbFunctions.TruncateTime(t.Date) <= endDate))
                    {
                        grdTransAmountDetail.Rows.Add(trans.ID, sn++, trans.Product.ProductName, trans.Quantity,trans.PurchaseRate,trans.Quantity*trans.PurchaseRate,trans.Notes);
                        receipttotalQty += trans.Quantity;
                        receipttotalAmount += trans.Quantity * trans.PurchaseRate;
                    }
                    grdTransAmountDetail.Rows.Add("", "", "Total", receipttotalQty, "", receipttotalAmount, "");

                }
            }
        }
        
       

        private void btnPriview_Click(object sender, System.EventArgs e)
        {

            using (Context context = new Context())
            {

                int sn = 1;
                detailVendorby = new List<ReceiptReportVendorWise>();
                foreach (GoodReceipt tt in context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit).Where(t => !t.Void && !t.Vendor.IsSeller && t.VendorID == VenderID && DbFunctions.TruncateTime(t.Date) >= startDate && DbFunctions.TruncateTime(t.Date) <= endDate))
                {

                    detailVendorby.Add(new ReceiptReportVendorWise
                    {
                        VendorSellerName = tt.Vendor.VendorName,
                        ProductName = tt.Product.ProductName,
                        Quantity = tt.Quantity,
                        Rate = tt.PurchaseRate,

                        SL = sn++
                    });

                }
                POSApplication.Report.rptReceiptSummaryVendorBy report = new Report.rptReceiptSummaryVendorBy(detailVendorby);
                POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                report.ShowPreviewDialog();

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
