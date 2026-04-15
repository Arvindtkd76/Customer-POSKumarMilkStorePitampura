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
    public partial class rptReceiptSummaryVendorBy : DevExpress.XtraReports.UI.XtraReport
    {
        public rptReceiptSummaryVendorBy(List<ReceiptReportVendorWise> list)
        {
            InitializeComponent();
            bindingSource1.DataSource = list;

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
