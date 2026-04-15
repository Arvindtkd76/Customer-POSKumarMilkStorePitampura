using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System.Linq;

namespace POSApplication.Report
{
    public partial class rptSinglePageMainCounterKOT : DevExpress.XtraReports.UI.XtraReport
    {
        public rptSinglePageMainCounterKOT(List<PointOfSale.Models.ProductTransaction> transDetail, string InvoiceNumber)
        {
            InitializeComponent();
            bindingSource1.DataSource = transDetail;
           // lblNumberOfItems.Text = string.Format("NO of Items: {0}", transDetail.Count);
           // lblTotalQTY.Text = string.Format("Total Qty: {0}",transDetail.Sum(t=>t.quantity));

        }

        protected override void OnBeforePrint(System.Drawing.Printing.PrintEventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString();
            xrLabel3.Text = PointOfSale.Extension.GlobalData.UserIDName.Value;// commonUserLogin.USERNAME;
            base.OnBeforePrint(e);
        }

    }
}
