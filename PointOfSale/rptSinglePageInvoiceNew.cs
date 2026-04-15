using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System.Linq;
using PointOfSale.Models;
using POSApplication.Report;
using PointOfSale.DataContext;

namespace PointOfSale
{
    public partial class rptSinglePageInvoiceNew : DevExpress.XtraReports.UI.XtraReport
    {
        public List<ItemData> lstItemDetail = new List<ItemData>();
        public rptSinglePageInvoiceNew(List<ProductTransaction> productTransaction, int customerID, string paymentMode, DateTime invoiceDate, decimal discountAmount, decimal DeliveryCharge)
        {
            InitializeComponent();
            bindingSource1.DataSource = productTransaction.Where(t => !t.Void);
            lblNumberOfItems.Text = string.Format("No of Items: {0}", productTransaction.Count);
            lblTotalQTY.Text = string.Format("Total Qty: {0}", productTransaction.Sum(t => t.Quantity));
            //decimal d = productTransaction.Where(t => !t.Void).Sum(t => t.FinalTax);
            //txtCGST.Text = string.Format("{0:0.00}",d/2 );
            //lblSGST.Text = string.Format("{0:0.00}", d/2);



            discountAmount *= -1;
            foreach (ProductTransaction item in productTransaction)
            {
                lstItemDetail.Add(new ItemData
                {
                    SL = item.SL,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    Rate = item.SaleRate,
                    TaxAmount = item.TaxTotal,
                    Amount = item.AmountWithTax,
                    SGSTTaxPercentage = (item.TaxValue1 + item.TaxValue2 + item.TaxValue3 + item.TaxValue4 + item.TaxValue5) / 2,
                    SGSTAmount = item.TaxTotal / 2
                });
            }
            bindingSource1.DataSource = lstItemDetail;

            txtBillNo.Text = productTransaction.FirstOrDefault().TransactionMasterId.ToString();
            lblDate.Text = invoiceDate.Date.ToShortDateString();
            lblPaymentMode.Text = paymentMode;
            using (Context context = new Context())
            {
                Customer customer = context.Customers.FirstOrDefault(t => t.ID.Equals(customerID));
                if (customer != null)
                    lblCustomerDetail.Text = customer.CustomerName + Environment.NewLine + customer.Address + Environment.NewLine + customer.Mobile;
                else
                    lblCustomerDetail.Text = "Cash";
            }

            txtSubTotal.Text = productTransaction.Sum(t => t.AmountWithoutTax).ToString();
            txtCGST.Text = (productTransaction.Sum(t => t.TaxTotal) / 2).ToString();
            txtSGST.Text = txtCGST.Text;
           // txtOther.Text = DeliveryCharge.ToString();
            txtDiscount.Text = discountAmount.ToString();
            txtTotal.Text = (productTransaction.Sum(t => t.AmountWithTax) + DeliveryCharge - discountAmount).ToString();

        }

        protected override void OnBeforePrint(System.Drawing.Printing.PrintEventArgs e)
        {
            //lblDate.Text = DateTime.Now.ToString();


            base.OnBeforePrint(e);
        }

    }
}
