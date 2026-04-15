using System;
using System.Collections.Generic;
using POSApplication.Report;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Net.Mail;
using System.Net;
using PointOfSale.Models;
using PointOfSale.DataContext;
using System.Data.Entity;
using PointOfSale.Report;
namespace POSApplication.FormReport
{
    public partial class SaleSummary : Form
    {
        public SaleSummary()
        {
            InitializeComponent();
        }

        private void btnPriview_Click(object sender, System.EventArgs e)
        {
            grdTransAmount.Rows.Clear();
            if (dateTimePicker1.Value > dateTimePicker2.Value)
                MessageBox.Show("End Date Must be greater than Start Date");
            else
            {
                using (Context context = new Context())
                {

                    List<CounterWise> CounterWise = (from tMaster in context.TransactionMasters
                                       join pTransaction in context.ProductTransactions
                                       on tMaster.ID equals pTransaction.TransactionMasterId
                                       where DbFunctions.TruncateTime(tMaster.CreatedOn) >= dateTimePicker1.Value.Date
                                       && DbFunctions.TruncateTime(tMaster.CreatedOn) <= dateTimePicker2.Value.Date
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
                                   where DbFunctions.TruncateTime(tMaster.CreatedOn) >= dateTimePicker1.Value.Date
                                   && DbFunctions.TruncateTime(tMaster.CreatedOn) <= dateTimePicker2.Value.Date
                                   && !tMaster.Void && !pTransaction.Void
                                   group new { pTransaction, tMaster } by tMaster.CreatedBy
                                       into final
                                       select new UserWise
                                       {
                                           Name =context.Users.FirstOrDefault(t=>t.UserID.Equals(final.Key)).UserName,
                                           Amount = final.Sum(t => t.pTransaction.Quantity * t.pTransaction.SaleRate),
                                       }).ToList();

                    List<PaymentModeWise> PaymentModeWise = (from tMaster in context.TransactionMasters
                                          join pTransaction in context.ProductTransactions
                                          on tMaster.ID equals pTransaction.TransactionMasterId
                                          where DbFunctions.TruncateTime(tMaster.CreatedOn) >= dateTimePicker1.Value.Date
                                         && DbFunctions.TruncateTime(tMaster.CreatedOn) <= dateTimePicker2.Value.Date
                         && !tMaster.Void && !pTransaction.Void
                                          group new { pTransaction, tMaster } by tMaster.PaymentMode
                                              into final
                                              select new PaymentModeWise
                                              {
                                                  Name = final.Key,
                                                  Amount = final.Sum(t => t.pTransaction.Quantity * t.pTransaction.SaleRate),
                                              }).ToList();



                    POSApplication.Report.rptSaleSummery report = new Report.rptSaleSummery(CounterWise,UserWise,PaymentModeWise);
                    POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                    report.ShowPreview();
                    //report.Print();


                }
            }
        }

        private void btnsubmit_Click(object sender, System.EventArgs e)
        {
            grdTransAmount.Rows.Clear();
            if (dateTimePicker1.Value > dateTimePicker2.Value)
                MessageBox.Show("End Date Must be greater than Start Date");
            else
            {
                using (Context context = new Context())
                {

                    var CounterWise = (from tMaster in context.TransactionMasters
                                       join pTransaction in context.ProductTransactions
                                       on tMaster.ID equals pTransaction.TransactionMasterId
                                       where DbFunctions.TruncateTime(tMaster.CreatedOn) >= dateTimePicker1.Value.Date
                                       && DbFunctions.TruncateTime(tMaster.CreatedOn) <= dateTimePicker2.Value.Date
                            && !tMaster.Void && !pTransaction.Void
                                       group pTransaction by pTransaction.CounterName
                                           into final
                                           select new
                                           {
                                               CounterName = final.Key,
                                               Quantity = final.Sum(t => t.Quantity),
                                               Amont = final.Sum(t => t.Quantity * t.SaleRate)
                                           }).ToList();

                    var UserWise = from tMaster in context.TransactionMasters
                                   join pTransaction in context.ProductTransactions
                                   on tMaster.ID equals pTransaction.TransactionMasterId
                                   where DbFunctions.TruncateTime(tMaster.CreatedOn) >= dateTimePicker1.Value.Date
                                   && DbFunctions.TruncateTime(tMaster.CreatedOn) <= dateTimePicker2.Value.Date
                                   && !tMaster.Void && !pTransaction.Void
                                   group new { pTransaction, tMaster } by pTransaction.CounterName
                                       into final
                                       select new
                                       {
                                           CounterName = final.Key,
                                           Quantity = final.Sum(t => t.pTransaction.Quantity * t.pTransaction.SaleRate),
                                       };

                    var PaymentModeWise = from tMaster in context.TransactionMasters
                                          join pTransaction in context.ProductTransactions
                                          on tMaster.ID equals pTransaction.TransactionMasterId
                                          where DbFunctions.TruncateTime(tMaster.CreatedOn) >= dateTimePicker1.Value.Date
                                         && DbFunctions.TruncateTime(tMaster.CreatedOn) <= dateTimePicker2.Value.Date
                         && !tMaster.Void && !pTransaction.Void
                                          group new { pTransaction, tMaster } by tMaster.PaymentMode
                                              into final
                                              select new
                                              {
                                                  CounterName = final.Key,
                                                  Quantity = final.Sum(t => t.pTransaction.Quantity * t.pTransaction.SaleRate),
                                              };





                    var transactionMaster = context.TransactionMasters.Where(t => DbFunctions.TruncateTime(t.CreatedOn) >= dateTimePicker1.Value.Date && DbFunctions.TruncateTime(t.CreatedOn) <= dateTimePicker2.Value.Date && !t.Void).ToList();
                    if (transactionMaster != null && transactionMaster.Count() > 0)
                    {
                        int i = 0;
                        decimal sum = 0;
                        foreach (var tran in transactionMaster)
                        {
                            foreach (var item in context.ProductTransactions.Where(t => t.TransactionMasterId.Equals(tran.ID) && !t.Void).ToList())
                            {
                                grdTransAmount.Rows.Add(++i, item.Product.ProductName, item.Quantity, item.SaleRate, item.AmountWithTax);
                                sum += item.AmountWithTax;
                            }
                        }

                        if (i > 0)
                        {
                            grdTransAmount.Rows.Add();
                            grdTransAmount.Rows[grdTransAmount.RowCount - 1].Cells[1].Value = "Total Amount";
                            grdTransAmount.Rows[grdTransAmount.RowCount - 1].Cells[4].Value = sum;
                            grdTransAmount.Rows[grdTransAmount.RowCount - 1].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                            grdTransAmount.Rows[grdTransAmount.RowCount - 1].Cells[1].Style.ForeColor = Color.Blue;
                        }
                    }
                }
            }
        }

        private void button1_Click(object sender, System.EventArgs e)
        {
            //try
            //{
            // startDate = dateTimePicker1.Value;
            //  endDate = dateTimePicker2.Value;
            //dailysale = new System.Collections.Generic.List<TransactionDailySale>();
            //foreach (DataRow item in TransactionBL.GetTransactionAmountDailySaleByDateReport(startDate, endDate).Rows)
            //{
            //    TransactionDailySale t = new TransactionDailySale();
            //    t.description = item[1].ToString();
            //    t.qty = Convert.ToInt32(item[2]);
            //    t.rate = Convert.ToDecimal(item[3]);
            //    t.amount = Convert.ToDecimal(item[4]);
            //    t.category = Convert.ToString(item[5]);
            //    dailysale.Add(t);
            //}
            //  POSApplication.Report.rptSinglePageDailySale report = new Report.rptSinglePageDailySale(dailysale);
            //   POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
            //    MemoryStream mem = new MemoryStream();
            //    report.ExportToPdf(mem);
            //    mem.Seek(0, System.IO.SeekOrigin.Begin);
            //    Attachment att = new Attachment(mem, "TestReport.pdf", "application/pdf");
            //    MailMessage mail = new MailMessage();
            //    mail.Attachments.Add(att);
            //    mail.From = new MailAddress("hemant@gmail.com", "Someone");
            //    report.ExportOptions.Email.RecipientAddress = "chauhan_mbd@yahoo.com";
            //    report.ExportOptions.Email.RecipientName = "Abcd";
            //    mail.To.Add(new MailAddress(report.ExportOptions.Email.RecipientAddress,
            //        report.ExportOptions.Email.RecipientName));
            //    //report.ExportOptions.Email.Subject = "DAILY SALE";
            //    //mail.Subject = report.ExportOptions.Email.Subject;
            //    //mail.Body = "This is a test e-mail message sent by an application.";
            //    SmtpClient smtp = new SmtpClient("smtp.googlemail.com", 587);
            //    smtp.EnableSsl = true;
            //    smtp.Timeout = 10000;
            //    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            //    smtp.UseDefaultCredentials = false;
            //    smtp.Credentials = new System.Net.NetworkCredential("hemant@gmail.com", "9412637063");
            //    //MailMessage mm = new MailMessage("donotreply@domain.com", "destination@domain.com", "subject here", "my body");
            //    //MailMessage mm = new MailMessage("hemant@gmail.com", "chauhan_mbd@yahoo.com", "DAILY SALE", "This is a test e-mail message sent by an application.");
            //    //MailMessage mm = new MailMessage("devchauhan.chauhan09@gmail.com", "chauhan_mbd@yahoo.com", "DAILY SALE", "This is a test e-mail message sent by an application.");
            //    smtp.Send(mail);
            //    mem.Close();
            //    mem.Flush();
            //}
            //catch (Exception ex)
            //{
            //    //941237063 
            //    MessageBox.Show(this, "Error sending a report.\n" + ex.ToString());
            //}
            //btnTestConnection.Enabled = false;

            //MemoryStream mem = new MemoryStream();
            //report.ExportToPdf(mem);
            //mem.Seek(0, System.IO.SeekOrigin.Begin);
            //Attachment att = new Attachment(mem, "TestReport.pdf", "application/pdf");
            //SmtpClient ss = new SmtpClient("smtp.gmail.com", 587);

            //ss.EnableSsl = true;
            //ss.Timeout = 10000;
            //ss.DeliveryMethod = SmtpDeliveryMethod.Network;
            //ss.UseDefaultCredentials = false;
            //ss.Credentials = new NetworkCredential("akchauhanmbd100@gmail.com", "samsung@", "smtp.gmail.com");

            //MailMessage mm = new MailMessage("akchauhanmbd100@gmail.com", "akchauhanmbd100@gmail.com", "subject", "my body");
            //mm.Attachments.Add(att);
            ////mm.BodyEncoding = UTF8Encoding.UTF8;
            ////mm.DeliveryNotificationOptions = DeliveryNotificationOptions.OnSuccess;
            ////ss.SendCompleted += (s, b) =>
            ////{
            ////    ss.Dispose();
            ////    mm.Dispose();
            ////};
            //try
            //{
            //    ss.Send(mm);
            //    ss.Dispose();
            //    mm.Dispose();
            //    MessageBox.Show("Connection successfully");
            //}
            //catch (Exception ep)
            //{
            //    MessageBox.Show("Connection error: " + ep.Message, "Smtp Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            ////btnTestConnection.Enabled = true;

            //var fromAddress = new MailAddress("akchauhanmbd100@gmail.com", "Arvind");
            //var toAddress = new MailAddress("chauhan_mbd@yahoo.com", "Mr Test");
            //const string fromPassword = "samsung@";
            //const string subject = "test";
            //const string body = "HEY, LISTEN!";

            //var smtp = new SmtpClient
            //{
            //    Host = "smtp.gmail.com",
            //    Port = 587,
            //    EnableSsl = true,
            //    DeliveryMethod = SmtpDeliveryMethod.Network,
            //    UseDefaultCredentials = false,
            //    Credentials = new NetworkCredential(fromAddress.Address, fromPassword),
            //    Timeout = 20000
            //};

            //using (var message = new MailMessage(fromAddress, toAddress)
            //{
            //    Subject = subject,
            //    Body = body
            //})
            //{
            //    smtp.Send(message);
            //}
            //SmtpMail oMail = new SmtpMail("TryIt");
            //SmtpClient oSmtp = new SmtpClient();

            //// Your yahoo email address
            //oMail.From = "myid@yahoo.com";

            //// Set recipient email address
            //oMail.To = "support@emailarchitect.net";

            //// Set email subject
            //oMail.Subject = "test email from yahoo account";

            //// Set email body
            //oMail.TextBody = "this is a test email sent from c# project with yahoo.";

            //// Yahoo SMTP server address
            //SmtpServer oServer = new SmtpServer("smtp.mail.yahoo.com");

            //// For example: your email is "myid@yahoo.com", then the user should be "myid@yahoo.com"
            //oServer.User = "myid@yahoo.com";
            //oServer.Password = "yourpassword";

            //// Because yahoo deploys SMTP server on 465 port with implicit SSL connection.
            //// So we should change the port to 465.
            //oServer.Port = 465;

            //// detect SSL type automatically
            //oServer.ConnectType = SmtpConnectType.ConnectSSLAuto;

            //try
            //{
            //    Console.WriteLine("start to send email over SSL ...");
            //    oSmtp.SendMail(oServer, oMail);
            //    Console.WriteLine("email was sent successfully!");
            //}
            //catch (Exception ep)
            //{
            //    Console.WriteLine("failed to send email with the following error:");
            //    Console.WriteLine(ep.Message);
            //}

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
