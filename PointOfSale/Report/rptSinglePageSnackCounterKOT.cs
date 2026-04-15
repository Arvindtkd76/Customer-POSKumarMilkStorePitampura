using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System.Linq;


namespace POSApplication.Report
{
    public partial class rptSinglePageSnackCounterKOT : DevExpress.XtraReports.UI.XtraReport
    {
        //public rptSinglePageSnackCounterKOT(List<Model.TransactionDetail> transDetail, Model.TransactionMaster transMaster)
        //{
        //    InitializeComponent();
        //    bindingSource1.DataSource = transDetail;
        //    bindingSource2.DataSource = transMaster;
        //    //lblNumberOfItems.Text = string.Format("NO of Items: {0}", transDetail.Count);
        //    //lblTotalQTY.Text = string.Format("Total Qty: {0}",transDetail.Sum(t=>t.quantity));
        //}


        protected override void OnBeforePrint(System.Drawing.Printing.PrintEventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString();
            xrLabel3.Text = "";// commonUserLogin.USERNAME;
            base.OnBeforePrint(e);
        }

    }
}
