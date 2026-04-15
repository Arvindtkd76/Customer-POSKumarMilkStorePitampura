
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PointOfSale.DataContext;
using PointOfSale.Models;
using PointOfSale.Extension;
using System.Data.Entity;

namespace PointOfSale
{
    public partial class DesingTouch : Form
    {
        List<ProductTransaction> TransDetail = new List<ProductTransaction>();
        TransactionMaster TransMaster = new TransactionMaster();
        //  public int tokenNO { get; set; }

        //  public string currentFinyear { get; set; }
        public int invoiceNumber { get; set; }
        public int CustomerID { get; set; }

        public DesingTouch()
        {
            InitializeComponent();
            // cmbCustomer.Items.Add(new KeyValuePair<int, string>(0, "Cash"));
            BindCustomer();
            cmbCustomer.DisplayMember = "Value";
            cmbCustomer.ValueMember = "Key";
            cmbCustomer.SelectedIndex = 0;
            this.KeyPreview = true;

            if (!GlobalData.UserIDName.Value.Equals("Admin"))
            {
                btnInvoice.Enabled = false;
                btnInvoiceCancel.Enabled = false;
                btnPrint.Enabled = false;
            }
            // productTextBox.Focus();
        }

        private void BindCustomer()
        {
            try
            {
                using (Context context = new Context())
                {
                    var x = context.Customers.Where(t=>!t.Void).OrderBy(t => t.ID).ToList().Select(t => new KeyValuePair<int, string>(t.ID, t.CustomerName));
                    foreach (var item in x)
                    {
                        cmbCustomer.Items.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        protected override void OnShown(EventArgs e)
        {
            GetInvoiceNumber();
            //  txtInvoice.Text = DataConversionHelper.ConvertToString(TransactionBL.GetTransactionId() + 1);
            //   tokenNO = TransactionBL.GetTransactionTokenNo(System.DateTime.Now);

            txtUser.Text = PointOfSale.Extension.GlobalData.UserIDName.Value;
            lblDate.Text = string.Format("{0:dd-MM-yyyy}", DateTime.Now);
            lblTime.Text = string.Format("{0:h:mm:ss}", DateTime.Now);
            txtDeliveryCharge.Text = string.Empty;
            using (Context context = new Context())
            {
                foreach (var item in context.Categories.Where(t=>!t.Void))
                {
                    Button button = new Button();
                    button.Text = item.Name;
                    button.Name = "btn" + item.Name;
                    button.Font = new Font("Arial", 14f, FontStyle.Bold);
                    button.BackColor = Color.LightSkyBlue;
                    button.Height = 57;
                    button.Width = 145;
                    button.Tag = item.ID;
                    button.Click += new EventHandler(button_Click);
                    categoryflowLayoutPanel.Controls.Add(button);
                }
            }
            FastMovingItem();
            productTextBox.Focus();
            //  FinancialYear();
        }
        //#region Fin Year
        //void FinancialYear()
        //{
        //    currenthYear = System.DateTime.Now.Year.ToString();
        //    currenthMonth = System.DateTime.Now.Month;
        //    finYear = currenthYear.Substring((currenthYear.Length - 2));
        //    if ((System.DateTime.Now.Month > 3)
        //    {
        //        currentFinyear = (string.Format("{0:00}", int.Parse(finYear)) + ("-" + string.Format("{0:00}", (int.Parse(finYear) + 1))));
        //    }
        //    else
        //    {
        //        currentFinyear = (string.Format("{0:00}", (int.Parse(finYear) - 1)) + ("-" + string.Format("{0:00}", int.Parse(finYear))));
        //    }
        //}
        //#endregion


        public void FastMovingItem()
        {
            using (Context context = new Context())
            {
                foreach (Product item in context.Products.Where(t=>!t.Void).Where(t => t.IsFastMovingItem))
                {
                    Button btnFastMovingItem = new Button();
                    btnFastMovingItem.Text = item.ID + "-" + item.ProductName;
                    btnFastMovingItem.Name = item.ID.ToString();
                    btnFastMovingItem.Font = new Font("Arial", 10f, FontStyle.Bold);
                    btnFastMovingItem.BackColor = Color.Blue;
                    btnFastMovingItem.ForeColor = Color.WhiteSmoke;
                    btnFastMovingItem.Height = 60;
                    btnFastMovingItem.Width = 150;
                    btnFastMovingItem.Click += new EventHandler(buttonproduct_Click);
                    productflowLayoutPanel.Controls.Add(btnFastMovingItem);
                }

            }
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (!GlobalData.UserIDName.Value.Equals("Admin"))
            {
                TopLevelControl.Cursor = Cursors.WaitCursor;
                GlobalData.SendMail(false);
                TopLevelControl.Cursor = Cursors.Default;
                Application.Exit();
                return;
            }
            base.OnClosing(e);
        }


        private void buttonproduct_Click(object sender, EventArgs e)
        {
            GetProductByCode(Convert.ToInt32((sender as Button).Name));
        }

        private void GetProductByCode(int pID)
        {
            try
            {
                decimal taxValue = 0;
                using (Context context = new Context())
                {
                    Product p = context.Products.Where(t=>!t.Void).FirstOrDefault(t => t.ID.Equals(pID));
                    if (p != null)
                    {
                        string taxId = p.TaxID;
                        string[] taxAllId;
                        ProductTransaction tran = new ProductTransaction();
                        TaxSetting taxSetting = new TaxSetting();
                        int id = 0;
                        if (!string.IsNullOrEmpty(taxId))
                        {
                            taxAllId = taxId.Split(',');
                            switch (taxAllId.Length)
                            {
                                case 1:
                                    id = Convert.ToInt32(taxAllId[0]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName1 = taxSetting.TaxName;
                                    tran.TaxValue1 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn1 == 1)  //1 Sale Rate
                                        taxValue = (p.SaleRate * tran.TaxValue1) / 100;
                                    break;
                                case 2:
                                    id = Convert.ToInt32(taxAllId[0]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName1 = taxSetting.TaxName;
                                    tran.TaxValue1 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn1 == 1)
                                        taxValue = (p.SaleRate * tran.TaxValue1) / 100;

                                    id = Convert.ToInt32(taxAllId[1]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName2 = taxSetting.TaxName;
                                    tran.TaxValue2 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn2 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn2 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue2 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn2 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue2) / 100;
                                    }

                                    break;
                                case 3:
                                    id = Convert.ToInt32(taxAllId[0]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName1 = taxSetting.TaxName;
                                    tran.TaxValue1 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn1 == 1)
                                        taxValue = (p.SaleRate * tran.TaxValue1) / 100;

                                    id = Convert.ToInt32(taxAllId[1]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName2 = taxSetting.TaxName;
                                    tran.TaxValue2 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn2 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn2 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue2 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn2 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue2) / 100;
                                    }


                                    id = Convert.ToInt32(taxAllId[2]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName3 = taxSetting.TaxName;
                                    tran.TaxValue3 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn3 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn3 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue3 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn3 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue3) / 100;
                                    }
                                    else if (tran.TaxAppliedOn3 == 3)
                                    {
                                        taxValue += (taxValue * tran.TaxValue3) / 100;
                                    }

                                    break;
                                case 4:
                                    id = Convert.ToInt32(taxAllId[0]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName1 = taxSetting.TaxName;
                                    tran.TaxValue1 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn1 == 1)
                                        taxValue = (p.SaleRate * tran.TaxValue1) / 100;

                                    id = Convert.ToInt32(taxAllId[1]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName2 = taxSetting.TaxName;
                                    tran.TaxValue2 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn2 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn2 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue2 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn2 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue2) / 100;
                                    }

                                    id = Convert.ToInt32(taxAllId[2]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName3 = taxSetting.TaxName;
                                    tran.TaxValue3 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn3 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn3 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue3 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn3 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue3) / 100;
                                    }
                                    else if (tran.TaxAppliedOn3 == 3)
                                    {
                                        taxValue += (taxValue * tran.TaxValue3) / 100;
                                    }

                                    id = Convert.ToInt32(taxAllId[3]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName4 = taxSetting.TaxName;
                                    tran.TaxValue4 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn4 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn4 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue4 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn4 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue4) / 100;
                                    }
                                    else if (tran.TaxAppliedOn4 == 3)
                                    {
                                        taxValue += (taxValue * tran.TaxValue4) / 100;
                                    }
                                    else if (tran.TaxAppliedOn4 == 4)
                                    {
                                        taxValue += (taxValue * tran.TaxValue4) / 100;
                                    }
                                    break;

                                case 5:
                                    id = Convert.ToInt32(taxAllId[0]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName1 = taxSetting.TaxName;
                                    tran.TaxValue1 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn1 == 1)
                                        taxValue = (p.SaleRate * tran.TaxValue1) / 100;

                                    id = Convert.ToInt32(taxAllId[1]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName2 = taxSetting.TaxName;
                                    tran.TaxValue2 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn2 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn2 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue2 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn2 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue2) / 100;
                                    }
                                    id = Convert.ToInt32(taxAllId[2]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName3 = taxSetting.TaxName;
                                    tran.TaxValue3 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn3 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn3 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue3 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn3 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue3) / 100;
                                    }
                                    else if (tran.TaxAppliedOn3 == 3)
                                    {
                                        taxValue += (taxValue * tran.TaxValue3) / 100;
                                    }

                                    id = Convert.ToInt32(taxAllId[3]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName4 = taxSetting.TaxName;
                                    tran.TaxValue4 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn4 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn4 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue4 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn4 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue4) / 100;
                                    }
                                    else if (tran.TaxAppliedOn4 == 3)
                                    {
                                        taxValue += (taxValue * tran.TaxValue4) / 100;
                                    }
                                    else if (tran.TaxAppliedOn4 == 4)
                                    {
                                        taxValue += (taxValue * tran.TaxValue4) / 100;
                                    }

                                    id = Convert.ToInt32(taxAllId[4]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName5 = taxSetting.TaxName;
                                    tran.TaxValue5 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn5 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn4 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue5 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn5 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue5) / 100;
                                    }
                                    else if (tran.TaxAppliedOn5 == 3)
                                    {
                                        taxValue += (taxValue * tran.TaxValue5) / 100;
                                    }
                                    else if (tran.TaxAppliedOn5 == 4)
                                    {
                                        taxValue += (taxValue * tran.TaxValue5) / 100;
                                    }
                                    else if (tran.TaxAppliedOn5 == 5)
                                    {
                                        taxValue += (taxValue * tran.TaxValue5) / 100;
                                    }
                                    break;
                                default:
                                    break;
                            }
                        }

                        tran.ProductID = p.ID;
                        tran.Quantity = 1;
                        tran.SaleRate = p.SaleRate;
                        tran.SL = grdItem.RowCount + 1;
                        tran.FinalTax = Math.Round(taxValue, 2);

                        tran.CounterName = p.Counter.Name;// context.Counters.FirstOrDefault(t => t.ID.Equals(p.CounterId)).Name;
                        tran.ProductName = p.ProductName;
                        tran.UnitName = p.Unit.Name;// p.Category.Name;
                        //tran.TransactionMasterId = Convert.ToInt32(txtInvoice.Text);
                        TransDetail.Add(tran);
                        grdItem.Rows.Add(tran.ProductID, tran.SL, p.ProductName, 1, p.SaleRate, tran.FinalTax, tran.Total, tran.AmountWithTax);
                        // grdItem.ClearSelection();

                        grdItem.Rows[grdItem.RowCount - 1].Selected = true;
                        grdItem.CurrentCell = grdItem.Rows[grdItem.RowCount - 1].Cells["Qty"];
                        //  
                        grdItem.BeginEdit(true);
                        grdItem.FirstDisplayedScrollingRowIndex = grdItem.RowCount - 1;
                        CalculateTotal();

                    }

                    else
                        MessageBox.Show("Product is not found for give Code");
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void GetProductByName(string pName)
        {
            try
            {
                decimal taxValue = 0;
                using (Context context = new Context())
                {
                    Product p = context.Products.Where(t=>!t.Void).FirstOrDefault(t => t.ProductName.Equals(pName));
                    if (p != null)
                    {
                        string taxId = p.TaxID;
                        string[] taxAllId;
                        ProductTransaction tran = new ProductTransaction();
                        TaxSetting taxSetting = new TaxSetting();
                        int id = 0;
                        if (!string.IsNullOrEmpty(taxId))
                        {
                            taxAllId = taxId.Split(',');
                            switch (taxAllId.Length)
                            {
                                case 1:
                                    id = Convert.ToInt32(taxAllId[0]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName1 = taxSetting.TaxName;
                                    tran.TaxValue1 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn1 == 1)  //1 Sale Rate
                                        taxValue = (p.SaleRate * tran.TaxValue1) / 100;
                                    break;
                                case 2:
                                    id = Convert.ToInt32(taxAllId[0]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName1 = taxSetting.TaxName;
                                    tran.TaxValue1 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn1 == 1)
                                        taxValue = (p.SaleRate * tran.TaxValue1) / 100;

                                    id = Convert.ToInt32(taxAllId[1]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName2 = taxSetting.TaxName;
                                    tran.TaxValue2 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn2 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn2 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue2 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn2 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue2) / 100;
                                    }

                                    break;
                                case 3:
                                    id = Convert.ToInt32(taxAllId[0]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName1 = taxSetting.TaxName;
                                    tran.TaxValue1 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn1 == 1)
                                        taxValue = (p.SaleRate * tran.TaxValue1) / 100;

                                    id = Convert.ToInt32(taxAllId[1]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName2 = taxSetting.TaxName;
                                    tran.TaxValue2 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn2 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn2 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue2 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn2 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue2) / 100;
                                    }


                                    id = Convert.ToInt32(taxAllId[2]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName3 = taxSetting.TaxName;
                                    tran.TaxValue3 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn3 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn3 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue3 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn3 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue3) / 100;
                                    }
                                    else if (tran.TaxAppliedOn3 == 3)
                                    {
                                        taxValue += (taxValue * tran.TaxValue3) / 100;
                                    }

                                    break;
                                case 4:
                                    id = Convert.ToInt32(taxAllId[0]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName1 = taxSetting.TaxName;
                                    tran.TaxValue1 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn1 == 1)
                                        taxValue = (p.SaleRate * tran.TaxValue1) / 100;

                                    id = Convert.ToInt32(taxAllId[1]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName2 = taxSetting.TaxName;
                                    tran.TaxValue2 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn2 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn2 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue2 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn2 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue2) / 100;
                                    }

                                    id = Convert.ToInt32(taxAllId[2]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName3 = taxSetting.TaxName;
                                    tran.TaxValue3 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn3 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn3 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue3 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn3 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue3) / 100;
                                    }
                                    else if (tran.TaxAppliedOn3 == 3)
                                    {
                                        taxValue += (taxValue * tran.TaxValue3) / 100;
                                    }

                                    id = Convert.ToInt32(taxAllId[3]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName4 = taxSetting.TaxName;
                                    tran.TaxValue4 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn4 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn4 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue4 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn4 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue4) / 100;
                                    }
                                    else if (tran.TaxAppliedOn4 == 3)
                                    {
                                        taxValue += (taxValue * tran.TaxValue4) / 100;
                                    }
                                    else if (tran.TaxAppliedOn4 == 4)
                                    {
                                        taxValue += (taxValue * tran.TaxValue4) / 100;
                                    }
                                    break;

                                case 5:
                                    id = Convert.ToInt32(taxAllId[0]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName1 = taxSetting.TaxName;
                                    tran.TaxValue1 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn1 == 1)
                                        taxValue = (p.SaleRate * tran.TaxValue1) / 100;

                                    id = Convert.ToInt32(taxAllId[1]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName2 = taxSetting.TaxName;
                                    tran.TaxValue2 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn2 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn2 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue2 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn2 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue2) / 100;
                                    }
                                    id = Convert.ToInt32(taxAllId[2]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName3 = taxSetting.TaxName;
                                    tran.TaxValue3 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn3 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn3 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue3 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn3 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue3) / 100;
                                    }
                                    else if (tran.TaxAppliedOn3 == 3)
                                    {
                                        taxValue += (taxValue * tran.TaxValue3) / 100;
                                    }

                                    id = Convert.ToInt32(taxAllId[3]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName4 = taxSetting.TaxName;
                                    tran.TaxValue4 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn4 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn4 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue4 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn4 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue4) / 100;
                                    }
                                    else if (tran.TaxAppliedOn4 == 3)
                                    {
                                        taxValue += (taxValue * tran.TaxValue4) / 100;
                                    }
                                    else if (tran.TaxAppliedOn4 == 4)
                                    {
                                        taxValue += (taxValue * tran.TaxValue4) / 100;
                                    }

                                    id = Convert.ToInt32(taxAllId[4]);
                                    taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                                    tran.TaxName5 = taxSetting.TaxName;
                                    tran.TaxValue5 = taxSetting.TaxValue;
                                    tran.TaxAppliedOn5 = taxSetting.TaxAppliedOn;
                                    if (tran.TaxAppliedOn4 == 1) //Tax1
                                        taxValue = taxValue + (tran.TaxValue5 * p.SaleRate) / 100;
                                    else if (tran.TaxAppliedOn5 == 2)
                                    {
                                        taxValue += (taxValue * tran.TaxValue5) / 100;
                                    }
                                    else if (tran.TaxAppliedOn5 == 3)
                                    {
                                        taxValue += (taxValue * tran.TaxValue5) / 100;
                                    }
                                    else if (tran.TaxAppliedOn5 == 4)
                                    {
                                        taxValue += (taxValue * tran.TaxValue5) / 100;
                                    }
                                    else if (tran.TaxAppliedOn5 == 5)
                                    {
                                        taxValue += (taxValue * tran.TaxValue5) / 100;
                                    }
                                    break;
                                default:
                                    break;
                            }
                        }

                        tran.ProductID = p.ID;
                        tran.Quantity = 1;
                        tran.SaleRate = p.SaleRate;
                        tran.SL = grdItem.RowCount + 1;
                        tran.FinalTax = Math.Round(taxValue, 2);

                        tran.CounterName = p.Counter.Name;// context.Counters.FirstOrDefault(t => t.ID.Equals(p.CounterId)).Name;
                        tran.ProductName = p.ProductName;
                        tran.UnitName = p.Category.Name;
                        //tran.TransactionMasterId = Convert.ToInt32(txtInvoice.Text);
                        TransDetail.Add(tran);
                        grdItem.Rows.Add(tran.ProductID, tran.SL, p.ProductName, 1, p.SaleRate, tran.FinalTax, tran.Total, tran.AmountWithTax);
                        // grdItem.ClearSelection();
                        grdItem.Rows[grdItem.RowCount - 1].Selected = true;
                        grdItem.CurrentCell = grdItem.Rows[grdItem.RowCount - 1].Cells["Qty"];
                        //  
                        grdItem.BeginEdit(true);
                        grdItem.FirstDisplayedScrollingRowIndex = grdItem.RowCount - 1;
                        grdItem.ClearSelection();
                        CalculateTotal();

                    }

                    else
                        MessageBox.Show("Product is not found for give Name");
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void GetProductNew(string pName, decimal amount)
        {
            try
            {
                decimal taxValue = 0;
                using (Context context = new Context())
                {
                    ProductTransaction tran = new ProductTransaction();
                        tran.ProductID = 0;
                        tran.Quantity = 1;
                        tran.SaleRate = amount;
                        tran.SL = grdItem.RowCount + 1;
                        tran.FinalTax = Math.Round(taxValue, 2);

                        tran.CounterName = "";// context.Counters.FirstOrDefault(t => t.ID.Equals(p.CounterId)).Name;
                        tran.ProductName = pName;
                        tran.UnitName = "";
                        //tran.TransactionMasterId = Convert.ToInt32(txtInvoice.Text);
                        TransDetail.Add(tran);
                        grdItem.Rows.Add(tran.ProductID, tran.SL,tran.ProductName, 1, tran.SaleRate, tran.FinalTax, tran.Total, tran.AmountWithTax);
                        // grdItem.ClearSelection();
                        grdItem.Rows[grdItem.RowCount - 1].Selected = true;
                        grdItem.CurrentCell = grdItem.Rows[grdItem.RowCount - 1].Cells["Qty"];
                        //  
                        grdItem.BeginEdit(true);
                        grdItem.FirstDisplayedScrollingRowIndex = grdItem.RowCount - 1;
                        grdItem.ClearSelection();
                        CalculateTotal();

                    }
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.F1))
            {

                if (grdItem.RowCount > 0)
                {
                    if (grdItem.CurrentCell.Selected == false)
                    {
                        grdItem.Rows[grdItem.RowCount - 1].Selected = true;
                        grdItem.CurrentCell = grdItem.Rows[grdItem.RowCount - 1].Cells["Qty"];
                        //  
                        grdItem.BeginEdit(true);
                        // grdItem.CurrentCell.Selected = true;
                    }
                    else
                    {
                        grdItem.ClearSelection();
                        productTextBox.Focus();
                    }
                }

                return true;
            }

          

            //if (keyData == (Keys.Control | Keys.P))
            //{
            //    grdItem.ClearSelection();
            //    productTextBox.Focus();
            //    return true;
            //}

            if (keyData == Keys.End)
            {
                if (invoiceNumber == 0)
                    SaveTransaction("CASH");
                else
                    UpdateTransaction("CASH");
            }


            if (keyData == (Keys.Control | Keys.R))
            {
                txtPaidAmount.Focus();
                return true;
            }


            // return false;
            return base.ProcessCmdKey(ref msg, keyData);
        }


        private void grdItem_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                e.Control.KeyPress -= new KeyPressEventHandler(Column1_KeyPress);
                if (grdItem.CurrentCell.OwningColumn.Name.Equals("Qty")) //Desired Column
                {
                    TextBox tb = e.Control as TextBox;
                    if (tb != null)
                    {
                        tb.KeyPress += new KeyPressEventHandler(Column1_KeyPress);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }

        private void Column1_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            //{
            //    e.Handled = true;
            //}
            if((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1))
            e.Handled=true;
            //else
            //{
            //    var product = TransDetail.FirstOrDefault(t => t.ProductID.Equals(Convert.ToInt32(row.Cells["ItemID"].Value)) && t.SL.Equals(Convert.ToInt32(row.Cells["SNO"].Value)));
            //    if (product != null)
            //    {
            //        product.Quantity = grdQty - 1;
            //        grdItem.Rows[row.Index].Cells["Qty"].Value = product.Quantity;
            //        grdItem.Rows[row.Index].Cells["Amount"].Value = product.AmountWithTax;
            //        CalculateTotal();
            //    }
            //}
        }

        private void CalculateTotal()
        {
            //  txtExcise.Text = string.Format("{0:0.00}", TransDetail.Where(t => !t.Void).Sum(t => t.Excise));
            //  txtFTAmount.Text = string.Format("{0:0.00}", TransDetail.Where(t => !t.Void).Sum(t => t.Amount));

            // txtSubTotal.Text = string.Format("{0:0.00}", TransDetail.Where(t => !t.Void).Sum(t => t.AmountWithTax));

            // txtDeliveryCharge.Text = "0.00";// string.Format("{0:0.00}", TransDetail.Where(t => !t.Void).Sum(t => t.));

            decimal deliveryCharge, fixedAmountDiscount, percentageAmountDiscount, calculateAmount;
            decimal.TryParse(txtDeliveryCharge.Text, out deliveryCharge);
            decimal.TryParse(txtFixedDiscount.Text, out fixedAmountDiscount);
            decimal.TryParse(txtPercentageDiscount.Text, out percentageAmountDiscount);
            txtSubTotal.Text = string.Format("{0:0.00}", TransDetail.Where(t => !t.Void).Sum(t => t.AmountWithoutTax));
            txtTaxTotal.Text = string.Format("{0:0.00}", TransDetail.Where(t => !t.Void).Sum(t => t.TaxTotal));
            calculateAmount = TransDetail.Where(t => !t.Void).Sum(t => t.AmountWithTax) + deliveryCharge;
            if (fixedAmountDiscount > 0)
                calculateAmount -= fixedAmountDiscount;
            else if (percentageAmountDiscount > 0)
                calculateAmount -= (calculateAmount * percentageAmountDiscount) / 100;
            txtTotal.Text = string.Format("{0:0.00}", calculateAmount);
            //  txtBalance.Text = string.Format("{0:0.00}", TransDetail.Where(t => !t.Void).Sum(t => t.Net));
            lblQty.Text = "Qty" + "-" + TransDetail.Where(t => !t.Void).Sum(t => t.Quantity).ToString();
            lblItem.Text = "Item" + "-" + TransDetail.Where(t => !t.Void).GroupBy(t => t.ProductID).Count().ToString();
        }
        private void button_Click(object sender, EventArgs e)
        {
            productflowLayoutPanel.Controls.Clear();
            int categoryID = Convert.ToInt32((sender as Button).Tag);

            using (Context context = new Context())
            {
                foreach (var item in context.Products.Where(t =>!t.Void && t.CategoryId.Equals(categoryID)))
                {
                    Button buttonproductNormal = new Button();
                    buttonproductNormal.Text = item.ID + "-" + item.ProductName;
                    buttonproductNormal.Name = item.ID.ToString();
                    buttonproductNormal.Font = new Font("Arial", 10f, FontStyle.Bold);
                    buttonproductNormal.BackColor = Color.Blue;
                    buttonproductNormal.ForeColor = Color.WhiteSmoke;
                    buttonproductNormal.Height = 60;
                    buttonproductNormal.Width = 150;
                    buttonproductNormal.Click += new EventHandler(buttonproduct_Click);
                    productflowLayoutPanel.Controls.Add(buttonproductNormal);
                }
            }
        }

        private void btnFastMoving_Click(object sender, EventArgs e)
        {
            productflowLayoutPanel.Controls.Clear();
            FastMovingItem();
        }

        private void txtClearAll_Click(object sender, EventArgs e)
        {
            ClearControl();
        }

        private void txtClear_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in this.grdItem.SelectedRows)
            {
                var itemToRemove = TransDetail.FirstOrDefault(t => t.ProductID.Equals(Convert.ToInt32(row.Cells["ItemID"].Value)) && t.SL.Equals(Convert.ToInt32(row.Cells["SNO"].Value)));
                if (itemToRemove != null)
                {
                    if (itemToRemove.ID == 0)
                    {
                        TransDetail.Remove(itemToRemove);
                        grdItem.Rows.Remove(row);
                        //if (grdItem.RowCount > 0)
                        //    grdItem.Rows[grdItem.RowCount - 1].Selected = true;
                    }
                    else
                    {
                        if (itemToRemove.Void)
                        {
                            MessageBox.Show("Already Deleted  !!", "Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            grdItem.ClearSelection();
                            return;
                        }
                        else
                        {
                            itemToRemove.Void = true;
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                            grdItem.ClearSelection();
                        }

                    }
                    CalculateTotal();

                    // grdItem.Rows.RemoveAt(row.Index);
                }
            }

        }

        private void GetInvoiceNumber()
        {

            try
            {
                using (Context context = new Context())
                {
                    if (context.TransactionMasters.Any())
                    {
                        //  tokenNO = context.ProductTransactions.Count(t => t.CreatedOn == DateTime.Now) + 1 ;
                        txtInvoice.Text = (context.TransactionMasters.Max(t => t.ID) + 1).ToString();
                        DateTime dt = DateTime.Now.Date;
                        var xx = context.TransactionMasters.Where(t => DbFunctions.TruncateTime(t.CreatedOn) == dt);
                        if (xx.Count() > 0)
                            tokenNumber = context.TransactionMasters.Where(t => DbFunctions.TruncateTime(t.CreatedOn) == dt).Max(t => t.TokenNumber) + 1;
                        else
                            tokenNumber = 1;
                    }
                    else
                    {
                        txtInvoice.Text = "1";
                        tokenNumber = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        public void ClearControl()
        {
            GetInvoiceNumber();
            TransDetail = new List<ProductTransaction>();
            TransMaster = new TransactionMaster();
            txtSearch.Text = string.Empty;
            grdItem.Rows.Clear();
            txtSubTotal.Text = string.Empty;
            txtDeliveryCharge.Text = string.Empty;
            txtPercentageDiscount.Text = string.Empty;
            txtFixedDiscount.Text = string.Empty;
            txtTaxTotal.Text = string.Empty;
            txtTotal.Text = string.Empty;
            txtPaidAmount.Text = string.Empty;
            txtBalance.Text = string.Empty;
            btnInvoiceCancel.Enabled = false;
            invoiceNumber = 0;
            cmbCustomer.SelectedIndex = 0;
        }

        private void txtOne_Click(object sender, EventArgs e)
        {
            txtSearch.Text += (sender as Button).Text;
        }

        private void txtMultiply_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSearch.Text))
                //if(grdItem.SelectedCells.Count > 0 && grdItem.Focus())
                if (grdItem.CurrentRow != null)
                {

                    var product = TransDetail.FirstOrDefault(t => t.ProductID.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["ItemID"].Value)) && t.SL.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["SNO"].Value)));
                    if (product != null)
                    {
                        product.Quantity = Convert.ToInt32(txtSearch.Text);
                        grdItem.CurrentRow.Cells["Qty"].Value = txtSearch.Text;
                        grdItem.CurrentRow.Cells["Amount"].Value = product.AmountWithTax;
                        //   grdItem.Rows[row.Index].Cells["Qty"].Value = txtSearch.Text;
                        // grdItem.Rows[row.Index].Cells["Amount"].Value = product.AmountWithTax;
                        CalculateTotal();
                    }
                }
        }

        private void txtAddition_Click(object sender, EventArgs e)
        {
            //if (grdItem.SelectedCells.Count > 0 && grdItem.Focus())
            if (grdItem.CurrentRow != null)
            {
                var product = TransDetail.FirstOrDefault(t => t.ProductID.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["ItemID"].Value)) && t.SL.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["SNO"].Value)));
                if (product != null)
                {
                    product.Quantity = Convert.ToInt32(grdItem.CurrentRow.Cells["Qty"].Value) + 1;
                    grdItem.CurrentRow.Cells["Qty"].Value = product.Quantity;
                    grdItem.CurrentRow.Cells["Amount"].Value = product.AmountWithTax;
                    CalculateTotal();
                }
            }
        }

        private void txtSubtraction_Click(object sender, EventArgs e)
        {
            //if (grdItem.SelectedCells.Count > 0 && grdItem.Focus())
            if (grdItem.CurrentRow != null)
            {
                int grdQty = Convert.ToInt32(grdItem.CurrentRow.Cells["Qty"].Value);
                if (grdQty > 1)
                {
                    var product = TransDetail.FirstOrDefault(t => t.ProductID.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["ItemID"].Value)) && t.SL.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["SNO"].Value)));
                    if (product != null)
                    {
                        product.Quantity = grdQty - 1;
                        grdItem.CurrentRow.Cells["Qty"].Value = product.Quantity;
                        grdItem.CurrentRow.Cells["Amount"].Value = product.AmountWithTax;
                        CalculateTotal();
                    }
                }
            }
        }

        public void SaveTransaction(string paymentMode,bool printReport=true, bool printSeperate=true)
        {
            try
            {
                if (TransDetail.Any())
                {
                    decimal deliveryCharge, fixedDiscount, percentageDiscount;
                    DateTime dt = DateTime.Now;
                    using (Context context = new Context())
                    {
                        TransMaster.CustomerID = ((KeyValuePair<int, string>)cmbCustomer.SelectedItem).Key;

                        DiscountType discountType = new DiscountType();
                        decimal.TryParse(txtFixedDiscount.Text, out fixedDiscount);
                        decimal.TryParse(txtPercentageDiscount.Text, out percentageDiscount);

                        if (fixedDiscount != 0 && percentageDiscount != 0)
                            discountType = DiscountType.FixedAswellAsPercentage;
                        else if (fixedDiscount != 0)
                            discountType = DiscountType.FixedRate;
                        else if (percentageDiscount != 0)
                            discountType = DiscountType.Percentage;
                        else
                            discountType = DiscountType.None;

                        decimal.TryParse(txtDeliveryCharge.Text, out deliveryCharge);
                        TransMaster.DeliveryCharge = deliveryCharge;
                        TransMaster.TokenNumber = tokenNumber;
                        TransMaster.DiscounFixedtAmount = fixedDiscount;
                        TransMaster.DiscountPercentageAmount = percentageDiscount;
                        TransMaster.DiscountType = (byte)discountType;
                        TransMaster.PaymentMode = paymentMode;
                        TransMaster.Remarks = txtRemarks.Text;
                        TransMaster.CreatedOn = dt;
                        TransMaster.CreatedBy = PointOfSale.Extension.GlobalData.UserIDName.Key;
                        context.TransactionMasters.Add(TransMaster);
                        TransMaster.ProductTransactions.AddRange(TransDetail);
                        //foreach (ProductTransaction item in TransDetail)
                        //{
                        //    item.PaymentMode = paymentMode;
                        //   // item.CustomerID = ((KeyValuePair<int, string>)cmbCustomer.SelectedItem).Key;
                        //    context.ProductTransactions.Add(item);
                        //}
                        context.SaveChanges();
                    }
                    if(printReport)
                    PrintKOT(printSeperate);

                    //will used it for other customer

                    //if (MessageBox.Show("Do you Want to print Report?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == System.Windows.Forms.DialogResult.Yes)
                    //{
                    //    using (PrintDialog p = new PrintDialog())
                    //    {
                    //        if (p.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    //        {
                    //            decimal discountAmount = 0;
                    //            decimal.TryParse(txtTotal.Text, out  discountAmount);
                    //            discountAmount -= TransDetail.Where(t => !t.Void).Sum(t => t.AmountWithTax) + deliveryCharge;
                    //            if (PointOfSale.Extension.GlobalData.PrintKOTorInvoice == (byte)PointOfSale.Extension.Invoice.InvoiceAswellAsKOT)
                    //            {
                    //                PrintKOT();
                    //                PrintInvoice(dt, deliveryCharge, discountAmount, paymentMode);
                    //            }
                    //            else if (PointOfSale.Extension.GlobalData.PrintKOTorInvoice == (byte)PointOfSale.Extension.Invoice.OnlyInvoice)
                    //                PrintInvoice(dt, deliveryCharge, discountAmount, paymentMode);
                    //            else
                    //                PrintKOT();
                    //        }
                    //    }
                    //}

                    ClearControl();
                }
                else
                {
                    MessageBox.Show("Please Add Product  !!", "Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    productTextBox.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message
                     + Environment.NewLine
                      + ex.StackTrace);
            }

        }

        public void UpdateTransaction(string paymentMode, bool printReport=true, bool printSeperate=true)
        {
            try
            {
                if (TransDetail.Any())
                {
                    DateTime dt;
                    decimal deliveryCharge, fixedDiscount, percentageDiscount;
                    using (Context context = new Context())
                    {
                        TransactionMaster tt = context.TransactionMasters.FirstOrDefault(t => t.ID.Equals(invoiceNumber));
                        tt.CustomerID = ((KeyValuePair<int, string>)cmbCustomer.SelectedItem).Key;
                        dt = tt.CreatedOn;

                        DiscountType discountType = new DiscountType();
                        decimal.TryParse(txtFixedDiscount.Text, out fixedDiscount);
                        decimal.TryParse(txtPercentageDiscount.Text, out percentageDiscount);

                        if (fixedDiscount != 0 && percentageDiscount != 0)
                            discountType = DiscountType.FixedAswellAsPercentage;
                        else if (fixedDiscount != 0)
                            discountType = DiscountType.FixedRate;
                        else if (percentageDiscount != 0)
                            discountType = DiscountType.Percentage;
                        else
                            discountType = DiscountType.None;

                        decimal.TryParse(txtDeliveryCharge.Text, out deliveryCharge);
                        tt.DeliveryCharge = deliveryCharge;
                        tt.DiscounFixedtAmount = fixedDiscount;
                        tt.DiscountPercentageAmount = percentageDiscount;
                        tt.DiscountType = (byte)discountType;
                        tt.PaymentMode = paymentMode;
                        tt.Remarks = txtRemarks.Text;
                        tt.ModifiedOn = DateTime.Now;
                        tt.ModifiedBy = PointOfSale.Extension.GlobalData.UserIDName.Key;
                        foreach (ProductTransaction item in TransDetail)
                        {
                            if (item.ID == 0)
                            {
                                item.TransactionMasterId = invoiceNumber;
                                context.ProductTransactions.Add(item);
                            }
                            else
                            {
                                ProductTransaction p = context.ProductTransactions.FirstOrDefault(t => t.TransactionMasterId.Equals(item.TransactionMasterId) && t.ID.Equals(item.ID));
                                if (p != null)
                                {
                                    p.Quantity = item.Quantity;
                                    p.Void = item.Void;
                                }
                            }
                        }
                        context.SaveChanges();
                    }
                    if(printReport)
                    PrintKOT(printSeperate);

                    //will used it for other customer

                    //if (MessageBox.Show("Do you Want to print Report?", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == System.Windows.Forms.DialogResult.OK)
                    //{
                    //    using (PrintDialog p = new PrintDialog())
                    //    {
                    //        decimal discountAmount = 0;
                    //        decimal.TryParse(txtTotal.Text, out  discountAmount);
                    //        var test = TransDetail.Where(t => !t.Void).Sum(t => t.AmountWithTax);
                    //        discountAmount -= TransDetail.Where(t => !t.Void).Sum(t => t.AmountWithTax) + deliveryCharge;
                    //        if (p.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    //        {
                    //            if (PointOfSale.Extension.GlobalData.PrintKOTorInvoice == (byte)PointOfSale.Extension.Invoice.InvoiceAswellAsKOT)
                    //            {
                    //                PrintKOT();
                    //                PrintInvoice(dt, deliveryCharge, discountAmount, paymentMode);
                    //            }
                    //            else if (PointOfSale.Extension.GlobalData.PrintKOTorInvoice == (byte)PointOfSale.Extension.Invoice.OnlyInvoice)
                    //                PrintInvoice(dt, deliveryCharge, discountAmount, paymentMode);
                    //            else
                    //                PrintKOT();
                    //        }
                    //    }
                    //}

                    ClearControl();
                }
                else
                {
                    MessageBox.Show("Please Add Product  !!", "Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    grdItem.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message
                     + Environment.NewLine
                      + ex.StackTrace);
            }

        }
        private void PrintInvoice(DateTime paymentDate, decimal deliveryCharge, decimal discountAmount, string paymentMode = "")
        {
            //POSApplication.Report.rptSinglePageInvoiceNew report = new POSApplication.Report.rptSinglePageInvoiceNew(TransDetail, txtInvoice.Text);
            //POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
            //report.PrintingSystem.StartPrint += Invoice_StartPrint;
            //report.Print();

            //POSApplication.Report.TaxInvoice report = new POSApplication.Report.TaxInvoice(TransDetail, ((KeyValuePair<int, string>)cmbCustomer.SelectedItem).Key, paymentMode, paymentDate,discountAmount, deliveryCharge);
            ////POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
            //report.PrintingSystem.StartPrint += Invoice_StartPrint;
            //report.ShowPreview();

            PointOfSale.rptSinglePageInvoiceNew report = new rptSinglePageInvoiceNew(TransDetail, ((KeyValuePair<int, string>)cmbCustomer.SelectedItem).Key, paymentMode, paymentDate, discountAmount, deliveryCharge);
            POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
            report.PrintingSystem.StartPrint += Invoice_StartPrint;
            report.ShowPreview();
        }

        private void PrintKOT(bool printSeperate)
        {
            if (printSeperate)
            {
                List<string> CounterName = TransDetail.Select(t => t.CounterName).Distinct().ToList();
                foreach (string counterName in CounterName)
                {
                    POSApplication.Report.rptKOT mainCounterKot = new POSApplication.Report.rptKOT(TransDetail.Where(t=>t.CounterName.Equals(counterName)).ToList(), TransMaster.CreatedOn, txtInvoice.Text, tokenNumber);
                    POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(mainCounterKot);
                    mainCounterKot.Print();
                   // mainCounterKot.PrintingSystem.StartPrint += KOT_StartPrint;
                   // mainCounterKot.ShowPreview();
                }
            }
            else
            {
                POSApplication.Report.rptKOT mainCounterKot = new POSApplication.Report.rptKOT(TransDetail, TransMaster.CreatedOn, txtInvoice.Text, tokenNumber);
                POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(mainCounterKot);
                mainCounterKot.Print();
               // mainCounterKot.PrintingSystem.StartPrint += KOT_StartPrint;
               // mainCounterKot.ShowPreview();
            }
           
        }
        private void KOT_StartPrint(object sender, DevExpress.XtraPrinting.PrintDocumentEventArgs e)
        {
            e.PrintDocument.PrinterSettings.Copies = PointOfSale.Extension.GlobalData.NoOfCopiesForKOT;
        }

        private void Invoice_StartPrint(object sender, DevExpress.XtraPrinting.PrintDocumentEventArgs e)
        {
            e.PrintDocument.PrinterSettings.Copies = PointOfSale.Extension.GlobalData.NoOfCopiesForInvoice;
        }
        private void btnCash_Click(object sender, EventArgs e)
        {
            if (invoiceNumber == 0)
                SaveTransaction("CASH");
            else
                UpdateTransaction("CASH");
        }
        // decimal receivedAmount = 0;
        private void btnCalculator(object sender, EventArgs e)
        {
            if (TransDetail.Any())
            {
                txtPaidAmount.TextChanged -= txtPaidAmount_TextChanged;
                decimal previousValue = 0;
                decimal presentValue = 0;
                decimal.TryParse(txtPaidAmount.Text, out previousValue);
                decimal.TryParse((sender as Button).Text, out presentValue);

                txtPaidAmount.Text = (previousValue + presentValue).ToString();
                int deliveryCharge = 0;
                int.TryParse(txtDeliveryCharge.Text, out deliveryCharge);
                txtBalance.Text = (previousValue + presentValue - TransDetail.Sum(t => t.AmountWithTax) - deliveryCharge).ToString();
                txtPaidAmount.TextChanged += txtPaidAmount_TextChanged;
            }
        }

        private void txtPaidAmount_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (TransDetail.Any())
                {
                    decimal localValue = 0;
                    decimal.TryParse((sender as TextBox).Text, out localValue);
                    int deliveryCharge = 0;
                    int.TryParse(txtDeliveryCharge.Text, out deliveryCharge);
                    txtBalance.Text = (localValue - TransDetail.Sum(t => t.AmountWithTax) - deliveryCharge).ToString();
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        private void txtPaidAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (txtPaidAmount.SelectedText != txtPaidAmount.Text && e.KeyChar == '.' && txtPaidAmount.Text.IndexOf('.') > -1))
            //    e.Handled = true;

            if (!TransDetail.Any())
                e.Handled = true;
            else if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                e.Handled = true;
        }
        private void btnPayment_Click(object sender, EventArgs e)
        {
            if (invoiceNumber == 0)
                SaveTransaction((sender as Button).Text);
            else
                UpdateTransaction((sender as Button).Text);
        }



        private void btnCustomer_Click(object sender, EventArgs e)
        {
            using (CustomerDialog dialog = new CustomerDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    using (Context context = new Context())
                    {
                        cmbCustomer.Items.Clear();
                        var x = context.Customers.OrderBy(t => t.ID).ToList().Select(t => new KeyValuePair<int, string>(t.ID, t.CustomerName));
                        foreach (var item in x)
                        {
                            cmbCustomer.Items.Add(item);
                        }
                        cmbCustomer.SelectedItem = dialog.keyValueCustomer;
                    }
                }

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTime.Text = string.Format("{0:h:mm:ss}", DateTime.Now);
        }

        private void btnInvoice_Click(object sender, EventArgs e)
        {

            using (InvoiceDialog inv = new InvoiceDialog())
            {
                if (inv.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    try
                    {
                        btnInvoiceCancel.Enabled = true;
                        invoiceNumber = 1;
                        txtInvoice.Text = invoiceNumber.ToString();
                        grdItem.Rows.Clear();
                        TransDetail = new List<ProductTransaction>();
                        TransMaster = new TransactionMaster();
                        using (Context context = new Context())
                        {
                            TransMaster = context.TransactionMasters.ToList().FirstOrDefault(t => t.ID.Equals(invoiceNumber));
                            cmbCustomer.SelectedItem = new KeyValuePair<int, string>(TransMaster.CustomerID, TransMaster.Customer.CustomerName);
                            txtDeliveryCharge.Text = TransMaster.DeliveryCharge.ToString();
                            tokenNumber = TransMaster.TokenNumber;
                            txtFixedDiscount.Text = TransMaster.DiscounFixedtAmount.ToString();
                            txtPercentageDiscount.Text = TransMaster.DiscountPercentageAmount.ToString();
                            // TransMaster.DiscountType = 1;
                            // TransMaster.PaymentMode = "";
                            //  tran.CreatedOn = DateTime.Now;
                            //  tran.CreatedBy = PointOfSale.Extension.GlobalData.UserIDName.Key;
                            txtRemarks.Text = TransMaster.Remarks;
                            List<ProductTransaction> productTransaction = context.ProductTransactions.Where(t => t.TransactionMasterId.Equals(inv.invoiceNumber) && !t.Void).ToList();
                            //List<ProductTransaction> productTransaction = TransMaster.ProductTransactions.Where(t => !t.Void).ToList();

                            foreach (var item in productTransaction)
                            {
                                // cmbCustomer.SelectedItem = new KeyValuePair<int, string>(item.CustomerID, item.Customer.CustomerName);
                                ProductTransaction tran = new ProductTransaction();
                                tran.ID = item.ID;
                                tran.ProductID = item.ProductID;
                                tran.Quantity = item.Quantity;
                                tran.SaleRate = item.SaleRate;
                                tran.SL = grdItem.RowCount + 1;
                                tran.FinalTax = item.FinalTax;// Math.Round(item.FinalTax, 2);
                                tran.TaxValue1 = item.TaxValue1;
                                tran.TaxValue2 = item.TaxValue2;
                                tran.TaxValue3 = item.TaxValue3;
                                tran.TaxValue4 = item.TaxValue4;
                                tran.TaxValue5 = item.TaxValue5;

                                tran.CounterName = item.CounterName;// context.Counters.FirstOrDefault(t => t.ID.Equals(p.CounterId)).Name;
                                tran.ProductName = item.Product.ProductName;
                                tran.UnitName = item.Product.Unit.Name;//.UnitName;
                                tran.TransactionMasterId = item.TransactionMasterId;
                                TransDetail.Add(tran);
                                grdItem.Rows.Add(tran.ProductID, tran.SL, tran.ProductName, tran.Quantity, tran.SaleRate, tran.FinalTax, tran.Total, tran.AmountWithTax);
                            }
                            CalculateTotal();
                            if (TransDetail.Count > 0)
                            {
                                grdItem.Rows[grdItem.RowCount - 1].Selected = true;
                                grdItem.FirstDisplayedScrollingRowIndex = grdItem.RowCount - 1;
                                grdItem.CurrentCell = grdItem.Rows[grdItem.RowCount - 1].Cells["Qty"];
                                //  
                                grdItem.BeginEdit(true);
                            }



                            //if (p != null)
                            //{
                            //    string taxId = p.TaxID;
                            //    string[] taxAllId;
                            //    ProductTransaction tran = new ProductTransaction();
                            //    TaxSetting taxSetting = new TaxSetting();
                            //    int id = 0;
                            //    if (!string.IsNullOrEmpty(taxId))
                            //    {
                            //        taxAllId = taxId.Split(',');
                            //        switch (taxAllId.Length)
                            //        {
                            //            case 1:
                            //                id = Convert.ToInt32(taxAllId[0]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                            //                tran.TaxName1 = taxSetting.TaxName;
                            //                tran.TaxValue1 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn1 == 1)  //1 Sale Rate
                            //                    taxValue = (p.SaleRate * tran.TaxValue1) / 100;
                            //                break;
                            //            case 2:
                            //                id = Convert.ToInt32(taxAllId[0]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                            //                tran.TaxName1 = taxSetting.TaxName;
                            //                tran.TaxValue1 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn1 == 1)
                            //                    taxValue = (p.SaleRate * tran.TaxValue1) / 100;

                            //                id = Convert.ToInt32(taxAllId[1]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                            //                tran.TaxName2 = taxSetting.TaxName;
                            //                tran.TaxValue2 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn2 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn2 == 1) //Tax1
                            //                    taxValue = taxValue + (tran.TaxValue2 * p.SaleRate) / 100;
                            //                else if (tran.TaxAppliedOn2 == 2)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue2) / 100;
                            //                }

                            //                break;
                            //            case 3:
                            //                id = Convert.ToInt32(taxAllId[0]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                            //                tran.TaxName1 = taxSetting.TaxName;
                            //                tran.TaxValue1 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn1 == 1)
                            //                    taxValue = (p.SaleRate * tran.TaxValue1) / 100;

                            //                id = Convert.ToInt32(taxAllId[1]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(id));
                            //                tran.TaxName2 = taxSetting.TaxName;
                            //                tran.TaxValue2 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn2 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn2 == 1) //Tax1
                            //                    taxValue = taxValue + (tran.TaxValue2 * p.SaleRate) / 100;
                            //                else if (tran.TaxAppliedOn2 == 2)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue2) / 100;
                            //                }


                            //                id = Convert.ToInt32(taxAllId[2]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(taxAllId[2]));
                            //                tran.TaxName3 = taxSetting.TaxName;
                            //                tran.TaxValue3 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn3 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn3 == 1) //Tax1
                            //                    taxValue = taxValue + (tran.TaxValue3 * p.SaleRate) / 100;
                            //                else if (tran.TaxAppliedOn3 == 2)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue3) / 100;
                            //                }
                            //                else if (tran.TaxAppliedOn3 == 3)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue3) / 100;
                            //                }

                            //                break;
                            //            case 4:
                            //                id = Convert.ToInt32(taxAllId[0]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(taxAllId[0]));
                            //                tran.TaxName1 = taxSetting.TaxName;
                            //                tran.TaxValue1 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn1 == 1)
                            //                    taxValue = (p.SaleRate * tran.TaxValue1) / 100;

                            //                id = Convert.ToInt32(taxAllId[1]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(taxAllId[1]));
                            //                tran.TaxName2 = taxSetting.TaxName;
                            //                tran.TaxValue2 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn2 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn2 == 1) //Tax1
                            //                    taxValue = taxValue + (tran.TaxValue2 * p.SaleRate) / 100;
                            //                else if (tran.TaxAppliedOn2 == 2)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue2) / 100;
                            //                }

                            //                id = Convert.ToInt32(taxAllId[2]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(taxAllId[2]));
                            //                tran.TaxName3 = taxSetting.TaxName;
                            //                tran.TaxValue3 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn3 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn3 == 1) //Tax1
                            //                    taxValue = taxValue + (tran.TaxValue3 * p.SaleRate) / 100;
                            //                else if (tran.TaxAppliedOn3 == 2)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue3) / 100;
                            //                }
                            //                else if (tran.TaxAppliedOn3 == 3)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue3) / 100;
                            //                }

                            //                id = Convert.ToInt32(taxAllId[3]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(taxAllId[3]));
                            //                tran.TaxName4 = taxSetting.TaxName;
                            //                tran.TaxValue4 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn4 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn4 == 1) //Tax1
                            //                    taxValue = taxValue + (tran.TaxValue4 * p.SaleRate) / 100;
                            //                else if (tran.TaxAppliedOn4 == 2)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue4) / 100;
                            //                }
                            //                else if (tran.TaxAppliedOn4 == 3)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue4) / 100;
                            //                }
                            //                else if (tran.TaxAppliedOn4 == 4)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue4) / 100;
                            //                }
                            //                break;

                            //            case 5:
                            //                id = Convert.ToInt32(taxAllId[0]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(taxAllId[0]));
                            //                tran.TaxName1 = taxSetting.TaxName;
                            //                tran.TaxValue1 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn1 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn1 == 1)
                            //                    taxValue = (p.SaleRate * tran.TaxValue1) / 100;

                            //                id = Convert.ToInt32(taxAllId[1]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(taxAllId[1]));
                            //                tran.TaxName2 = taxSetting.TaxName;
                            //                tran.TaxValue2 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn2 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn2 == 1) //Tax1
                            //                    taxValue = taxValue + (tran.TaxValue2 * p.SaleRate) / 100;
                            //                else if (tran.TaxAppliedOn2 == 2)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue2) / 100;
                            //                }
                            //                id = Convert.ToInt32(taxAllId[2]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(taxAllId[2]));
                            //                tran.TaxName3 = taxSetting.TaxName;
                            //                tran.TaxValue3 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn3 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn3 == 1) //Tax1
                            //                    taxValue = taxValue + (tran.TaxValue3 * p.SaleRate) / 100;
                            //                else if (tran.TaxAppliedOn3 == 2)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue3) / 100;
                            //                }
                            //                else if (tran.TaxAppliedOn3 == 3)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue3) / 100;
                            //                }

                            //                id = Convert.ToInt32(taxAllId[3]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(taxAllId[3]));
                            //                tran.TaxName4 = taxSetting.TaxName;
                            //                tran.TaxValue4 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn4 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn4 == 1) //Tax1
                            //                    taxValue = taxValue + (tran.TaxValue4 * p.SaleRate) / 100;
                            //                else if (tran.TaxAppliedOn4 == 2)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue4) / 100;
                            //                }
                            //                else if (tran.TaxAppliedOn4 == 3)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue4) / 100;
                            //                }
                            //                else if (tran.TaxAppliedOn4 == 4)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue4) / 100;
                            //                }

                            //                id = Convert.ToInt32(taxAllId[4]);
                            //                taxSetting = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(taxAllId[4]));
                            //                tran.TaxName5 = taxSetting.TaxName;
                            //                tran.TaxValue5 = taxSetting.TaxValue;
                            //                tran.TaxAppliedOn5 = taxSetting.TaxAppliedOn;
                            //                if (tran.TaxAppliedOn4 == 1) //Tax1
                            //                    taxValue = taxValue + (tran.TaxValue5 * p.SaleRate) / 100;
                            //                else if (tran.TaxAppliedOn5 == 2)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue5) / 100;
                            //                }
                            //                else if (tran.TaxAppliedOn5 == 3)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue5) / 100;
                            //                }
                            //                else if (tran.TaxAppliedOn5 == 4)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue5) / 100;
                            //                }
                            //                else if (tran.TaxAppliedOn5 == 5)
                            //                {
                            //                    taxValue += (taxValue * tran.TaxValue5) / 100;
                            //                }
                            //                break;
                            //            default:
                            //                break;
                            //        }
                            //    }

                            //    tran.ProductID = p.ID;
                            //    tran.Quantity = 1;
                            //    tran.SaleRate = p.SaleRate;
                            //    tran.SL = grdItem.RowCount + 1;
                            //    tran.FinalTax = Math.Round(taxValue, 2);
                            //    tran.CreatedOn = DateTime.Now;
                            //    tran.CreatedBy = PointOfSale.Extension.GlobalData.UserIDName.Key;
                            //    tran.CounterName = p.Counter.Name;// context.Counters.FirstOrDefault(t => t.ID.Equals(p.CounterId)).Name;
                            //    tran.ProductName = p.ProductName;
                            //    tran.UnitName = p.Category.Name;
                            //    tran.InvoiceNumber = Convert.ToInt32(txtInvoice.Text);
                            //    TransDetail.Add(tran);
                            //    grdItem.Rows.Add(tran.ProductID, tran.SL, p.ProductName, 1, p.SaleRate, tran.FinalTax, tran.Total, tran.Amount);
                            //    // grdItem.ClearSelection();
                            //    grdItem.Rows[grdItem.RowCount - 1].Selected = true;
                            //    grdItem.FirstDisplayedScrollingRowIndex = grdItem.RowCount - 1;
                            //    CalculateTotal();

                            //}
                        }
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }

            }
        }

        private void btnInvoiceCancel_Click(object sender, EventArgs e)
        {
            try
            {

                if (TransDetail.Any())
                {

                    if (MessageBox.Show("Are you Sure to Cancel This Invoice?", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == System.Windows.Forms.DialogResult.OK)
                    {
                        using (Context context = new Context())
                        {
                            TransactionMaster tt = context.TransactionMasters.FirstOrDefault(t => t.ID.Equals(invoiceNumber));
                            tt.Void = true;
                            tt.ModifiedOn = DateTime.Now;
                            tt.ModifiedBy = PointOfSale.Extension.GlobalData.UserIDName.Key;
                            foreach (ProductTransaction item in TransDetail)
                            {
                                ProductTransaction p = context.ProductTransactions.FirstOrDefault(t => t.TransactionMasterId.Equals(item.TransactionMasterId) && t.ID.Equals(item.ID));
                                if (p != null)
                                {
                                    p.Void = true;
                                }
                            }
                            context.SaveChanges();
                            MessageBox.Show("Invoice Cancel Successfully  !!", "Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        ClearControl();
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message
                     + Environment.NewLine
                      + ex.StackTrace);
            }
        }

        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!TransDetail.Any())
                e.Handled = true;
            else if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                e.Handled = true;
        }

        private void txtDeliveryCharge_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (TransDetail.Any())
                {
                    decimal deliveryCharge, fixedAmountDiscount, percentageAmountDiscount, calculateAmount;
                    decimal.TryParse(txtDeliveryCharge.Text, out deliveryCharge);
                    decimal.TryParse(txtFixedDiscount.Text, out fixedAmountDiscount);
                    decimal.TryParse(txtPercentageDiscount.Text, out percentageAmountDiscount);
                    txtTaxTotal.Text = string.Format("{0:0.00}", TransDetail.Where(t => !t.Void).Sum(t => t.TaxTotal));
                    calculateAmount = TransDetail.Where(t => !t.Void).Sum(t => t.AmountWithTax) + deliveryCharge;
                    if (fixedAmountDiscount > 0)
                        calculateAmount -= fixedAmountDiscount;
                    else if (percentageAmountDiscount > 0)
                        calculateAmount -= (calculateAmount * percentageAmountDiscount) / 100;
                    txtTotal.Text = string.Format("{0:0.00}", calculateAmount);
                    decimal paidAmout = 0;
                    decimal.TryParse(txtPaidAmount.Text, out paidAmout);
                    txtBalance.Text = (paidAmout - calculateAmount).ToString();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            try
            {

                if (TransDetail.Any())
                {
                    txtPercentageDiscount.TextChanged -= txtPercentageDiscount_TextChanged;
                    txtPercentageDiscount.Text = "0";
                    decimal discountCharge, TotalAmount;
                    decimal.TryParse(txtFixedDiscount.Text, out discountCharge);
                    decimal.TryParse(txtTotal.Text, out TotalAmount);
                    if (discountCharge > TotalAmount)
                    {
                        MessageBox.Show("Discount Can't be greater than Total Amount ");
                        txtFixedDiscount.Text = "0";
                        txtFixedDiscount.SelectAll();
                    }
                    else
                    {
                        decimal deliveryCharge = 0;
                        decimal.TryParse(txtDeliveryCharge.Text, out deliveryCharge);
                        txtTotal.Text = string.Format("{0:0.00}", TransDetail.Where(t => !t.Void).Sum(t => t.AmountWithTax) + deliveryCharge - discountCharge);
                        decimal paidAmout = 0;
                        decimal.TryParse(txtPaidAmount.Text, out paidAmout);
                        txtBalance.Text = (paidAmout - TransDetail.Where(t => !t.Void).Sum(t => t.AmountWithTax) - deliveryCharge + discountCharge).ToString();
                    }
                    txtPercentageDiscount.TextChanged += txtPercentageDiscount_TextChanged;

                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void txtPercentageDiscount_TextChanged(object sender, EventArgs e)
        {
            if (TransDetail.Any())
            {
                txtFixedDiscount.TextChanged -= txtDiscount_TextChanged;
                txtFixedDiscount.Text = "0";
                decimal discountPercentCharge;
                decimal.TryParse(txtPercentageDiscount.Text, out discountPercentCharge);
                if (discountPercentCharge > 100)
                {
                    MessageBox.Show("Exceeded Maximum Discount!!! ");
                    txtPercentageDiscount.Text = "0";
                    txtPercentageDiscount.SelectAll();
                }
                else
                {
                    decimal deliveryCharge, calculateAmount;

                    decimal.TryParse(txtDeliveryCharge.Text, out deliveryCharge);
                    calculateAmount = ((TransDetail.Where(t => !t.Void).Sum(t => t.AmountWithTax) + deliveryCharge) * discountPercentCharge) / 100;
                    txtTotal.Text = string.Format("{0:0.00}", TransDetail.Where(t => !t.Void).Sum(t => t.AmountWithTax) + deliveryCharge - calculateAmount);
                    decimal paidAmout = 0;
                    decimal.TryParse(txtPaidAmount.Text, out paidAmout);
                    txtBalance.Text = (paidAmout - TransDetail.Where(t => !t.Void).Sum(t => t.AmountWithTax) - deliveryCharge + calculateAmount).ToString();
                }
                txtFixedDiscount.TextChanged += txtDiscount_TextChanged;
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                int pID = 0;
                int.TryParse(txtSearch.Text, out pID);
                GetProductByCode(pID);
                txtSearch.Clear();
            }
            else
            {
                MessageBox.Show("Please enter Product Code");
                txtSearch.Focus();
            }
        }



        private void btnPrint_Click(object sender, EventArgs e)
        {
            using (InvoiceDialog inv = new InvoiceDialog())
            {
                if (inv.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    TransDetail = new List<ProductTransaction>();
                    TransMaster = new TransactionMaster();
                    using (Context context = new Context())
                    {
                        TransMaster = context.TransactionMasters.ToList().FirstOrDefault(t => t.ID.Equals(inv.invoiceNumber));
                        List<ProductTransaction> productTransaction = context.ProductTransactions.Where(t => t.TransactionMasterId.Equals(inv.invoiceNumber) && !t.Void).ToList();
                        foreach (var item in productTransaction)
                        {
                            ProductTransaction tran = new ProductTransaction();
                            tran.ID = item.ID;
                            tran.ProductID = item.ProductID;
                            tran.Quantity = item.Quantity;
                            tran.SaleRate = item.SaleRate;
                            tran.SL = TransDetail.Count + 1;
                            tran.FinalTax = item.FinalTax;// Math.Round(item.FinalTax, 2);
                            tran.TaxValue1 = item.TaxValue1;
                            tran.TaxValue2 = item.TaxValue2;
                            tran.TaxValue3 = item.TaxValue3;
                            tran.TaxValue4 = item.TaxValue4;
                            tran.TaxValue5 = item.TaxValue5;
                            tran.CounterName = item.CounterName;// context.Counters.FirstOrDefault(t => t.ID.Equals(p.CounterId)).Name;
                            tran.ProductName = item.Product.ProductName;
                            tran.UnitName = item.UnitName;
                            tran.TransactionMasterId = item.TransactionMasterId;
                            TransDetail.Add(tran);
                        }
                        using (PrintDialog p = new PrintDialog())
                        {
                            if (p.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                            {

                                decimal discountAmount = 0;
                                switch ((DiscountType)TransMaster.DiscountType)
                                {
                                    case DiscountType.FixedRate:
                                        discountAmount = TransMaster.DiscounFixedtAmount;
                                        break;
                                    case DiscountType.Percentage:
                                        discountAmount = ((TransDetail.Sum(t => t.AmountWithTax) + TransMaster.DeliveryCharge) * TransMaster.DiscountPercentageAmount) / 100;
                                        break;
                                    case DiscountType.None:
                                        break;
                                    default:
                                        break;
                                }
                                if (PointOfSale.Extension.GlobalData.PrintKOTorInvoice == (byte)PointOfSale.Extension.Invoice.InvoiceAswellAsKOT)
                                {
                                    PrintKOT(true);
                                    PrintInvoice(TransMaster.CreatedOn, TransMaster.DeliveryCharge, discountAmount, TransMaster.PaymentMode);
                                }
                                else if (PointOfSale.Extension.GlobalData.PrintKOTorInvoice == (byte)PointOfSale.Extension.Invoice.OnlyInvoice)
                                    PrintInvoice(TransMaster.CreatedOn, TransMaster.DeliveryCharge, discountAmount, TransMaster.PaymentMode);
                                else
                                    PrintKOT(true);
                            }
                        }

                        TransDetail = new List<ProductTransaction>();
                        TransMaster = new TransactionMaster();
                    }
                }
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtSearch.Text))
                {
                    int pID = 0;
                    int.TryParse(txtSearch.Text, out pID);
                    GetProductByCode(pID);
                    txtSearch.Clear();
                }
            }
        }

        private void lblTime_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(productTextBox.Text))
            //{
            //    using (Context context = new Context())
            //    {
            //        GetProductByName(productTextBox.Text);
            //    }
            //}
            //else
            //    MessageBox.Show("Please Enter Product Name first");
            //productTextBox.Clear();
            //productTextBox.Focus();
        }

        //private void productTextBox_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (e.KeyChar == 13)
        //    {
        //        if (!string.IsNullOrEmpty(productTextBox.Text))
        //        {
        //            btnOk.Focus();
        //        }
        //    }
        //}

        private void productTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //if (!string.IsNullOrEmpty(productTextBox.Text))
                //{
                //    btnOk.Focus();
                //}

                if (!string.IsNullOrEmpty(productTextBox.Text))
                {
                    using (Context context = new Context())
                    {
                        GetProductByName(productTextBox.Text);
                    }
                }
                else
                    MessageBox.Show("Please Enter Product Name first");
                productTextBox.Clear();
                productTextBox.Focus();
            }
        }

        private void grdItem_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                //   var x = e.RowIndex;
                // var y = grdItem.CurrentRow.Cells[e.ColumnIndex].Value;
                // var z = grdItem.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;

                var product = TransDetail.FirstOrDefault(t => t.ProductID.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["ItemID"].Value)) && t.SL.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["SNO"].Value)));
                if (product != null)
                {
                    product.Quantity = Convert.ToDecimal(grdItem.Rows[grdItem.CurrentRow.Index].Cells["Qty"].Value);
                    grdItem.Rows[e.RowIndex].Cells["Qty"].Value = product.Quantity;
                    grdItem.Rows[e.RowIndex].Cells["Amount"].Value = product.AmountWithTax;
                    CalculateTotal();
                }
            }
        }

        private void productTextBox_Enter(object sender, EventArgs e)
        {
            grdItem.ClearSelection();
        }

        private void grdItem_KeyDown(object sender, KeyEventArgs e)
        {
            bool isSelected = grdItem.SelectedCells.Count > 0 && grdItem.Focus();
            if (e.KeyCode == Keys.Right)
            {
                if (isSelected)
                {
                    var product = TransDetail.FirstOrDefault(t => t.ProductID.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["ItemID"].Value)) && t.SL.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["SNO"].Value)));
                    if (product != null)
                    {
                        decimal quantity = Convert.ToDecimal(grdItem.Rows[grdItem.CurrentRow.Index].Cells["Qty"].Value) + 1;
                        product.Quantity = quantity;
                        grdItem.CurrentRow.Cells["Amount"].Value = product.AmountWithTax;
                        grdItem.CurrentRow.Cells["Qty"].Value = quantity;
                        CalculateTotal();
                    }
                }
            }

            if (e.KeyCode == Keys.Left)
            {
                if (isSelected)
                {
                    decimal grdQty = Convert.ToDecimal(grdItem.CurrentRow.Cells["Qty"].Value);
                    if (grdQty > 1)
                    {
                        var product = TransDetail.FirstOrDefault(t => t.ProductID.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["ItemID"].Value)) && t.SL.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["SNO"].Value)));
                        if (product != null)
                        {
                            product.Quantity = grdQty - 1;
                            grdItem.CurrentRow.Cells["Qty"].Value = product.Quantity;
                            grdItem.CurrentRow.Cells["Amount"].Value = product.AmountWithTax;
                            CalculateTotal();
                        }
                    }
                }
            }

            if (e.KeyCode == Keys.F2)
            {
                if (isSelected)
                {
                    grdItem.CurrentCell = grdItem.CurrentRow.Cells["Qty"];
                    grdItem.BeginEdit(true);
                }
            }

            if (e.KeyCode == Keys.Delete)
            {
                if (isSelected)
                {

                    DataGridViewRow row = grdItem.CurrentRow;
                    var itemToRemove = TransDetail.FirstOrDefault(t => t.ProductID.Equals(Convert.ToInt32(row.Cells["ItemID"].Value)) && t.SL.Equals(Convert.ToInt32(row.Cells["SNO"].Value)));
                    if (itemToRemove != null)
                    {
                        if (itemToRemove.ID == 0)
                        {
                            TransDetail.Remove(itemToRemove);
                            grdItem.Rows.Remove(row);
                            //if (grdItem.RowCount > 0)
                            //    grdItem.Rows[grdItem.RowCount - 1].Selected = true;
                        }
                        else
                        {
                            if (itemToRemove.Void)
                            {
                                MessageBox.Show("Already Deleted  !!", "Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                grdItem.ClearSelection();
                                return;
                            }
                            else
                            {
                                itemToRemove.Void = true;
                                grdItem.CurrentRow.DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                                grdItem.ClearSelection();
                            }

                        }
                        CalculateTotal();

                        // grdItem.Rows.RemoveAt(row.Index);
                    }
                }
            }
        }

        public int tokenNumber { get; set; }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (invoiceNumber == 0)
                SaveTransaction((sender as Button).Text, false);
            else
                UpdateTransaction((sender as Button).Text, false);
        }

        private void btnFastKot_Click(object sender, EventArgs e)
        {
            if (invoiceNumber == 0)
                SaveTransaction((sender as Button).Text, false);
            else
                UpdateTransaction((sender as Button).Text, false);
        }

        private void btnSaman_Click(object sender, EventArgs e)
        {
            using (AddBalanceDialog aa = new AddBalanceDialog())
            {
                if (aa.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    GetProductNew(btnSaman.Text + "(" + aa.Description + ")", aa.Amount);
                }
            }
         
        }
    }
}
