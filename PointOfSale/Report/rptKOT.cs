using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System.Linq;

namespace POSApplication.Report
{
    public partial class rptKOT : DevExpress.XtraReports.UI.XtraReport
    {
        public rptKOT(List<PointOfSale.Models.ProductTransaction> transDetail,DateTime invDateTime, string InvoiceNumber,int TokenNumber)
        {
            InitializeComponent();
            bindingSource1.DataSource = transDetail;
            lblDate.Text = invDateTime.ToString("d");//5 string.Format("{0:dd/MM/yyyy", invDateTime);
            lblTime.Text = invDateTime.ToString("hh:mm:sss");// string.Format("{0:hh:mm:ss", invDateTime)
            lblTokenNumber.Text = TokenNumber.ToString();
        }
    }
}
