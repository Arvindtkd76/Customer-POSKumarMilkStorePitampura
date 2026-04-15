using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System.Linq;

namespace POSApplication.Report
{
    public partial class rptSinglePageTodayCollection : DevExpress.XtraReports.UI.XtraReport
    {
        public rptSinglePageTodayCollection(List<PointOfSale.Models.PaymentCollection> transMaster)
        {
            InitializeComponent();

            bindingSource1.DataSource = transMaster;
            tblCellTotal.Text = transMaster.Sum(t => t.Amount).ToString();

            //lblNumberOfItems.Text = string.Format("NO of Items: {0}", transDetail.Count);
            //lblTotalQTY.Text = string.Format("Total Qty: {0}", transDetail.Sum(t => t.quantity));
        }

        //protected override void OnBeforePrint(System.Drawing.Printing.PrintEventArgs e)
        //{
        //    lblDate.Text = DateTime.Now.ToString();
        //    base.OnBeforePrint(e);
        //}

    }
}
