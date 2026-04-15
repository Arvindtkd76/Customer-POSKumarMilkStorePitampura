using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System.Linq;
using PointOfSale.Models;
using PointOfSale.DataContext;
using PointOfSale;

namespace POSApplication.Report
{
    public partial class rptReceiptReport : DevExpress.XtraReports.UI.XtraReport
    {
        public rptReceiptReport(List<PrintData> list,string reportName)
        {
            InitializeComponent();
            bindingSource1.DataSource = list;
            xrLabel1.Text = reportName;
            //if (reportName == "ISSUE REPORT")
            //{
            //    xrLabel22.Text = "THANKS FOR VISIT, HAVE A NICE DAY";
            //    xrLabel5.Text = "";
            //}
            //else
            //{
            //    xrLabel22.Visible = false;
            //    xrLabel5.Visible = false;
            //}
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
