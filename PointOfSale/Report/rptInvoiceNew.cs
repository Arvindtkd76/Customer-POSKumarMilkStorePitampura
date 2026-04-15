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
    public partial class rptInvoiceNew : DevExpress.XtraReports.UI.XtraReport
    {
        //public rptInvoiceNew(List<Model.TransactionDetail> transDetail, Model.TransactionMaster transMaster)
        public rptInvoiceNew(PointOfSale.Models.SmartCardTransaction tran, decimal CB, decimal PreviosBalance,decimal CREDITLIMIT)
        {
            InitializeComponent();
            bindingSource1.DataSource = tran;
            xrLabel16.Text = PreviosBalance.ToString();
            if (CB<=0) 
            xrLabel13.Text = "Debit Amount: " + CB.ToString();
            else
                xrLabel13.Text = "Credit Amount: " + CB.ToString();

            //xrLabel2.Text = "Credit Limit: " + CREDITLIMIT.ToString();
            //bindingSource2.DataSource = transMaster;
            //lblNumberOfItems.Text = string.Format("NO of Items: {0}", transDetail.Count);
            //lblTotalQTY.Text = string.Format("Total Qty: {0}",transDetail.Sum(t=>t.quantity));

            // using (Context context = new Context())
            //{
            //var item = context.Brands.FirstOrDefault();
            //if (item != null)
            //{
            //    xrLabel13.Text = item.CompanyName;
            //    //xrLabel3.Text = item.CompanyAddress;
            //}
            //}
        }

       

    }
}
