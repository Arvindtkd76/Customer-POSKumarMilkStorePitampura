using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;
using System.IO;
using System.Data.SqlClient;
using PointOfSale.DataContext;
using System.Data.Sql;
using PointOfSale.Extension;
using PointOfSale.Models;
using POSApplication.FormReport;



namespace PointOfSale
{
    public partial class ucDashboard : MetroFramework.Controls.MetroUserControl
    {
        private SqlConnection conn;
        private SqlCommand command;
        public ucDashboard()
        {
            InitializeComponent();
            if (GlobalData.UserIDName.Value.Equals("Admin"))
            {
                using (Context context = new Context())
                {
                     var x = context.Products.FirstOrDefault();
                     if (x!=null)
                     {
                         layoutControlItem20.Visible = false;
                     }
                     else
                         layoutControlItem20.Visible = true;

                }
            }

            //size: 437, 354
            // PointOfSale.Extension.GlobalData.LoginDateTime = DateTime.Now;
            //  this.StyleManager = metroStyleManager1;
        }

        private void categoryMetroTile_Click(object sender, EventArgs e)
        {
            //if (!MainForm.Instance.MetroContainer.Controls.ContainsKey("ucCategory"))
            //{
            //    ucCategory uc = new ucCategory();
            //    uc.Dock = DockStyle.Fill;
            //    MainForm.Instance.MetroContainer.Controls.Add(uc);
            //}

            //MainForm.Instance.MetroContainer.Controls["ucCategory"].BringToFront();
            //MainForm.Instance.MetroBack.Visible = true;



            if (MainForm.Instance.MetroContainer.Controls.ContainsKey("ucCategory"))
            {
                MainForm.Instance.MetroContainer.Controls.RemoveByKey("ucCategory");
            }

            ucCategory uc = new ucCategory();
            uc.Dock = DockStyle.Fill;
            MainForm.Instance.MetroContainer.Controls.Add(uc);
            MainForm.Instance.MetroContainer.Controls["ucCategory"].BringToFront();
            MainForm.Instance.MetroBack.Visible = true;
           



        }

        private void productMetroTile_Click(object sender, EventArgs e)
        {
            if (MainForm.Instance.MetroContainer.Controls.ContainsKey("ucProduct"))
            {
                MainForm.Instance.MetroContainer.Controls.RemoveByKey("ucProduct");
            }

            ucProduct uc = new ucProduct();
            uc.Dock = DockStyle.Fill;
            MainForm.Instance.MetroContainer.Controls.Add(uc);
            MainForm.Instance.MetroContainer.Controls["ucProduct"].BringToFront();
            MainForm.Instance.MetroBack.Visible = true;
        }

        private void customerMetroTile_Click(object sender, EventArgs e)
        {
            //if (!MainForm.Instance.MetroContainer.Controls.ContainsKey("ucCustomer"))
            //{
            //    ucCustomer uc = new ucCustomer();
            //    uc.Dock = DockStyle.Fill;
            //    MainForm.Instance.MetroContainer.Controls.Add(uc);
            //}

            //MainForm.Instance.MetroContainer.Controls["ucCustomer"].BringToFront();
            //MainForm.Instance.MetroBack.Visible = true;

            if (MainForm.Instance.MetroContainer.Controls.ContainsKey("ucCustomer"))
            {
                MainForm.Instance.MetroContainer.Controls.RemoveByKey("ucCustomer");
            }

            ucCustomer uc = new ucCustomer();
            uc.Dock = DockStyle.Fill;
            MainForm.Instance.MetroContainer.Controls.Add(uc);
            MainForm.Instance.MetroContainer.Controls["ucCustomer"].BringToFront();
            MainForm.Instance.MetroBack.Visible = true;




        }

        private void transactionMetroTile_Click(object sender, EventArgs e)
        {
            //DesingTouch d = new DesingTouch();
            //d.ShowDialog();
            //if (!MainForm.Instance.MetroContainer.Controls.ContainsKey("ucProduct"))
            //{
            //    ucProduct uc = new ucProduct();
            //    uc.Dock = DockStyle.Fill;
            //    MainForm.Instance.MetroContainer.Controls.Add(uc);
            //}

            //MainForm.Instance.MetroContainer.Controls["ucProduct"].BringToFront();
            //MainForm.Instance.MetroBack.Visible = true;
            //if (!MainForm.Instance.MetroContainer.Controls.ContainsKey("ucVendor"))
            //{
            //    ucVendor uc = new ucVendor();
            //    uc.Dock = DockStyle.Fill;
            //    MainForm.Instance.MetroContainer.Controls.Add(uc);
            //}

            //MainForm.Instance.MetroContainer.Controls["ucVendor"].BringToFront();
            //MainForm.Instance.MetroBack.Visible = true;


            if (MainForm.Instance.MetroContainer.Controls.ContainsKey("ucVendor"))
            {
                MainForm.Instance.MetroContainer.Controls.RemoveByKey("ucVendor");
            }

            ucVendor uc = new ucVendor();
            uc.Dock = DockStyle.Fill;
            MainForm.Instance.MetroContainer.Controls.Add(uc);
            MainForm.Instance.MetroContainer.Controls["ucVendor"].BringToFront();
            MainForm.Instance.MetroBack.Visible = true;




        }

        private void metroTile16_Click(object sender, EventArgs e)
        {
            //if (PasswordDialog.ValidatePassword(string.Format("Y@{0:MMM}%ab{0:dd}", DateTime.Now)))
            //{
            //foreach (Form item in Application.OpenForms.OfType<Form>().Where(t => t.Name != "VBetMainForm").ToList())
            //{
            //    item.Close();
            //}
            //if (MainForm.Instance.MetroContainer.Controls.ContainsKey("ucSetting"))
            //{
            //    MainForm.Instance.MetroContainer.Controls.RemoveByKey("ucSetting");
            //}

            //ucSetting uc = new ucSetting();
            //uc.Dock = DockStyle.Fill;
            //MainForm.Instance.MetroContainer.Controls.Add(uc);
            //MainForm.Instance.MetroContainer.Controls["ucSetting"].BringToFront();
            //MainForm.Instance.MetroBack.Visible = true;

            //UIMethods.DisplayForm(this, new SettingsForm(), true);
            //}
            POSApplication.FormReport.DebitReportNew t = new POSApplication.FormReport.DebitReportNew();
            t.ShowDialog();

          
        }

        private void metroTile14_Click(object sender, EventArgs e)
        {
            //SaveDataToDatabase s = new SaveDataToDatabase();
            //s.Show();
            //  NewLogin newlogin = new NewLogin();
            // newlogin.Show();
            //NewTransaction tran = new NewTransaction();
            //tran.ShowDialog();
            SellerProductBind scr = new SellerProductBind();
            scr.Show();
        }

        private void settingMetroTile_Click(object sender, EventArgs e)
        {
            POSApplication.FormReport.DuePaySummary d = new POSApplication.FormReport.DuePaySummary();
            d.ShowDialog();
           


        }

        private void metroTile15_Click(object sender, EventArgs e)
        {
            if (MainForm.Instance.MetroContainer.Controls.ContainsKey("ucSubCategory"))
            {
                MainForm.Instance.MetroContainer.Controls.RemoveByKey("ucSubCategory");
            }

            ucSubCategory uc = new ucSubCategory();
            uc.Dock = DockStyle.Fill;
            MainForm.Instance.MetroContainer.Controls.Add(uc);
            MainForm.Instance.MetroContainer.Controls["ucSubCategory"].BringToFront();
            MainForm.Instance.MetroBack.Visible = true;
        }

        private void metroTile6_Click(object sender, EventArgs e)
        {

            //MetroStyle m = new MetroStyle();
            //m.ShowDialog();
        }

        //private void metroTile5_Click(object sender, EventArgs e)
        //{
        //    //SmartCardReader scr = new SmartCardReader();
        //    //scr.Show();
        //    //PromotionalMessage m = new PromotionalMessage();
        //    //m.ShowDialog();
        //    //GoodsReceiptNew scr = new GoodsReceiptNew();
        //    //scr.Show();
        //}

        private void todayCollectionMetroTile_Click(object sender, EventArgs e)
        {
            POSApplication.FormReport.DetailReportNew t = new POSApplication.FormReport.DetailReportNew();
            t.ShowDialog();
            //POSApplication.FormReport.TODAYSCOLLECTION t = new POSApplication.FormReport.TODAYSCOLLECTION();
            //t.ShowDialog();
        }

        private void dailySaleMetroTile_Click(object sender, EventArgs e)
        {

            //POSApplication.FormReport.SaleSummary d = new POSApplication.FormReport.SaleSummary();
            //d.ShowDialog();
            //POSApplication.FormReport.DAYILYSALE d = new POSApplication.FormReport.DAYILYSALE();
            //d.ShowDialog();
            POSApplication.FormReport.SaleSummaryNew d = new POSApplication.FormReport.SaleSummaryNew();
            d.ShowDialog();
        }

        private void metroTile13_Click(object sender, EventArgs e)
        {
            //TransactionalMessageSetting t = new TransactionalMessageSetting();
            //t.ShowDialog();

            //GoodsIssue t = new GoodsIssue();
            //t.Show();
            if (MainForm.Instance.MetroContainer.Controls.ContainsKey("ucGoodsReceipt"))
            {
                MainForm.Instance.MetroContainer.Controls.RemoveByKey("ucGoodsReceipt");
            }

            ucGoodsReceipt uc = new ucGoodsReceipt();
            uc.Dock = DockStyle.Fill;
            MainForm.Instance.MetroContainer.Controls.Add(uc);
            MainForm.Instance.MetroContainer.Controls["ucGoodsReceipt"].BringToFront();
            MainForm.Instance.MetroBack.Visible = true;
        }

        //private void metroTile1_Click(object sender, EventArgs e)
        //{

            ////Before sending mail, you have to first enable allow mail that use less secure sign in
            ////Go To account Security and Enable it.
            //try
            //{
            //    using (MailMessage mm = new MailMessage("chauhan_mbd@yahoo.com", "pawancs82@gmail.com"))
            //    {
            //        mm.Subject = "testing is done final";
            //        mm.Body = "Hello g, how are you?";

            //        //if (fuAttachment.HasFile)
            //        //{
            //        //    string FileName = Path.GetFileName(fuAttachment.PostedFile.FileName);
            //        //    mm.Attachments.Add(new Attachment(fuAttachment.PostedFile.InputStream, FileName));
            //        //}
            //        mm.IsBodyHtml = false;
            //        mm.CC.Add(new MailAddress("chauhan_mbd@yahoo.com"));
            //        SmtpClient smtp = new SmtpClient();
            //        smtp.Host = "smtp.mail.yahoo.com";
            //        smtp.EnableSsl = true;
            //        System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential("chauhan_mbd@yahoo.com", "samsung@");
            //        smtp.UseDefaultCredentials = true;
            //        smtp.Credentials = NetworkCred;
            //        smtp.Port = 587;
            //        smtp.Send(mm);
            //        // ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Email sent.');", true);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //    // throw;
            //}
            //try
            //{
            //    MailMessage mail = new MailMessage();
            //    SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");

            //    mail.From = new MailAddress("pawancs82@gmail.com");
            //    mail.To.Add("chauhan_mbd@yahoo.com ");
            //    mail.Subject = "Testing Point of Sale Application";
            //    mail.Body = "Hello Dear, How are you";

            //    SmtpServer.Port = 587;
            //    SmtpServer.Credentials = new System.Net.NetworkCredential("pawancs82@gmail.com", "jaggubhai1");
            //    SmtpServer.EnableSsl = true;

            //    SmtpServer.Send(mail);
            //    MessageBox.Show("mail Send");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}

        //}

//       Public string GetIp()
//{
//string ip = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
//        if (string.IsNullOrEmpty(ip))
//        {
//            ip = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
//        }
//        return ip;
        //}  

       
        private void GoodRecieptMetroTile_Click(object sender, EventArgs e)
        {

            //if (MainForm.Instance.MetroContainer.Controls.ContainsKey("ucGoodsReceipt"))
            //{
            //    MainForm.Instance.MetroContainer.Controls.RemoveByKey("ucGoodsReceipt");
            //}

            //ucGoodsReceipt uc = new ucGoodsReceipt();
            //uc.Dock = DockStyle.Fill;
            //MainForm.Instance.MetroContainer.Controls.Add(uc);
            //MainForm.Instance.MetroContainer.Controls["ucGoodsReceipt"].BringToFront();
            //MainForm.Instance.MetroBack.Visible = true;

            //if (!MainForm.Instance.MetroContainer.Controls.ContainsKey("ucGoodsReceipt"))
            //{
            //    ucGoodsReceipt uc = new ucGoodsReceipt();
            //    uc.Dock = DockStyle.Fill;
            //    MainForm.Instance.MetroContainer.Controls.Add(uc);
            //}

            //MainForm.Instance.MetroContainer.Controls["ucGoodsReceipt"].BringToFront();
            //MainForm.Instance.MetroBack.Visible = true;
            POSApplication.FormReport.IssueReceiptSummary t = new POSApplication.FormReport.IssueReceiptSummary();
            t.ShowDialog();
        }

        private void VendorMetroTile_Click(object sender, EventArgs e)
        {
            //if (!MainForm.Instance.MetroContainer.Controls.ContainsKey("ucVendor"))
            //{
            //    ucVendor uc = new ucVendor();
            //    uc.Dock = DockStyle.Fill;
            //    MainForm.Instance.MetroContainer.Controls.Add(uc);
            //}

            //MainForm.Instance.MetroContainer.Controls["ucVendor"].BringToFront();
            //MainForm.Instance.MetroBack.Visible = true;
            GoodsIssue t = new GoodsIssue();
            t.ShowDialog();
        }

        //private void metroTile2_Click(object sender, EventArgs e)
        //{
        //    //if (!MainForm.Instance.MetroContainer.Controls.ContainsKey("ucGoodsReceiptList"))
        //    //{
        //    //    ucGoodsReceiptList uc = new ucGoodsReceiptList();
        //    //    uc.Dock = DockStyle.Fill;
        //    //    MainForm.Instance.MetroContainer.Controls.Add(uc);
        //    //}

        //    //MainForm.Instance.MetroContainer.Controls["ucGoodsReceiptList"].BringToFront();
        //    //MainForm.Instance.MetroBack.Visible = true;
        //    //SmartCardReader scr = new SmartCardReader();
        //    //scr.Show();
        //}

        //private void metroTileSale_Click(object sender, EventArgs e)
        //{
        //    //testing tran = new testing();
        //    //tran.ShowDialog();
        //}

        //private void metroTileUserTransaction_Click(object sender, EventArgs e)
        //{
        //    //UserTransactionDetail tran = new UserTransactionDetail();
        //    //tran.ShowDialog();
        //}

        //private void metroTile3_Click(object sender, EventArgs e)
        //{
        //    //if (MainForm.Instance.MetroContainer.Controls.ContainsKey("ucGoodsIssue"))
        //    //{
        //    //    MainForm.Instance.MetroContainer.Controls.RemoveByKey("ucGoodsIssue");
        //    //}

        //    //ucGoodsIssue uc = new ucGoodsIssue();
        //    //uc.Dock = DockStyle.Fill;
        //    //MainForm.Instance.MetroContainer.Controls.Add(uc);
        //    //MainForm.Instance.MetroContainer.Controls["ucGoodsIssue"].BringToFront();
        //    //MainForm.Instance.MetroBack.Visible = true;
        //}

        private void metroTile4_Click(object sender, EventArgs e)
        {
            //SellerProductBind scr = new SellerProductBind();
            //scr.Show();
            NewTransaction tran = new NewTransaction();
            tran.ShowDialog();
        }

        private void metroTile1_Click(object sender, EventArgs e)
        {
            OpeningClosingSummery scr = new OpeningClosingSummery();
            scr.ShowDialog();
            //if (MainForm.Instance.MetroContainer.Controls.ContainsKey("ucSetting"))
            //{
            //    MainForm.Instance.MetroContainer.Controls.RemoveByKey("ucSetting");
            //}

            //ucSetting uc = new ucSetting();
            //uc.Dock = DockStyle.Fill;
            //MainForm.Instance.MetroContainer.Controls.Add(uc);
            //MainForm.Instance.MetroContainer.Controls["ucSetting"].BringToFront();
            //MainForm.Instance.MetroBack.Visible = true;
         

        }

        private void metroTile2_Click(object sender, EventArgs e)
        {
            if (MainForm.Instance.MetroContainer.Controls.ContainsKey("ucSetting"))
            {
                MainForm.Instance.MetroContainer.Controls.RemoveByKey("ucSetting");
            }

            ucSetting uc = new ucSetting();
            uc.Dock = DockStyle.Fill;
            MainForm.Instance.MetroContainer.Controls.Add(uc);
            MainForm.Instance.MetroContainer.Controls["ucSetting"].BringToFront();
            MainForm.Instance.MetroBack.Visible = true;
            //if (MainForm.Instance.MetroContainer.Controls.ContainsKey("ucUser"))
            //{
            //    MainForm.Instance.MetroContainer.Controls.RemoveByKey("ucUser");
            //}

            //ucUser uc = new ucUser();
            //uc.Dock = DockStyle.Fill;
            //MainForm.Instance.MetroContainer.Controls.Add(uc);
            //MainForm.Instance.MetroContainer.Controls["ucUser"].BringToFront();
            //MainForm.Instance.MetroBack.Visible = true;
           
        }

        private void metroTile3_Click(object sender, EventArgs e)
        {
            if (MainForm.Instance.MetroContainer.Controls.ContainsKey("ucUser"))
            {
                MainForm.Instance.MetroContainer.Controls.RemoveByKey("ucUser");
            }

            ucUser uc = new ucUser();
            uc.Dock = DockStyle.Fill;
            MainForm.Instance.MetroContainer.Controls.Add(uc);
            MainForm.Instance.MetroContainer.Controls["ucUser"].BringToFront();
            MainForm.Instance.MetroBack.Visible = true;
            //SmartCardReplace scr = new SmartCardReplace();
            //scr.ShowDialog();
           
            //try
            //{


            //    Cursor.Current = Cursors.WaitCursor;
            //    var drives = DriveInfo.GetDrives().Where(drive => drive.IsReady && drive.DriveType == DriveType.Removable).Select(d => d.Name).ToList();
            //    if (drives.Count > 0)
            //    {

            //        string databaseName = "POSNew";
            //        string location = drives[0].ToString();
            //        string connectionString = "Data Source=DESKTOP-ACJ9DFL\\SQLEXPRESS; User Id=sa; Password=123456;";
            //        conn = new SqlConnection(connectionString);
            //        conn.Open();
            //        string sql = "BACKUP DATABASE " + databaseName + " TO DISK='" + location + "" + databaseName + "-" + DateTime.Now.Ticks.ToString() + ".bak'";
            //        command = new SqlCommand(sql, conn);
            //        command.ExecuteNonQuery();
            //        MessageBox.Show("Database BackUp has been created successful.!!!");

            //    }
            //    else
            //        MessageBox.Show("Please Insert Removal Drive !!");

            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            //finally
            //{
            //    Cursor.Current = Cursors.Default;
            //}
        }

       
        private void metroTile5_Click(object sender, EventArgs e)
        {
            SmartCardReplace scr = new SmartCardReplace();
            scr.ShowDialog();

        }
        private void BulkInsert()
        {
            string connection = @"Data Source=213.175.217.150; Initial Catalog=AaojeeOnlinePOS;User ID=aaojeeOnline;Password=aaojee@123#Online";
            //string connection = @"Data Source=ARVIND-PC\SQLEXPRESS; Initial Catalog=AaojeeOnlinePOS;User ID=sa;Password=123456";
            DataTable dtbrand = new DataTable();
            DataTable dtCategories = new DataTable();
            DataTable dtSubCategories = new DataTable();
            DataTable dtuser = new DataTable();
            DataTable dtUnit = new DataTable();
            DataTable dtCounter = new DataTable();
            DataTable dtCustomer = new DataTable();
            DataTable dtVendor = new DataTable();
            DataTable dtProduct = new DataTable();
            DataTable dtGoodReceipt = new DataTable();
            DataTable dtSmartCard = new DataTable();
            using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connection))
            {
                System.Data.SqlClient.SqlCommand com = null;
                conn.Open();

                dtbrand = GetRecord(com, conn, "GetBrandNewNew", "AY");
                dtCategories = GetRecord(com, conn, "GetCategories", "AY");
                dtSubCategories = GetRecord(com, conn, "GetSubCategoriesNew", "AY");
                dtuser = GetRecord(com, conn, "GetUsersNew", "AY");
                dtUnit = GetRecord(com, conn, "GetUnits", "AY");
                dtCounter = GetRecord(com, conn, "GetCounters", "AY");
                dtCustomer = GetRecord(com, conn, "GetCustomer", "AY");
                dtVendor = GetRecord(com, conn, "GetVendor", "AY");
                dtProduct = GetRecord(com, conn, "GetProduct", "AY");
                dtGoodReceipt = GetRecord(com, conn, "GetGoodReceipt", "AY");
                dtSmartCard = GetRecord(com, conn, "GetSmartCardTransaction", "AY");


            }
            string connectionNew = @"Data Source=ARVIND-PC\SQLEXPRESS; Initial Catalog=POSNew;User ID=sa;Password=123456";
            using (System.Data.SqlClient.SqlConnection connNew = new System.Data.SqlClient.SqlConnection(connectionNew))
            {
                System.Data.SqlClient.SqlCommand comNew = null;
                connNew.Open();
                ExecuteProcedure(comNew, connNew, "@Brand", "BulkInsertUpdateBrand", dtbrand, "AY");
                ExecuteProcedure(comNew, connNew, "@Category", "BulkInsertUpdateCategories", dtCategories, "AY");
                ExecuteProcedure(comNew, connNew, "@SubCategory", "BulkInsertUpdateSubCategories", dtSubCategories, "AY");

                ExecuteProcedure(comNew, connNew, "@User", "BulkInsertUpdateUser", dtuser, "AY");
                ExecuteProcedure(comNew, connNew, "@Unit", "BulkInsertUpdateUnit", dtUnit, "AY");
                ExecuteProcedure(comNew, connNew, "@Counter", "BulkInsertUpdateCounter", dtCounter, "AY");
                ExecuteProcedure(comNew, connNew, "@Customer", "BulkInsertUpdateCustomer", dtCustomer, "AY");
                ExecuteProcedure(comNew, connNew, "@Vendor", "BulkInsertUpdateVendor", dtVendor, "AY");
                ExecuteProcedure(comNew, connNew, "@Product", "BulkInsertUpdateProduct", dtProduct, "AY");

                ExecuteProcedure(comNew, connNew, "@GoodReceipt", "BulkInsertUpdateGoodReceipt", dtGoodReceipt, "AY");
                ExecuteProcedure(comNew, connNew, "@SmartCard", "BulkInsertUpdateSmartCard", dtSmartCard, "AY");
            }
        }
        private static DataTable GetRecord(System.Data.SqlClient.SqlCommand comm, System.Data.SqlClient.SqlConnection conn, string ProcedureName, string loginID)
        {

            SqlCommand cmd = new SqlCommand(ProcedureName, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@loginID", loginID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        private static void ExecuteProcedure(System.Data.SqlClient.SqlCommand comm, System.Data.SqlClient.SqlConnection conn, string inputParamter, string ProcedureName, System.Data.DataTable dt, string loginID)
        {
            comm = new System.Data.SqlClient.SqlCommand(ProcedureName, conn);
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue(inputParamter, dt);
            comm.Parameters.AddWithValue("@LoginID", loginID);
            comm.ExecuteNonQuery();
        }

        //private void metroTile6_Click_1(object sender, EventArgs e)
        //{
        //    if (GlobalData.UserIDName.Value.Equals("Admin"))
        //    {
        //        if (PointOfSale.SystemDetail.IsNetConnected)
        //        {
        //            //if (MessageBox.Show("Do you want to Data Synchronization From Cloud?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == System.Windows.Forms.DialogResult.Yes)
        //            //{
        //            //    BulkInsert();
        //            //    MessageBox.Show("Data Synchronization completed successfully and Re-Start your system!!!");
        //            //    System.Diagnostics.Process.Start("shutdown", "/r /t 0");
        //            //}
        //        }
        //        else
        //            MessageBox.Show("InterNet Connection Is Not Available.!!!");

        //    }
           
        //}

        private void metroTile7_Click(object sender, EventArgs e)
        {
            if (GlobalData.UserIDName.Value.Equals("Admin"))
            {
                if (PointOfSale.SystemDetail.IsNetConnected)
                {
                    //if (MessageBox.Show("Do you want to Data Synchronization From Cloud?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == System.Windows.Forms.DialogResult.Yes)
                    //{
                    //    BulkInsert();
                    //    MessageBox.Show("Data Synchronization completed successfully and Re-Start your system!!!");
                    //    System.Diagnostics.Process.Start("shutdown", "/r /t 0");
                    //}
                }
                else
                    MessageBox.Show("InterNet Connection Is Not Available.!!!");

            }
        }

        private void Bacupdatabase_Click(object sender, EventArgs e)
        {
            try
            {


                Cursor.Current = Cursors.WaitCursor;
                var drives = DriveInfo.GetDrives().Where(drive => drive.IsReady && drive.DriveType == DriveType.Removable).Select(d => d.Name).ToList();
                if (drives.Count > 0)
                {

                    string databaseName = "POSNew";
                    string location = drives[0].ToString();
                    string connectionString = "Data Source=DESKTOP-ACJ9DFL\\SQLEXPRESS; User Id=sa; Password=123456;";
                    conn = new SqlConnection(connectionString);
                    conn.Open();
                    string sql = "BACKUP DATABASE " + databaseName + " TO DISK='" + location + "" + databaseName + "-" + DateTime.Now.Ticks.ToString() + ".bak'";
                    command = new SqlCommand(sql, conn);
                    command.ExecuteNonQuery();
                    MessageBox.Show("Database BackUp has been created successful.!!!");

                }
                else
                    MessageBox.Show("Please Insert Removal Drive !!");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }

        }

        //private void metroTile6_Click_1(object sender, EventArgs e)
        //{

        //}
    }
}
