using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System.Linq;

namespace POSApplication.Report
{
    public partial class rptSinglePageDailySale : DevExpress.XtraReports.UI.XtraReport
    {
        public rptSinglePageDailySale(System.Collections.Generic.List<PointOfSale.Models.ProductTransaction> dailySale, decimal totalAmount)
        {
            InitializeComponent();
            bindingSource1.DataSource = dailySale;
            xrLabel3.Text = totalAmount.ToString();

            //bindingSource1.DataSource = dt;           
            //lblNumberOfItems.Text = string.Format("NO of Items: {0}", transDetail.Count);
            //lblTotalQTY.Text = string.Format("Total Qty: {0}", transDetail.Sum(t => t.quantity));
        }

    }
}
