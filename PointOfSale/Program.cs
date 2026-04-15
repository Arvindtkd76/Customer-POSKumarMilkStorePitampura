using PointOfSale.DataContext;
using PointOfSale.Extension;
using PointOfSale.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PointOfSale
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Application.Run(new testing());
            // return;
            if (ValidateProcess())
            {
                DateTime dt = DateTime.ParseExact("140230082025", "HHmmddMMyyyy", System.Globalization.CultureInfo.InvariantCulture);
                if (DateTime.Now >= dt)
                {
                    Application.Exit();
                    return;
                }
                else
                {
                    // if (PointOfSale.Extension.GlobalData.Validate())
                    Application.Run(new PointOfSale.frmLogin());
                }
            }
        }

        static bool ValidateProcess()
        {
            //if (SystemDetail.ValidateApp())
            //    return ValidateLoad();
            //else
            //{
            //    if (SendRequestForm.PickUserInformation())
                    return ValidateLoad();
            //}
            //return false;
        }

        static bool ValidateLoad()
        {
            using (Context context = new Context())
            {
                if (!context.Database.Exists())
                {
                    context.Database.Create();
                    context.Users.Add(new User { FullName = "Admin", UserName = "Admin", Password = "Admin@123", DateTime= DateTime.Now });
                    TaxSetting taxSetting = new TaxSetting();
                    taxSetting.TaxName = "GST";
                    taxSetting.TaxValue = 12;
                    taxSetting.TaxAppliedOn = (byte)Tax.SaleRate;
                    taxSetting.IsTaxApplied = true;
                    context.TaxSettings.Add(taxSetting);

                    for (int i = 0; i < 4; i++)
                    {
                        TaxSetting txt = new TaxSetting();
                        txt.TaxName = string.Empty;
                        txt.TaxValue = 0;
                        txt.TaxAppliedOn = 0;
                        txt.IsTaxApplied = false;
                        context.TaxSettings.Add(txt);
                    }

                    context.Settings.Add(new Setting
                    {
                        NoOfCopiesForKOT = 1,
                        NoOfCopiesForInvoice = 1,
                        PrintKOTorInvoice = (byte)Invoice.InvoiceAswellAsKOT,
                        EmailID = "chauhan_mbd@yahoo.com",
                        Password = "samsung@",
                        SendEmailTo = "pawancs82@gmail.com",
                        LastSentInvoiceNumber = 0,
                        LastSentInvoiceDateTime = DateTime.Now
                    });
                    context.Customers.Add(new Customer
                    {
                        CustomerName = "Cash",
                        Void = false,
                        DateTime = DateTime.Now
                    });

                    context.MessageApiCredentails.Add(new MessageApiCredential { ID = 1, Password = string.Empty, UserID = string.Empty, UserType = (byte)ApiUserType.Promotional });
                    context.MessageApiCredentails.Add(new MessageApiCredential { ID = 2, Password = string.Empty, UserID = string.Empty, UserType = (byte)ApiUserType.Transactional });
                    context.SaveChanges();
                }
            }
            GlobalData.LoadGlobalData();
            return true;
        }
    }
}
