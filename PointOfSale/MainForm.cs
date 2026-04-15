using PointOfSale.DataContext;
using PointOfSale.Extension;
using PointOfSale.Models;
using PointOfSale.Report;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Windows.Forms;


namespace PointOfSale
{
    public partial class MainForm : MetroFramework.Forms.MetroForm
    {
        static MainForm _instance;
        public static MainForm Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new MainForm();
                return _instance;
            }
        }

        public MetroFramework.Controls.MetroPanel MetroContainer
        {
            get { return mPanel; }
            set { mPanel = value; }
        }

        public MetroFramework.Controls.MetroLink MetroBack
        {
            get { return metroBack; }
            set { metroBack = value; }
        }

        public MainForm()
        {
            InitializeComponent();
            lblLogin.Text = string.Format("Welcome:  {0}", GlobalData.UserIDName.Value.ToUpper());
            this.StyleManager = metroStyleManager1;
        }


        public MetroFramework.Components.MetroStyleManager metroStyleManager
        {
            get { return metroStyleManager1; }
            set { metroStyleManager1 = value; }
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            metroBack.Visible = false;
            _instance = this;

            if (!pingBackgroundWorker.IsBusy)
            {
                pingBackgroundWorker.RunWorkerAsync();
            }
            //Text = string.Format("           {0}(Version - {1} [{3}]) Days Left {2}", "Point Of Sale", Application.ProductVersion, SystemDetail.DaysLeft, Microsoft.Win32.Registry.GetValue(SystemDetail.path, "MC", string.Empty).ToString());
            timer1.Start();
            
            ucDashboard uc = new ucDashboard();
            uc.Dock = DockStyle.Fill;
            mPanel.Controls.Add(uc);
            WindowState = FormWindowState.Maximized;
        }


        private void metroBack_Click(object sender, EventArgs e)
        {
            mPanel.Controls["ucDashboard"].BringToFront();
            metroBack.Visible = false;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            bool isEmailNotSend = false;

            //// if (MetroFramework.MetroMessageBox.Show(this, "Are you sure to Close Application?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == System.Windows.Forms.DialogResult.Yes)
            //{


            //    if (MessageBox.Show("Do you want to Send Email?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == System.Windows.Forms.DialogResult.Yes)
            //    {
            //        //Before sending mail, you have to first enable allow mail that use less secure sign in
            //        //Go To account Security and Enable it.
            //        try
            //        {
            //            using (MailMessage mm = new MailMessage(GlobalData.EmailID, GlobalData.EmailTo))
            //            {
            //                string body = string.Empty;
            //                using (Context context = new Context())
            //                {
            //                    // DateTime lastSendDateTime = context.TransactionMasters.
            //                    mm.Subject = "Summary:  " + "Collection between " + GlobalData.LastSendInvoiceDateTime + " To " + DateTime.Now;
            //                    body = " <table border=" + 1 + " cellpadding=" + 2 + " cellspacing=" + 2 + " width = " + 400 + "><tr bgcolor='#4da6ff'><th>Sale Summary</th></tr>";
            //                    //string s = "<tr bgcolor='#4da6ff'><th>#</th><th>Payment Mode</th><th>Total No. of Bills</th> <th>Total Amount </th></tr>";


            //                    List<CounterWise> CounterWise = (from tMaster in context.TransactionMasters
            //                                                     join pTransaction in context.ProductTransactions
            //                                                     on tMaster.ID equals pTransaction.TransactionMasterId
            //                                                     where tMaster.ID > GlobalData.LastSentInvoiceNumer
            //                                          && !tMaster.Void && !pTransaction.Void
            //                                                     group pTransaction by pTransaction.CounterName
            //                                                         into final
            //                                                         select new CounterWise
            //                                                         {
            //                                                             Name = final.Key,
            //                                                             Quantity = final.Sum(t => t.Quantity),
            //                                                             Amount = final.Sum(t => t.Quantity * t.SaleRate)
            //                                                         }).ToList();

            //                    List<UserWise> UserWise = (from tMaster in context.TransactionMasters
            //                                               join pTransaction in context.ProductTransactions
            //                                               on tMaster.ID equals pTransaction.TransactionMasterId
            //                                               where tMaster.ID > GlobalData.LastSentInvoiceNumer
            //                                               && !tMaster.Void && !pTransaction.Void
            //                                               group new { pTransaction, tMaster } by tMaster.CreatedBy
            //                                                   into final
            //                                                   select new UserWise
            //                                                   {
            //                                                       Name = context.Users.FirstOrDefault(t => t.UserID.Equals(final.Key)).UserName,
            //                                                       Amount = final.Sum(t => t.pTransaction.Quantity * t.pTransaction.SaleRate),
            //                                                   }).ToList();

            //                    List<PaymentModeWise> PaymentModeWise = (from tMaster in context.TransactionMasters
            //                                                             join pTransaction in context.ProductTransactions
            //                                                             on tMaster.ID equals pTransaction.TransactionMasterId
            //                                                             where tMaster.ID > GlobalData.LastSentInvoiceNumer
            //                                            && !tMaster.Void && !pTransaction.Void
            //                                                             group new { pTransaction, tMaster } by tMaster.PaymentMode
            //                                                                 into final
            //                                                                 select new PaymentModeWise
            //                                                                 {
            //                                                                     Name = final.Key,
            //                                                                     Amount = final.Sum(t => t.pTransaction.Quantity * t.pTransaction.SaleRate),
            //                                                                 }).ToList();
            //                    if (CounterWise != null && CounterWise.Count() > 0)
            //                    {
            //                        body += "<tr><td><table border='1' width='390'><tr><th>Counter</th><th>Qty</th><th>Amount</th></tr>";
            //                         decimal sum = 0;
            //                        foreach (CounterWise item in CounterWise)
            //                        {
            //                            sum += item.Amount;
            //                            body += "<tr><td>" + item.Name + "</td><td align='right'>" + item.Quantity + "</td><td align='right'>" + item.Amount + "</td></tr>";
            //                        }
            //                        body += "<tr><td colspan='3' align='right'><u>Total:</u>" + sum + "</td><tr></table></td></tr>";
            //                    }

            //                    if (UserWise != null && UserWise.Count() > 0)
            //                    {
            //                        body += "<tr><td><table border='1' width='390'><tr><th>User Name</th><th>Amount</th></tr>";
            //                        decimal sum = 0;
            //                        foreach (UserWise item in UserWise)
            //                        {
            //                            sum += item.Amount;
            //                            body += "<tr><td>" + item.Name + "</td><td align='right'>" + item.Amount + "</td></tr>";
            //                        }
            //                        body += "<tr><td colspan='3' align='right'><u>Total:</u>" + sum + "</td><tr></table></td></tr>";
            //                    }

            //                    if (PaymentModeWise != null && PaymentModeWise.Count() > 0)
            //                    {
            //                        body += "<tr><td><table border='1' width='390'><tr><th>Payment Mode</th><th>Amount</th></tr>";
            //                        decimal sum = 0;
            //                        foreach (PaymentModeWise item in PaymentModeWise)
            //                        {
            //                            sum += item.Amount;
            //                            body += "<tr><td>" + item.Name + "</td><td align='right'>" + item.Amount + "</td></tr>";
            //                        }
            //                        body += "<tr><td colspan='3' align='right'><u>Total:</u>" + sum + "</td><tr></table></td></tr>";
            //                    }
            //                    decimal totalSum = UserWise.Sum(t=>t.Amount);
            //                    if (totalSum > 0)
            //                        body += "<tr><td align='right'><b>Grand Total: " + totalSum + "</b></td></tr>";
            //                    body += "</table>";

            //                    List<DetailSummary> detail = (from tMaster in context.TransactionMasters
            //                                                  join pTransaction in context.ProductTransactions
            //                                                  on tMaster.ID equals pTransaction.TransactionMasterId
            //                                                  where tMaster.ID > GlobalData.LastSentInvoiceNumer
            //                   && !tMaster.Void && !pTransaction.Void
            //                                                  group pTransaction by new { pTransaction.CounterName, pTransaction.ProductID }
            //                                                      into final
            //                                                      select new DetailSummary
            //                                                      {
            //                                                          CounterName = final.Key.CounterName,
            //                                                          ProductName = context.Products.FirstOrDefault(t => t.ID.Equals(final.Key.ProductID)).ProductName,
            //                                                          Quantity = final.Sum(t => t.Quantity),
            //                                                          Amount = final.Sum(t => t.Quantity * t.SaleRate),
            //                                                      }).ToList();

            //                    decimal totalAmount = detail.Sum(t => t.Amount);
            //                    foreach (var item in detail)
            //                    {
            //                        item.PercentageAmount = (item.Amount * 100) / totalAmount;
            //                    }


            //                    if (detail != null && detail.Count() > 0)
            //                    {
            //                       decimal TotalAmount= detail.Sum(t => t.Amount);
            //                        body += "<hr><table border=" + 1 + " cellpadding=" + 2 + " cellspacing=" + 2 + " width = " + 400 + "><tr bgcolor='#4da6ff'><th colspan='4'>Detail Summary</th></tr>";
            //                        List<string> str = detail.Select(t=>t.CounterName).Distinct().ToList();
            //                        foreach (string item in str)
            //                        {
            //                            body += "<tr><td colspan='3'><u><b>" + item + "</b></u></td><td>%</td>";
            //                            decimal amount = 0;
            //                            foreach (var detailItem in detail.Where(t=>t.CounterName.Equals(item)))
            //                            {
            //                                amount += detailItem.Amount;
            //                                string percentageAmountTwoDecimalPlace = string.Format("{0:0.00}", detailItem.PercentageAmount);
            //                                body += "<tr><td>" + detailItem.ProductName + "</td><td align='right'>" + detailItem.Quantity + "</td><td align='right'>" + detailItem.Amount + "</td><td align='right'>" + percentageAmountTwoDecimalPlace + "</td></tr>";
            //                            }
            //                            body += "<tr><td colspan='4' align='right'><u>Total:</u>   " + amount + "</td></tr>";
            //                        }
            //                        body += "<tr><td colspan='4' align='right'><u><b>Grand Total:</u></b>    " + TotalAmount + "</td></tr></table>";
            //                    }
                               
            //                    mm.Body = body;

            //                    //if (fuAttachment.HasFile)
            //                    //{
            //                    //    string FileName = Path.GetFileName(fuAttachment.PostedFile.FileName);
            //                    //    mm.Attachments.Add(new Attachment(fuAttachment.PostedFile.InputStream, FileName));
            //                    //}
            //                    mm.IsBodyHtml = true;
            //                    mm.CC.Add(new MailAddress(GlobalData.EmailID));
            //                    mm.CC.Add(new MailAddress("nalin@aeropack.net.in"));
            //                    SmtpClient smtp = new SmtpClient();
            //                    smtp.Host = "smtp.mail.yahoo.com";
            //                    smtp.EnableSsl = true;
            //                    System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential(GlobalData.EmailID, GlobalData.Password);
            //                    smtp.UseDefaultCredentials = true;
            //                    smtp.Credentials = NetworkCred;
            //                    smtp.Port = 587;
            //                    smtp.Send(mm);
            //                    // ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Email sent.');", true);
            //                }
            //            }
            //        }
            //        catch (Exception ex)
            //        {
            //            isEmailNotSend = true;
            //            MessageBox.Show(ex.Message);
            //            // throw;
            //        }


            //    }
                if (!isEmailNotSend)
                {
                    using (PointOfSale.DataContext.Context context = new DataContext.Context())
                    {
                        PointOfSale.Models.Setting s = context.Settings.FirstOrDefault();
                        if (s != null)
                        {
                            s.NoOfCopiesForInvoice = GlobalData.NoOfCopiesForInvoice;
                            s.NoOfCopiesForKOT = GlobalData.NoOfCopiesForKOT;
                            s.PrintKOTorInvoice = GlobalData.PrintKOTorInvoice;
                            s.EmailID = GlobalData.EmailID;
                            s.Password = GlobalData.Password;
                            s.SendEmailTo = GlobalData.EmailTo;
                            var x = context.TransactionMasters.OrderByDescending(t => t.ID).FirstOrDefault();
                            if (x != null)
                            {
                                s.LastSentInvoiceDateTime = context.TransactionMasters.OrderByDescending(t => t.ID).FirstOrDefault().CreatedOn;
                                s.LastSentInvoiceNumber = context.TransactionMasters.Max(t => t.ID);
                            }
                            context.SaveChanges();
                        }
                    }
                }
            //}
            //if (MessageBox.Show("Do you want for End of the Day?", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.OK)
            //{
            //    if (MessageBox.Show("Are you sure for End of the Day?", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.OK)
            //    {
            //        // Do End of the Day Coding
            //    }
            //}

            Application.Exit();
        }

        private void pingBackgroundWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                Ping pingSender = new Ping();
                PingReply reply = pingSender.Send("subscriptionmanagment.com");
                if (reply.Status == IPStatus.Success)
                {
                    SystemDetail.WriteNewLog("SuccessFul Ping on " + DateTime.Now);
                    SystemDetail.PingServer();
                }
            }
            catch (Exception)
            {
                
                //throw;
            }
        }
        private void BulkInsertUpdate()
        {
            string m = Microsoft.Win32.Registry.GetValue(PointOfSale.SystemDetail.path, "MC", string.Empty).ToString();

            //var m = "9F";
            if (!string.IsNullOrWhiteSpace(m))
            {
                using (PointOfSale.DataContext.Context context = new DataContext.Context())
                {
                    DataTable dtbrand = new DataTable();
                    dtbrand.Columns.Add("ID", typeof(int));
                    dtbrand.Columns.Add("CompanyName", typeof(string));
                    dtbrand.Columns.Add("CompanyAddress", typeof(string));
                    dtbrand.Columns.Add("GSTNO", typeof(string));
                    var brand= from table1 in context.Brands.AsEnumerable()
                                  select table1;
                    foreach (var item1 in brand)
                    {
                        DataRow dr = dtbrand.NewRow();
                        dr["ID"] = item1.ID;
                        dr["CompanyName"] = item1.CompanyName;
                        dr["CompanyAddress"] = item1.CompanyAddress;
                        dr["GSTNO"] = item1.GSTNO;

                        dtbrand.Rows.Add(dr);
                    }

                    DataTable dtCategories = new DataTable();
                    dtCategories.Columns.Add("ID", typeof(int));
                    dtCategories.Columns.Add("Name", typeof(string));
                    dtCategories.Columns.Add("Void", typeof(bool));
                    
                    var categories = from table2 in context.Categories.AsEnumerable()
                                select table2;
                    foreach (var item2 in categories)
                    {
                        DataRow dr = dtCategories.NewRow();
                        dr["ID"] = item2.ID;
                        dr["Name"] = item2.Name;
                        dr["Void"] = item2.Void;
                        dtCategories.Rows.Add(dr);
                    }

                    DataTable dtSubCategories = new DataTable();
                    dtSubCategories.Columns.Add("ID", typeof(int));
                    dtSubCategories.Columns.Add("Name", typeof(string));
                    dtSubCategories.Columns.Add("Void", typeof(bool));
                    dtSubCategories.Columns.Add("CategoryId", typeof(int));
                    var subcategories = from table3 in context.SubCategories.AsEnumerable()
                                     select table3;

                    foreach (var item3 in subcategories)
                    {
                        DataRow dr = dtSubCategories.NewRow();
                        dr["ID"] = item3.ID;
                        dr["Name"] = item3.Name;
                        dr["Void"] = item3.Void;
                        dr["CategoryId"] = item3.CategoryId;
                        dtSubCategories.Rows.Add(dr);
                    }

                    DataTable dtSetting = new DataTable();
                    dtSetting.Columns.Add("ID", typeof(int));
                    dtSetting.Columns.Add("NoOfCopiesForInvoice", typeof(int));
                    dtSetting.Columns.Add("NoOfCopiesForKOT", typeof(int));
                    dtSetting.Columns.Add("PrintKOTorInvoice", typeof(int));
                    dtSetting.Columns.Add("EmailID", typeof(string));
                    dtSetting.Columns.Add("Password", typeof(string));
                    dtSetting.Columns.Add("SendEmailTo", typeof(string));
                    dtSetting.Columns.Add("LastSentInvoiceNumber", typeof(int));
                    dtSetting.Columns.Add("LastSentInvoiceDateTime", typeof(DateTime));

                    var setting = from table4 in context.Settings.AsEnumerable()
                                        select table4;

                    foreach (var item4 in setting)
                    {
                        DataRow dr = dtSetting.NewRow();
                        dr["ID"] = item4.ID;
                        dr["NoOfCopiesForInvoice"] = item4.NoOfCopiesForInvoice;
                        dr["NoOfCopiesForKOT"] = item4.NoOfCopiesForKOT;
                        dr["PrintKOTorInvoice"] = item4.PrintKOTorInvoice;
                        dr["EmailID"] = item4.EmailID;
                        dr["Password"] = item4.Password;
                        dr["SendEmailTo"] = item4.SendEmailTo;
                        dr["LastSentInvoiceNumber"] = item4.LastSentInvoiceNumber;
                        dr["LastSentInvoiceDateTime"] = item4.LastSentInvoiceDateTime;
                        dtSetting.Rows.Add(dr);
                    }

                    DataTable dtuser = new DataTable();
                    dtuser.Columns.Add("UserID", typeof(int));
                    dtuser.Columns.Add("FullName", typeof(string));
                    dtuser.Columns.Add("UserName", typeof(string));
                    dtuser.Columns.Add("Password", typeof(string));
                    dtuser.Columns.Add("Void", typeof(bool));
                    dtuser.Columns.Add("DateTime", typeof(DateTime));
                    var user = from table5 in context.Users.AsEnumerable()
                                  select table5;

                    foreach (var item5 in user)
                    {
                        DataRow dr = dtuser.NewRow();
                        dr["UserID"] = item5.UserID;
                        dr["FullName"] = item5.FullName;
                        dr["UserName"] = item5.UserName;
                        dr["Password"] = item5.Password;
                        dr["Void"] = item5.Void;
                        dr["DateTime"] = item5.DateTime;
                       
                        dtuser.Rows.Add(dr);
                    }

                    DataTable dtUnit = new DataTable();
                    dtUnit.Columns.Add("ID", typeof(int));
                    dtUnit.Columns.Add("Name", typeof(string));
                    dtUnit.Columns.Add("Void", typeof(bool));

                    var unit = from table6 in context.Units.AsEnumerable()
                                     select table6;
                    foreach (var item6 in unit)
                    {
                        DataRow dr = dtUnit.NewRow();
                        dr["ID"] = item6.ID;
                        dr["Name"] = item6.Name;
                        dr["Void"] = item6.Void;
                        dtUnit.Rows.Add(dr);
                    }

                    DataTable dtCounter = new DataTable();
                    dtCounter.Columns.Add("ID", typeof(int));
                    dtCounter.Columns.Add("Name", typeof(string));
                    dtCounter.Columns.Add("Void", typeof(bool));

                    var counter = from table7 in context.Counters.AsEnumerable()
                               select table7;
                    foreach (var item7 in counter)
                    {
                        DataRow dr = dtCounter.NewRow();
                        dr["ID"] = item7.ID;
                        dr["Name"] = item7.Name;
                        dr["Void"] = item7.Void;
                        dtCounter.Rows.Add(dr);
                    }

                    DataTable dtCustomer = new DataTable();
                    dtCustomer.Columns.Add("ID", typeof(int));
                    dtCustomer.Columns.Add("CustomerName", typeof(string));
                    dtCustomer.Columns.Add("Address", typeof(string));
                    dtCustomer.Columns.Add("Mobile", typeof(string));
                    dtCustomer.Columns.Add("CreditLimit", typeof(decimal));
                    dtCustomer.Columns.Add("Void", typeof(bool));
                    dtCustomer.Columns.Add("Image", typeof(bool));
                    dtCustomer.Columns.Add("Notes", typeof(string));
                    dtCustomer.Columns.Add("SmartCardSerialNumber", typeof(string));
                    dtCustomer.Columns.Add("OB", typeof(decimal));
                    dtCustomer.Columns.Add("CB", typeof(decimal));
                    dtCustomer.Columns.Add("CustomerType", typeof(int));
                    dtCustomer.Columns.Add("DateTime", typeof(DateTime));

                    var customer = from table8 in context.Customers.AsEnumerable()
                                  select table8;

                    foreach (var item8 in customer)
                    {
                        DataRow dr = dtCustomer.NewRow();
                        dr["ID"] = item8.ID;
                        dr["CustomerName"] = item8.CustomerName;
                        dr["Address"] = item8.Address;
                        dr["Mobile"] = item8.Mobile;
                        dr["CreditLimit"] = item8.CreditLimit;
                        dr["Void"] = item8.Void;
                        if (item8.Image==null)
                            dr["Image"] = DBNull.Value;
                        else
                            dr["Image"] = item8.Image;
                        dr["Notes"] = item8.Notes;
                        dr["SmartCardSerialNumber"] = item8.SmartCardSerialNumber;
                        dr["OB"] = item8.OB;
                        dr["CB"] = item8.CB;
                        dr["CustomerType"] = item8.CustomerType;
                        dr["DateTime"] = item8.DateTime;
                        dtCustomer.Rows.Add(dr);
                    }

                    DataTable dtVendor = new DataTable();
                    dtVendor.Columns.Add("ID", typeof(int));
                    dtVendor.Columns.Add("VendorName", typeof(string));
                    dtVendor.Columns.Add("Address", typeof(string));
                    dtVendor.Columns.Add("VendorMobile", typeof(string));
                    dtVendor.Columns.Add("Image", typeof(bool));
                    dtVendor.Columns.Add("Notes", typeof(string));

                    dtVendor.Columns.Add("Void", typeof(bool));
                    dtVendor.Columns.Add("GSTNumber", typeof(string));
                    dtVendor.Columns.Add("DealingPerson", typeof(string));
                    dtVendor.Columns.Add("DealingPersonMobile", typeof(string));
                    dtVendor.Columns.Add("DateTime", typeof(DateTime));
                    dtVendor.Columns.Add("IsSeller", typeof(bool));

                    var vendor = from table9 in context.Vendors.AsEnumerable()
                                   select table9;

                    foreach (var item9 in vendor)
                    {
                        DataRow dr = dtVendor.NewRow();
                        dr["ID"] = item9.ID;
                        dr["VendorName"] = item9.VendorName;
                        dr["Address"] = item9.Address;
                        dr["VendorMobile"] = item9.VendorMobile;
                        if (item9.Image == null)
                            dr["Image"] = DBNull.Value;
                        else
                            dr["Image"] = item9.Image;
                        dr["Notes"] = item9.Notes;

                        dr["Void"] = item9.Void;


                        dr["GSTNumber"] = item9.GSTNumber;
                        dr["DealingPerson"] = item9.DealingPerson;
                        dr["DealingPersonMobile"] = item9.DealingPersonMobile;
                        dr["DateTime"] = item9.DateTime;
                        dr["IsSeller"] = item9.IsSeller;
                       
                        dtVendor.Rows.Add(dr);
                    }

                    DataTable dtProduct = new DataTable();
                    dtProduct.Columns.Add("ID", typeof(int));
                    dtProduct.Columns.Add("ProductName", typeof(string));
                    dtProduct.Columns.Add("Image", typeof(bool));

                    dtProduct.Columns.Add("SaleRate", typeof(decimal));
                    dtProduct.Columns.Add("IsFastMovingItem", typeof(bool));
                    dtProduct.Columns.Add("Void", typeof(bool));

                    dtProduct.Columns.Add("TaxID", typeof(string));


                    dtProduct.Columns.Add("CounterId", typeof(int));
                    dtProduct.Columns.Add("UnitId", typeof(int));
                    dtProduct.Columns.Add("CategoryId", typeof(int));
                    dtProduct.Columns.Add("SubCategoryId", typeof(int));
                    dtProduct.Columns.Add("PurchaseRate", typeof(decimal));

                    dtProduct.Columns.Add("DateTime", typeof(DateTime));
                    dtProduct.Columns.Add("CaretValue", typeof(decimal));
                    dtProduct.Columns.Add("Colour", typeof(string));
                    dtProduct.Columns.Add("OrderValue", typeof(int));

                    var product = from table10 in context.Products.AsEnumerable()
                                 select table10;

                    foreach (var item10 in product)
                    {
                        DataRow dr = dtProduct.NewRow();
                        dr["ID"] = item10.ID;
                        dr["ProductName"] = item10.ProductName;
                        if (item10.Image == null)
                            dr["Image"] = DBNull.Value;
                        else
                            dr["Image"] = item10.Image;

                        dr["SaleRate"] = item10.SaleRate;
                        dr["IsFastMovingItem"] = item10.IsFastMovingItem;

                        dr["Void"] = item10.Void;

                        dr["TaxID"] = item10.TaxID;

                        if (item10.CounterId == null)
                            dr["CounterId"] = DBNull.Value;
                        else
                        dr["CounterId"] = item10.CounterId;

                        dr["UnitId"] = item10.UnitId;
                        dr["CategoryId"] = item10.CategoryId;
                        dr["SubCategoryId"] = item10.SubCategoryId;
                        dr["PurchaseRate"] = item10.PurchaseRate;

                        dr["DateTime"] = item10.DateTime;
                        dr["CaretValue"] = item10.CaretValue;
                        dr["Colour"] = item10.Colour;
                        dr["OrderValue"] = item10.OrderValue;
                       

                        dtProduct.Rows.Add(dr);
                    }

                    DataTable dtSellerProduct = new DataTable();
                    dtSellerProduct.Columns.Add("ID", typeof(int));
                    dtSellerProduct.Columns.Add("SellerID", typeof(int));
                    dtSellerProduct.Columns.Add("ProductID", typeof(int));
                    var sellerproduct = from table11 in context.SellerProducts.AsEnumerable()
                                  select table11;
                    foreach (var item11 in sellerproduct)
                    {
                        DataRow dr = dtSellerProduct.NewRow();
                        dr["ID"] = item11.ID;
                        dr["SellerID"] = item11.SellerID;
                        dr["ProductID"] = item11.ProductID;
                        dtSellerProduct.Rows.Add(dr);
                    }

                    DataTable dtGoodReceipt = new DataTable();
                    dtGoodReceipt.Columns.Add("ID", typeof(int));
                    dtGoodReceipt.Columns.Add("Date", typeof(DateTime));
                    dtGoodReceipt.Columns.Add("PurchaseRate", typeof(decimal));
                    dtGoodReceipt.Columns.Add("Quantity", typeof(int));
                    dtGoodReceipt.Columns.Add("Notes", typeof(string));
                    dtGoodReceipt.Columns.Add("Void", typeof(bool));
                    dtGoodReceipt.Columns.Add("ProductID", typeof(int));
                    dtGoodReceipt.Columns.Add("VendorID", typeof(int));
                    var GoodReceipt = from table12 in context.GoodReceipts.AsEnumerable()
                                        select table12;

                    foreach (var item12 in GoodReceipt)
                    {
                        DataRow dr = dtGoodReceipt.NewRow();
                        dr["ID"] = item12.ID;
                        dr["Date"] = item12.Date;
                        dr["PurchaseRate"] = item12.PurchaseRate;
                        dr["Quantity"] = item12.Quantity;
                        dr["Notes"] = item12.Notes;
                        dr["Void"] = item12.Void;
                        dr["ProductID"] = item12.ProductID;
                        dr["VendorID"] = item12.VendorID;
                        dtGoodReceipt.Rows.Add(dr);
                    }

                    DataTable dtSmartCard = new DataTable();
                    dtSmartCard.Columns.Add("ID", typeof(int));
                    dtSmartCard.Columns.Add("Datetime", typeof(DateTime));
                    dtSmartCard.Columns.Add("CardNumber", typeof(int));
                    dtSmartCard.Columns.Add("Amount", typeof(decimal));
                    dtSmartCard.Columns.Add("Remark", typeof(string));
                    dtSmartCard.Columns.Add("CustomerID", typeof(int));
                    dtSmartCard.Columns.Add("Void", typeof(bool));
                    dtSmartCard.Columns.Add("IsCredit", typeof(bool));
                    var SmartCard = from table13 in context.SmartCardTransactions.AsEnumerable()
                                      select table13;

                    foreach (var item13 in SmartCard)
                    {
                        DataRow dr = dtSmartCard.NewRow();
                        dr["ID"] = item13.ID;
                        dr["Datetime"] = item13.Datetime;
                        dr["CardNumber"] = item13.CardNumber;
                        dr["Amount"] = item13.Amount;
                        dr["Remark"] = item13.Remark;
                        dr["CustomerID"] = item13.CustomerID;
                        dr["Void"] = item13.Void;
                        dr["IsCredit"] = item13.IsCredit;
                        dtSmartCard.Rows.Add(dr);
                    }

                    string connection = @"Data Source=213.175.217.150; Initial Catalog=AaojeeOnlinePOS;User ID=aaojeeOnline;Password=aaojee@123#Online";
                    using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connection))
                    {
                        System.Data.SqlClient.SqlCommand com = null;
                        conn.Open();
                        ExecuteProcedure(com, conn, "@Brand", "BulkInsertUpdateBrand", dtbrand, m);
                        ExecuteProcedure(com, conn, "@Category", "BulkInsertUpdateCategories", dtCategories, m);
                        ExecuteProcedure(com, conn, "@SubCategory", "BulkInsertUpdateSubCategories", dtSubCategories, m);
                        ExecuteProcedure(com, conn, "@Setting", "BulkInsertUpdateSetting", dtSetting, m);
                        ExecuteProcedure(com, conn, "@User", "BulkInsertUpdateUser", dtuser, m);
                        ExecuteProcedure(com, conn, "@Unit", "BulkInsertUpdateUnit", dtUnit, m);
                        ExecuteProcedure(com, conn, "@Counter", "BulkInsertUpdateCounter", dtCounter, m);
                        ExecuteProcedure(com, conn, "@Customer", "BulkInsertUpdateCustomer", dtCustomer, m);
                        ExecuteProcedure(com, conn, "@Vendor", "BulkInsertUpdateVendor", dtVendor, m);
                        ExecuteProcedure(com, conn, "@Product", "BulkInsertUpdateProduct", dtProduct, m);
                        ExecuteProcedure(com, conn, "@SellerProduct", "BulkInsertUpdateSellerProduct", dtSellerProduct, m);
                        ExecuteProcedure(com, conn, "@GoodReceipt", "BulkInsertUpdateGoodReceipt", dtGoodReceipt, m);
                        ExecuteProcedure(com, conn, "@SmartCard", "BulkInsertUpdateSmartCard", dtSmartCard, m);
                    }

                  
                }

                //DataTable dtFifo = OnlineInsertUpdate.GetFifo();
                //DataTable dtProduct = OnlineInsertUpdate.GetProduct();
                //DataTable dtTransactionMaster = OnlineInsertUpdate.GetTransactionMaster();
                //DataTable dtTransactionDetail = OnlineInsertUpdate.GetTransactionDetail();

               
            }

        }
        private static void ExecuteProcedure(System.Data.SqlClient.SqlCommand comm, System.Data.SqlClient.SqlConnection conn, string inputParamter, string ProcedureName, System.Data.DataTable dt, string loginID)
        {
            comm = new System.Data.SqlClient.SqlCommand(ProcedureName, conn);
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue(inputParamter, dt);
            comm.Parameters.AddWithValue("@LoginID", loginID);
            comm.ExecuteNonQuery();
        }

        private void AutoBackupBackgroundWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            //if (true) // check for silent backup
            //{
            //    if (PointOfSale.SystemDetail.IsNetConnected)
            //        //BulkInsertUpdate();
            //}
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                //if (GetIdleTime() > Common.GlobalData.IdleLogOutTime * 60 * 1000)
                if (!AutoBackupBackgroundWorker.IsBusy)
                {
                    AutoBackupBackgroundWorker.RunWorkerAsync();
                    //LockWorkStation();
                    timer1.Interval = 5000;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

    }
}

