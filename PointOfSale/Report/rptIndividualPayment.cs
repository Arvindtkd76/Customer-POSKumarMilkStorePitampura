using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System.Linq;
using PointOfSale.Report;

namespace POSApplication.Report
{
    public partial class rptIndividualPayment : DevExpress.XtraReports.UI.XtraReport
    {
        public rptIndividualPayment(System.Collections.Generic.List<IndividualPaymentModel> dailySale)
        {
            InitializeComponent();
            bindingSource1.DataSource = dailySale;
            xrLabel3.Text = dailySale.Sum(t => t.Amount).ToString();

            //bindingSource1.DataSource = dt;           
            //lblNumberOfItems.Text = string.Format("NO of Items: {0}", transDetail.Count);
            //lblTotalQTY.Text = string.Format("Total Qty: {0}", transDetail.Sum(t => t.quantity));
        }

    }
}
