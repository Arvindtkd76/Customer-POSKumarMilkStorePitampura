using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System.Linq;
using PointOfSale.Models;

namespace POSApplication.Report
{
    public partial class rptDetailSummery : DevExpress.XtraReports.UI.XtraReport
    {
        public rptDetailSummery(List<DetailSummary> list)
        {
            InitializeComponent();
            bindingSource1.DataSource = list;
        }
    }
}
