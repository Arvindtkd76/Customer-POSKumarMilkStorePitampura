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
    public partial class rptSaleSummery : DevExpress.XtraReports.UI.XtraReport
    {
        public rptSaleSummery(List<CounterWise> counterWise, List<UserWise> userWise, List<PaymentModeWise> paymentModeWise)
        {
            InitializeComponent();
            bindingSource1.DataSource = counterWise;
            bindingSource2.DataSource = userWise;
            bindingSource3.DataSource = paymentModeWise;
        }
    }
}
