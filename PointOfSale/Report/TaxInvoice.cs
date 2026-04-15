using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;
using System.IO;
using PointOfSale.Models;
using PointOfSale.DataContext;

namespace POSApplication.Report
{
   
    public partial class TaxInvoice : DevExpress.XtraReports.UI.XtraReport
    {
        public List<ItemData> lstItemDetail = new List<ItemData>();

        public TaxInvoice(List<ProductTransaction> productTransaction, int customerID, string paymentMode, DateTime invoiceDate,decimal discountAmount ,decimal DeliveryCharge)
        {
            InitializeComponent();
            discountAmount *= -1;
            foreach (ProductTransaction item in productTransaction)
            {
                lstItemDetail.Add(new ItemData
                {
                    SL= item.SL,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    Rate = item.SaleRate,
                    TaxAmount= item.TaxTotal,
                    Amount= item.AmountWithTax,
                    SGSTTaxPercentage= (item.TaxValue1 + item.TaxValue2 + item.TaxValue3 + item.TaxValue4 + item.TaxValue5 ) /2,
                    SGSTAmount = item.TaxTotal/2
                });
            }
            bindingSource1.DataSource = lstItemDetail;
            txr_inum.Text = productTransaction.FirstOrDefault().TransactionMasterId.ToString();
            txr_idate.Text = invoiceDate.Date.ToShortDateString();
            txr_ipterm.Text = paymentMode;
            using (Context context = new Context())
            {
                Customer customer= context.Customers.FirstOrDefault(t => t.ID.Equals(customerID));
                if (customer != null)
                    txr_iconsignee.Text = customer.CustomerName + Environment.NewLine + customer.Address + Environment.NewLine + customer.Mobile ;
                else
                    txr_iconsignee.Text = "Cash";
            }

            txtSubTotal.Text = productTransaction.Sum(t => t.AmountWithoutTax).ToString();
            txtCGST.Text = (productTransaction.Sum(t => t.TaxTotal) / 2).ToString();
            txtSGST.Text = txtCGST.Text;
            txtOther.Text = DeliveryCharge.ToString();
            txtDiscount.Text = discountAmount.ToString();
            txtTotal.Text = (productTransaction.Sum(t => t.AmountWithTax) + DeliveryCharge  - discountAmount).ToString() ;

            txr_ifnote.Text = changeToWords(txtTotal.Text);
          
        }

        protected override void OnBeforePrint(System.Drawing.Printing.PrintEventArgs e)
        {
            base.OnBeforePrint(e);

            //if (File.Exists(AEPVars.ListSettingValues[AEPVars.SettingTypes.FileInvoiceLogo]))
            //{
            //    img_logo.ImageUrl = AEPVars.ListSettingValues[AEPVars.SettingTypes.FileInvoiceLogo];
            //}

            //string prefy = string.Empty;
            //if (!AEPVars.ListSettingValues[AEPVars.SettingTypes.PrintFinancialYearInInvoice].isNullOrWhiteSpace())
            //{
            //    prefy = IvForm.dt_invdate.Value.PrintFinancialYear();
            //}
            //txr_inum.Text =prefy+ IvForm.txt_invnum.Text;

            //txr_iamount.Text = IvForm.ucTotalBand1.txt_itotal.Text;
            //txr_icomment.Text = IvForm.txt_comment.Text;
            //txr_iconsignee.Text = IvForm.ucContactSelector1.txt_consignee.Text;
            //txr_idate.Text =  IvForm.dt_invdate.Value.PrintDateTime(AEPVars.DateFormat.Shortdate);
            //txr_iddate.Text = IvForm.dt_disdocdt.Value.PrintDateTime(AEPVars.DateFormat.Shortdate); ;
            //txr_idnote.Text = IvForm.txt_delnote.Text;
            //txr_idnum.Text = IvForm.txt_disdocno.Text;

            //txr_iodate.Text = IvForm.dt_buyorddt.Value.PrintDateTime(AEPVars.DateFormat.Shortdate); ;
            //txr_ionum.Text = IvForm.txt_buyord.Text;
            //txr_ipterm.Text = IvForm.comb_payterm.Text;
            //txr_isubtotal.Text = AEPVars.def_RupeeSymbol + IvForm.ucTotalBand1.txt_isubtotal.Text;
            //txr_itax.Text = AEPVars.def_RupeeSymbol + IvForm.ucTotalBand1.txt_taxval.Text;
            //txr_itaxlabel.Text = IvForm.ucTotalBand1.comb_tax.Text;
            //txr_itinno.Text = AEPVars.ListSettingValues[AEPVars.SettingTypes.RegisteredTinNumber];
            //txr_iservicetax.Text = AEPVars.ListSettingValues[AEPVars.SettingTypes.RegisteredServiceTaxNumber];
            //txr_itotal.Text = AEPVars.def_RupeeSymbol + IvForm.ucTotalBand1.txt_itotal.Text;
            //txr_iwords.Text = IvForm.txt_amtwords.Text;
            //txr_lbl_delnote.Text = IvForm.lbl_delnote.Text;
            //txr_ifnote.Text = IvForm.txt_fnote.Text;

            //foreach (DataGridViewRow row in IvForm.ucItemEntry1.dgItems.Rows)
            //{
            //    ItemData id = new ItemData();
            //    id.sno = row.Cells["txtsno"].Value.ToString()+AEPVars.ListSettingValues[AEPVars.SettingTypes.TextSnoSuffix];
            //    id.quantity = row.Cells["txtqty"].Value.ToString();
            //    id.description = row.Cells["txtdesc"].Value.ToString();
            //    id.amount = AEPVars.def_RupeeSymbol + row.Cells["txttotal"].Value.ToString();
            //    id.unitrate = AEPVars.def_RupeeSymbol + row.Cells["txtrate"].Value.ToString();

            //    lstItemDetail.Add(id);


            //}

            //if (lstItemDetail != null && lstItemDetail.Count > 0)
            //{
            //    bindingSource1.DataSource = lstItemDetail.OrderBy(t => t.sno).ToList() ;
            //}
        }

        private void xrLabel3_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
         
        }

        public  String changeToWords(String numb)
        {
            String val = "";
            String wholeNo = numb;
            String points = "";
            String andStr = "";
            String pointStr = "";
            String endStr = "";
            try
            {
                int decimalPlace = numb.IndexOf(".");
                if (decimalPlace > 0)
                {
                    wholeNo = numb.Substring(0, decimalPlace);
                    points = numb.Substring(decimalPlace + 1);
                    if (Convert.ToInt32(points) > 0)
                    {
                        andStr = "point";
                        // just to separate whole numbers from points
                        pointStr = translateCents(points);
                    }
                }
                val = String.Format("{0} {1}{2} {3}", translateWholeNumber(wholeNo).Trim(), andStr, pointStr, endStr);

            }
            catch
            {

            }
            return val;
        }
        private  String translateWholeNumber(String number)
        {
            string word = "";
            try
            {
                bool beginsZero = false;
                //tests for 0XX
                bool isDone = false;
                //test if already translated
                double dblAmt = (Convert.ToDouble(number));
                //if ((dblAmt > 0) && number.StartsWith("0"))
                if (dblAmt > 0)
                {
                    //test for zero or digit zero in a nuemric
                    beginsZero = number.StartsWith("0");

                    int numDigits = number.Length;
                    int pos = 0;
                    //store digit grouping
                    String place = "";
                    //digit grouping name:hundres,thousand,etc...
                    switch (numDigits)
                    {
                        case 1:
                            //ones' range
                            word = ones(number);
                            isDone = true;
                            break; // TODO: might not be correct. Was : Exit Select
                        case 2:
                            //tens' range
                            word = tens(number);
                            isDone = true;
                            break; // TODO: might not be correct. Was : Exit Select
                        case 3:
                            //hundreds' range
                            pos = (numDigits % 3) + 1;
                            place = " Hundred ";
                            break; // TODO: might not be correct. Was : Exit Select
                        //thousands' range
                        case 4:
                        case 5:
                        case 6:
                            pos = (numDigits % 4) + 1;
                            place = " Thousand ";
                            break; // TODO: might not be correct. Was : Exit Select
                        //millions' range
                        case 7:
                        case 8:
                        case 9:
                            pos = (numDigits % 7) + 1;
                            place = " Million ";
                            break; // TODO: might not be correct. Was : Exit Select
                        case 10:
                            //Billions's range
                            pos = (numDigits % 10) + 1;
                            place = " Billion ";
                            break; // TODO: might not be correct. Was : Exit Select

                        default:
                            //add extra case options for anything above Billion...
                            isDone = true;
                            break; // TODO: might not be correct. Was : Exit Select

                    }
                    if (!isDone)
                    {
                        //if transalation is not done, continue...(Recursion comes in now!!)
                        word = translateWholeNumber(number.Substring(0, pos)) + place + translateWholeNumber(number.Substring(pos));
                        //check for trailing zeros
                        if (beginsZero)
                        {
                            word = " and " + word.Trim();
                        }
                    }
                    //ignore digit grouping names
                    if (word.Trim().Equals(place.Trim()))
                    {
                        word = "";
                    }
                }

            }
            catch
            {

            }
            return word.Trim();
        }
        private  String tens(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 10:
                    name = "Ten";
                    break; // TODO: might not be correct. Was : Exit Select        \
                case 11:
                    name = "Eleven";
                    break; // TODO: might not be correct. Was : Exit Select
                case 12:
                    name = "Twelve";
                    break; // TODO: might not be correct. Was : Exit Select
                case 13:
                    name = "Thirteen";
                    break; // TODO: might not be correct. Was : Exit Select
                case 14:
                    name = "Fourteen";
                    break; // TODO: might not be correct. Was : Exit Select
                case 15:
                    name = "Fifteen";
                    break; // TODO: might not be correct. Was : Exit Select
                case 16:
                    name = "Sixteen";
                    break; // TODO: might not be correct. Was : Exit Select
                case 17:
                    name = "Seventeen";
                    break; // TODO: might not be correct. Was : Exit Select
                case 18:
                    name = "Eighteen";
                    break; // TODO: might not be correct. Was : Exit Select
                case 19:
                    name = "Nineteen";
                    break; // TODO: might not be correct. Was : Exit Select
                case 20:
                    name = "Twenty";
                    break; // TODO: might not be correct. Was : Exit Select
                case 30:
                    name = "Thirty";
                    break; // TODO: might not be correct. Was : Exit Select
                case 40:
                    name = "Fourty";
                    break; // TODO: might not be correct. Was : Exit Select
                case 50:
                    name = "Fifty";
                    break; // TODO: might not be correct. Was : Exit Select
                case 60:
                    name = "Sixty";
                    break; // TODO: might not be correct. Was : Exit Select
                case 70:
                    name = "Seventy";
                    break; // TODO: might not be correct. Was : Exit Select
                case 80:
                    name = "Eighty";
                    break; // TODO: might not be correct. Was : Exit Select
                case 90:
                    name = "Ninety";
                    break; // TODO: might not be correct. Was : Exit Select
                default:
                    if (digt > 0)
                    {
                        name = (tens(digit.Substring(0, 1) + "0") + " ") + ones(digit.Substring(1));
                    }
                    break; // TODO: might not be correct. Was : Exit Select
            }
            return name;
        }
        private  String ones(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = "";
            switch (digt)
            {
                case 1:
                    name = "One";
                    break; // TODO: might not be correct. Was : Exit Select
                case 2:
                    name = "Two";
                    break; // TODO: might not be correct. Was : Exit Select
                case 3:
                    name = "Three";
                    break; // TODO: might not be correct. Was : Exit Select
                case 4:
                    name = "Four";
                    break; // TODO: might not be correct. Was : Exit Select
                case 5:
                    name = "Five";
                    break; // TODO: might not be correct. Was : Exit Select
                case 6:
                    name = "Six";
                    break; // TODO: might not be correct. Was : Exit Select
                case 7:
                    name = "Seven";
                    break; // TODO: might not be correct. Was : Exit Select
                case 8:
                    name = "Eight";
                    break; // TODO: might not be correct. Was : Exit Select
                case 9:
                    name = "Nine";
                    break; // TODO: might not be correct. Was : Exit Select

            }
            return name;
        }
        private  String translateCents(String cents)
        {
            String cts = "";
            String digit = "";
            String engOne = "";
            for (int i = 0; i <= cents.Length - 1; i++)
            {
                digit = cents[i].ToString();
                if (digit.Equals("0"))
                {
                    engOne = "Zero";
                }
                else
                {
                    engOne = ones(digit);
                }
                cts += " " + engOne;
            }
            return cts;
        }

    }

    public class ItemData
    {
        public int SL { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal Amount { get; set; }
        public decimal SGSTTaxPercentage { get; set; }
        public decimal SGSTAmount { get; set; }
      
    }
}
