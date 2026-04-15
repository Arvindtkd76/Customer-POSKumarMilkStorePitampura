using PointOfSale.DataContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PointOfSale.Models;
using System.IO;
using System.Windows.Forms;
using System.Net.Mail;
using System.Data.Entity;
using PointOfSale.Report;

namespace PointOfSale.Extension
{
    public enum Tax : byte
    {
        SaleRate = 1,
        Tax1 = 2,
        Tax2 = 3,
        Tax3 = 4,
        Tax4 = 5,
        Tax5 = 6
    }

    public enum Invoice : byte
    {
        OnlyInvoice = 0,
        OnlyKOT = 1,
        InvoiceAswellAsKOT = 2
    }

    public enum ApiUserType
    {
        Promotional,
        Transactional
    }

    public enum DiscountType : byte
    {
        FixedRate,
        Percentage,
        FixedAswellAsPercentage,
        None
    }
    public static class GlobalData
    {
        public static List<TaxMaster> TaxValues { get; set; }
        public static KeyValuePair<int, string> UserIDName { get; set; }
        public static byte NoOfCopiesForInvoice { get; set; }
        public static byte NoOfCopiesForKOT { get; set; }
        public static byte PrintKOTorInvoice { get; set; }
        public static string EmailID { get; set; }
        public static string Password { get; set; }
        public static string EmailTo { get; set; }
       // public static DateTime LoginDateTime { get; set; }


        public static void SendMail(bool ShowConfirmation=true)
        {
            if (ShowConfirmation)
            {
                if (MessageBox.Show("Do you want to Send Email?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == System.Windows.Forms.DialogResult.Yes)
                    //Before sending mail, you have to first enable allow mail that use less secure sign in
                    //Go To account Security and Enable it.
                    Mail();
            }
            else
                Mail();
        }

        private static void Mail()
        {
            //Before sending mail, you have to first enable allow mail that use less secure sign in
            //Go To account Security and Enable it.
            bool isEmailNotSend = false;
            try
            {
                using (MailMessage mm = new MailMessage(GlobalData.EmailID, GlobalData.EmailTo))
                {
                    string body = string.Empty;
                    using (Context context = new Context())
                    {
                        // DateTime lastSendDateTime = context.TransactionMasters.
                        mm.Subject = "Summary:  " + "Collection between " + GlobalData.LastSendInvoiceDateTime + " To " + DateTime.Now;
                        body = " <table border=" + 1 + " cellpadding=" + 2 + " cellspacing=" + 2 + " width = " + 400 + "><tr bgcolor='#4da6ff'><th>Sale Summary</th></tr>";
                        //string s = "<tr bgcolor='#4da6ff'><th>#</th><th>Payment Mode</th><th>Total No. of Bills</th> <th>Total Amount </th></tr>";


                        List<CounterWise> CounterWise = (from tMaster in context.TransactionMasters
                                                         join pTransaction in context.ProductTransactions
                                                         on tMaster.ID equals pTransaction.TransactionMasterId
                                                         where tMaster.ID > GlobalData.LastSentInvoiceNumer
                                              && !tMaster.Void && !pTransaction.Void
                                                         group pTransaction by pTransaction.CounterName
                                                             into final
                                                             select new CounterWise
                                                             {
                                                                 Name = final.Key,
                                                                 Quantity = final.Sum(t => t.Quantity),
                                                                 Amount = final.Sum(t => t.Quantity * t.SaleRate)
                                                             }).ToList();

                        List<UserWise> UserWise = (from tMaster in context.TransactionMasters
                                                   join pTransaction in context.ProductTransactions
                                                   on tMaster.ID equals pTransaction.TransactionMasterId
                                                   where tMaster.ID > GlobalData.LastSentInvoiceNumer
                                                   && !tMaster.Void && !pTransaction.Void
                                                   group new { pTransaction, tMaster } by tMaster.CreatedBy
                                                       into final
                                                       select new UserWise
                                                       {
                                                           Name = context.Users.FirstOrDefault(t => t.UserID.Equals(final.Key)).UserName,
                                                           Amount = final.Sum(t => t.pTransaction.Quantity * t.pTransaction.SaleRate),
                                                       }).ToList();

                        List<PaymentModeWise> PaymentModeWise = (from tMaster in context.TransactionMasters
                                                                 join pTransaction in context.ProductTransactions
                                                                 on tMaster.ID equals pTransaction.TransactionMasterId
                                                                 where tMaster.ID > GlobalData.LastSentInvoiceNumer
                                                && !tMaster.Void && !pTransaction.Void
                                                                 group new { pTransaction, tMaster } by tMaster.PaymentMode
                                                                     into final
                                                                     select new PaymentModeWise
                                                                     {
                                                                         Name = final.Key,
                                                                         Amount = final.Sum(t => t.pTransaction.Quantity * t.pTransaction.SaleRate),
                                                                     }).ToList();
                        if (CounterWise != null && CounterWise.Count() > 0)
                        {
                            body += "<tr><td><table border='1' width='390'><tr><th>Counter</th><th>Qty</th><th>Amount</th></tr>";
                            decimal sum = 0;
                            foreach (CounterWise item in CounterWise)
                            {
                                sum += item.Amount;
                                body += "<tr><td>" + item.Name + "</td><td align='right'>" + item.Quantity + "</td><td align='right'>" + item.Amount + "</td></tr>";
                            }
                            body += "<tr><td colspan='3' align='right'><u>Total:</u>" + sum + "</td><tr></table></td></tr>";
                        }

                        if (UserWise != null && UserWise.Count() > 0)
                        {
                            body += "<tr><td><table border='1' width='390'><tr><th>User Name</th><th>Amount</th></tr>";
                            decimal sum = 0;
                            foreach (UserWise item in UserWise)
                            {
                                sum += item.Amount;
                                body += "<tr><td>" + item.Name + "</td><td align='right'>" + item.Amount + "</td></tr>";
                            }
                            body += "<tr><td colspan='3' align='right'><u>Total:</u>" + sum + "</td><tr></table></td></tr>";
                        }

                        if (PaymentModeWise != null && PaymentModeWise.Count() > 0)
                        {
                            body += "<tr><td><table border='1' width='390'><tr><th>Payment Mode</th><th>Amount</th></tr>";
                            decimal sum = 0;
                            foreach (PaymentModeWise item in PaymentModeWise)
                            {
                                sum += item.Amount;
                                body += "<tr><td>" + item.Name + "</td><td align='right'>" + item.Amount + "</td></tr>";
                            }
                            body += "<tr><td colspan='3' align='right'><u>Total:</u>" + sum + "</td><tr></table></td></tr>";
                        }
                        decimal totalSum = UserWise.Sum(t => t.Amount);
                        if (totalSum > 0)
                            body += "<tr><td align='right'><b>Grand Total: " + totalSum + "</b></td></tr>";
                        body += "</table>";

                        List<DetailSummary> detail = (from tMaster in context.TransactionMasters
                                                      join pTransaction in context.ProductTransactions
                                                      on tMaster.ID equals pTransaction.TransactionMasterId
                                                      where tMaster.ID > GlobalData.LastSentInvoiceNumer
                       && !tMaster.Void && !pTransaction.Void
                                                      group pTransaction by new { pTransaction.CounterName, pTransaction.ProductID }
                                                          into final
                                                          select new DetailSummary
                                                          {
                                                              CounterName = final.Key.CounterName,
                                                              ProductName = context.Products.FirstOrDefault(t => t.ID.Equals(final.Key.ProductID)).ProductName,
                                                              Quantity = final.Sum(t => t.Quantity),
                                                              Amount = final.Sum(t => t.Quantity * t.SaleRate),
                                                          }).ToList();

                        decimal totalAmount = detail.Sum(t => t.Amount);
                        foreach (var item in detail)
                        {
                            item.PercentageAmount = (item.Amount * 100) / totalAmount;
                        }


                        if (detail != null && detail.Count() > 0)
                        {
                            decimal TotalAmount = detail.Sum(t => t.Amount);
                            body += "<hr><table border=" + 1 + " cellpadding=" + 2 + " cellspacing=" + 2 + " width = " + 400 + "><tr bgcolor='#4da6ff'><th colspan='4'>Detail Summary</th></tr>";
                            List<string> str = detail.Select(t => t.CounterName).Distinct().ToList();
                            foreach (string item in str)
                            {
                                body += "<tr><td colspan='3'><u><b>" + item + "</b></u></td><td>%</td>";
                                decimal amount = 0;
                                foreach (var detailItem in detail.Where(t => t.CounterName.Equals(item)))
                                {
                                    amount += detailItem.Amount;
                                    string percentageAmountTwoDecimalPlace = string.Format("{0:0.00}", detailItem.PercentageAmount);
                                    body += "<tr><td>" + detailItem.ProductName + "</td><td align='right'>" + detailItem.Quantity + "</td><td align='right'>" + detailItem.Amount + "</td><td align='right'>" + percentageAmountTwoDecimalPlace + "</td></tr>";
                                }
                                body += "<tr><td colspan='4' align='right'><u>Total:</u>   " + amount + "</td></tr>";
                            }
                            body += "<tr><td colspan='4' align='right'><u><b>Grand Total:</u></b>    " + TotalAmount + "</td></tr></table>";
                        }

                        mm.Body = body;

                        //if (fuAttachment.HasFile)
                        //{
                        //    string FileName = Path.GetFileName(fuAttachment.PostedFile.FileName);
                        //    mm.Attachments.Add(new Attachment(fuAttachment.PostedFile.InputStream, FileName));
                        //}
                        mm.IsBodyHtml = true;
                        mm.CC.Add(new MailAddress(GlobalData.EmailID));
                        mm.CC.Add(new MailAddress("nalin@aeropack.net.in"));
                        SmtpClient smtp = new SmtpClient();
                        smtp.Host = "smtp.mail.yahoo.com";
                        smtp.EnableSsl = true;
                        System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential(GlobalData.EmailID, GlobalData.Password);
                        smtp.UseDefaultCredentials = true;
                        smtp.Credentials = NetworkCred;
                        smtp.Port = 587;
                        smtp.Send(mm);
                        // ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Email sent.');", true);
                    }
                }
            }
            catch
            {
                isEmailNotSend = true;
                //MessageBox.Show(ex.Message);
                // throw;
            }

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
        }
        public static void LoadGlobalData()
        {
            TaxValues = new List<TaxMaster>();
            using (Context context = new Context())
            {
                foreach (TaxSetting item in context.TaxSettings.Where(t => t.IsTaxApplied))
                {
                    TaxValues.Add(new TaxMaster
                    {
                        ID = item.ID,
                        IsTaxApplied = item.IsTaxApplied,
                        TaxAppliedOn = item.TaxAppliedOn,
                        TaxName = item.TaxName,
                        TaxValue = item.TaxValue
                    });
                }

                Setting s = context.Settings.FirstOrDefault();
                if (s != null)
                {
                    GlobalData.NoOfCopiesForInvoice = s.NoOfCopiesForInvoice;
                    GlobalData.NoOfCopiesForKOT = s.NoOfCopiesForKOT;
                    GlobalData.PrintKOTorInvoice = s.PrintKOTorInvoice;
                    GlobalData.EmailID = s.EmailID;
                    GlobalData.Password = s.Password;
                    GlobalData.EmailTo = s.SendEmailTo;
                    GlobalData.LastSendInvoiceDateTime = s.LastSentInvoiceDateTime;
                    GlobalData.LastSentInvoiceNumer= s.LastSentInvoiceNumber;
                }

            }
        }

        public static bool Validate()
        {
            try
            {
                if (File.Exists("devrpt.dll"))
                {
                    DateTime dt = Convert.ToDateTime(File.ReadAllText("devrpt.dll"));
                    if (dt > DateTime.Now)
                    {
                        return false;
                    }
                    else
                    {
                        using (StreamWriter w = new StreamWriter("devrpt.dll"))
                        {
                            w.Write(DateTime.Now);
                            return true;
                        }
                    }
                }
                else
                {
                    using (StreamWriter w = new StreamWriter("devrpt.dll"))
                    {
                        w.Write(DateTime.Now);
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }
        }


        public static DateTime LastSendInvoiceDateTime { get; set; }

        public static int LastSentInvoiceNumer { get; set; }
    }

    public class TaxMaster
    {
        public int ID { get; set; }
        public string TaxName { get; set; }
        public decimal TaxValue { get; set; }
        public bool IsTaxApplied { get; set; }
        public byte TaxAppliedOn { get; set; }
    }
}
