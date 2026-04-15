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
    public partial class rptDetailSummeryNew : DevExpress.XtraReports.UI.XtraReport
    {
        public rptDetailSummeryNew(List<DetailSummaryNew> list)
        {
            InitializeComponent();
            bindingSource1.DataSource = list;
            xrLabel3.Text = string.Format("Total Due Amount= {0}", list.Where(t => t.AmountType == "Due").Sum(t => t.Amount));
            xrLabel4.Text = string.Format("Total Paid Amount= {0}", list.Where(t => t.AmountType == "Paid").Sum(t => t.Amount));

            var dueAmount = list.Where(t => t.AmountType == "Due").Sum(t => t.Amount);
            var paidAmount = list.Where(t => t.AmountType == "Paid").Sum(t => t.Amount);
            var finalAmount = dueAmount - (paidAmount * -1);
            string final;
            if (finalAmount>0)
                final = "Final Due Amount=" + finalAmount;
            else
                final = "Final Paid Amount=" + finalAmount;
          
            xrLabel5.Text = final;

            //using (Context context = new Context())
            //{
            //    var item = context.Brands.FirstOrDefault();
            //    if (item != null)
            //    {
            //        xrLabel2.Text = item.CompanyName;
                   
            //    }
            //}
            
            //xrLabel5.Text = string.Format("Outstanding Amount= {0}", list.Where(t => t.AmountType == "Due").Sum(t => t.Amount) - list.Where(t => t.AmountType == "Paid").Sum(t => t.Amount));
        }

       
    }
}
