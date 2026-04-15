using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System.Linq;
using PointOfSale.DataContext;

namespace POSApplication.Report
{
    public partial class rptSinglePageInvoiceFinal : DevExpress.XtraReports.UI.XtraReport
    {

        public rptSinglePageInvoiceFinal(List<PointOfSale.Models.ProductTransaction> transDetail, string InvoiceNumber)
        {
            InitializeComponent();
            bindingSource1.DataSource = transDetail;
           // bindingSource2.DataSource = transMaster;
            lblNumberOfItems.Text = string.Format("NO of Items: {0}", transDetail.Count);
            lblTotalQTY.Text = string.Format("Total Qty: {0}", transDetail.Sum(t => t.Quantity));
            lblInvoice.Text = InvoiceNumber;
            lblGrossAmount.Text = string.Format("{0:0.00}", transDetail.Where(t => !t.Void).Sum(t => t.AmountWithTax));
            lblNetAmount.Text = string.Format("{0:0.00}", transDetail.Where(t => !t.Void).Sum(t => t.AmountWithTax));

        }

      
        protected override void OnBeforePrint(System.Drawing.Printing.PrintEventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString();
            xrLabel4.Text = PointOfSale.Extension.GlobalData.UserIDName.Value.ToUpper();// commonUserLogin.USERNAME;
            base.OnBeforePrint(e);
        }

    }
}
