using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System.Linq;
using PointOfSale.Models;
using PointOfSale.DataContext;

namespace POSApplication.Report
{
    public partial class rptDetailSummeryCustomerWiseNew : DevExpress.XtraReports.UI.XtraReport
    {
        public rptDetailSummeryCustomerWiseNew(List<DetailSummaryCustomerWiseNew> list,string amountCust)
        {
            InitializeComponent();
            bindingSource1.DataSource = list;
            xrLabel3.Text = amountCust;
            xrLabel4.Text = string.Format("Due Amount= {0}", list.Where(t => t.TransType == "Credit").Sum(t => t.Amount));
            xrLabel5.Text = string.Format("Paid Amount= {0}", list.Where(t => t.TransType == "Debit").Sum(t => t.Amount));
            //    decimal outstandingAmount = Convert.ToDecimal(xrLabel3.Text) - Convert.ToDecimal(xrLabel4.Text);
            xrLabel6.Text = string.Format("Outstanding Amount= {0}", list.Where(t => t.TransType == "Credit").Sum(t => t.Amount) - list.Where(t => t.TransType == "Debit").Sum(t => t.Amount));
            //using (Context context = new Context())
            //{
            //    var item = context.Brands.FirstOrDefault();
            //    if (item != null)
            //    {
            //        xrLabel2.Text = item.CompanyName;

            //    }
            //}
        
        }
    }
}
