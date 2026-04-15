using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PointOfSale.DataContext;
using PointOfSale.Models;
using System.IO;
using System.Security.Cryptography;
using System.Configuration;  

namespace PointOfSale
{
    public partial class ucCustomer : MetroFramework.Controls.MetroUserControl
    {
        public ucCustomer()
        {
            InitializeComponent();
            //Connect();
        }

        int customerId = 0;
     


        private void ucCustomer_Load(object sender, EventArgs e)
        {
            LoadGrid();
            radioRegular.Checked = true;
            txtCustomerName.Focus();
            metroGrid1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            metroGrid1.AllowUserToAddRows = false;
            metroGrid1.AllowUserToDeleteRows = false;
            metroGrid1.ReadOnly = true;
            metroGrid1.RowHeadersVisible = false;
            metroGrid1.MultiSelect = false;
            metroGrid1.AutoGenerateColumns = false;
            //  metroGrid1.DefaultCellStyle.BackColor = VBet.Data.Extension.VBetColor.YellowRow;
            //   metroGrid1.AlternatingRowsDefaultCellStyle.BackColor = VBet.Data.Extension.VBetColor.PinkRow;
            metroGrid1.AllowUserToResizeRows = false;
            //metroGrid1.ClearSelection();
            metroGrid1.ClearSelection();
        }

        private void LoadGrid()
        {
            using (Context context = new Context())
            {
                //var custitem = from x in Customer..Where(x => x.CB > 0 && DateTime.Now()<=x.DateTime.AddDays(3));
                int index = 0;
                decimal receipttotalAmount = 0;
                foreach (Customer item in context.Customers.Where(t=>!t.Void).OrderByDescending(t => t.ID))
                {


                    
                    int datediff=(DateTime.Now-item.DateTime).Days;
                    if (item.CB > 0)
                    {
                        metroGrid1.Rows.Add(item.ID, metroGrid1.Rows.Count, item.CustomerName, item.Address, item.Mobile, item.CreditLimit, item.CB);
                        if (datediff>20)
                        metroGrid1.Rows[index].DefaultCellStyle.BackColor = Color.Red;
                        else
                        metroGrid1.Rows[index].DefaultCellStyle.BackColor = Color.DarkSalmon;

                        //receipttotalAmount += item.CB;
                    }
                    else
                    {
                        metroGrid1.Rows.Add(item.ID, metroGrid1.Rows.Count, item.CustomerName, item.Address, item.Mobile, item.CreditLimit, item.CB);
                        metroGrid1.Rows[index].DefaultCellStyle.BackColor = Color.PaleGreen;
                    }
                    
                    index += 1;
                }
                //metroGrid1.Rows.Add(0, "", "", "", "CreditAmount", "", receipttotalAmount);
                //ClearControl();
            }
        }

        void ClearControl()
        {
            txtCustomerName.Text = string.Empty;
            txtCustomerAddress.Text = string.Empty;
            txtMobile.Text = string.Empty;
            txtNotes.Text = string.Empty;
            txtCreditLimit.Text = "0";
            metroGrid1.ClearSelection();
            pictureBox.Image = null;
            customerId = 0;
            radioRegular.Checked = true;
            btnSubmit.Text = "Save";
            txtCustomerName.Focus();
            
        }

        private bool isValid(MetroFramework.Controls.MetroTextBox textbox, string message)
        {
            if (!string.IsNullOrEmpty(textbox.Text))
                return true;
            MessageBox.Show(message);
            textbox.Focus();
            return false;
        }

        byte[] ConvertImageToBinary(Image img)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                Bitmap bm = new Bitmap(img);
                bm.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
                // img.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                //  return ms.ToArray();
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isValid(txtCustomerName, "Please Enter Customer Name"))
                    return;
                if (!isValid(txtCustomerAddress, "Please Enter Customer Address"))
                    return;
                if (!isValid(txtMobile, "Please Enter Customer Mobile Number"))
                    return;

                if (!isConnected())
                {
                    MessageBox.Show("Please Connect SmartCardReader to Machine.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string cardSerailNumber = SelectCard();
                if (string.IsNullOrEmpty(cardSerailNumber))
                {
                    MessageBox.Show("Please Place your card on the SmartCardReader.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                else
                {
                    using (Context context = new Context())
                    {
                        Customer c = new Customer();
                        c.Address = txtCustomerAddress.Text;
                        c.CreditLimit = Convert.ToDecimal(txtCreditLimit.Text);
                        c.CustomerName = txtCustomerName.Text;
                        c.Mobile = txtMobile.Text;
                        c.Notes = txtNotes.Text;
                        c.SmartCardSerialNumber = cardSerailNumber;
                        if (radioRegular.Checked)
                            c.CustomerType = CustomerType.Regular;
                        else
                            c.CustomerType = CustomerType.Retailer;
                        if (pictureBox.Image != null)
                            c.Image = ConvertImageToBinary(pictureBox.Image);

                        if (btnSubmit.Text == "Save")
                        {
                            if (!context.Customers.Any(t => t.Mobile.Equals(c.Mobile)))
                            {
                                c.DateTime = DateTime.Now;
                                context.Customers.Add(c);
                                context.SaveChanges();
                                MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                metroGrid1.Rows.Insert(0, c.ID, c.CustomerName, c.Address, c.Mobile, c.CreditLimit);
                                Login();
                                string ENCID = EncryptDecrypt(Convert.ToString(c.ID), 200);
                                WriteIntoSmartCard(ENCID);
                            }
                            else
                            {
                                MessageBox.Show("Mobile Number is already Exit !!!");
                                txtMobile.Focus();

                                return;
                            }
                        }
                        else
                        {
                            // Perform Updatation Here
                            if (!context.Customers.Any(t => t.Mobile.Equals(c.Mobile) && !t.ID.Equals(customerId)))
                            {
                                Customer update = context.Customers.FirstOrDefault(t => t.ID.Equals(customerId));
                                if (update != null)
                                {
                                    if (c.CreditLimit > 0 && update.CB > 0)
                                    {
                                        MessageBox.Show("You have Credit Amount=" + update.CB + "  !!!" + Environment.NewLine + "Please first you have to clear this Credit Amount !!! ");
                                        return;
                                    }
                                    update.CustomerName = c.CustomerName;
                                    update.Address = c.Address;
                                    update.CreditLimit = c.CreditLimit;
                                    update.Mobile = c.Mobile;
                                    update.Notes = c.Notes;
                                    update.Image = c.Image;
                                    update.CustomerType = c.CustomerType;
                                    update.SmartCardSerialNumber = c.SmartCardSerialNumber;
                                    Login();
                                    string ENCID = EncryptDecrypt(Convert.ToString(update.ID), 200);
                                    WriteIntoSmartCard(ENCID);
                                    context.SaveChanges();
                                    DataGridViewRow row = metroGrid1.SelectedRows[0];// metroGrid1.CurrentRow;
                                    row.Cells[1].Value = c.CustomerName;
                                    row.Cells[2].Value = c.Address;
                                    row.Cells[3].Value = c.Mobile;
                                    row.Cells[4].Value = c.CreditLimit;
                                    //btnSubmit.Text = "Save";
                                    MetroFramework.MetroMessageBox.Show(this, "Update Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Mobile Number is already Exit !!!");
                                txtMobile.Focus();

                                return;
                            }
                        }
                        ClearControl();
                    }
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public string EncryptDecrypt(string szPlainText, int szEncryptionKey)
        {
            StringBuilder szInputStringBuild = new StringBuilder(szPlainText);
            StringBuilder szOutStringBuild = new StringBuilder(szPlainText.Length);
            char Textch;
            for (int iCount = 0; iCount < szPlainText.Length; iCount++)
            {
                Textch = szInputStringBuild[iCount];
                Textch = (char)(Textch ^ szEncryptionKey);
                szOutStringBuild.Append(Textch);
            }
            return szOutStringBuild.ToString();
        }     
   

        private void txtMandatory_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty((sender as MetroFramework.Controls.MetroTextBox).Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }
        }
        private void txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtCreditLimit.Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }

            if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && txtCreditLimit.Text.IndexOf('.') > -1))
                e.Handled = true;
        }
        private void metroGrid1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            customerId = (int)metroGrid1.CurrentRow.Cells[0].Value;
            //customerId = Convert.ToInt32(metroGrid1.CurrentRow.Cells[0].Value);
            if (customerId > 0)
                {
                    using (Context context = new Context())
                    {
                        Customer c = context.Customers.FirstOrDefault(t => t.ID.Equals(customerId));
                        if (c != null)
                        {
                            txtCustomerName.Text = c.CustomerName;
                            txtCustomerAddress.Text = c.Address;
                            txtMobile.Text = c.Mobile;
                            txtNotes.Text = c.Notes;
                            txtCreditLimit.Text = c.CreditLimit.ToString();
                            if (c.Image != null)
                                pictureBox.Image = ConvertBytetoImage(c.Image);
                            else
                                pictureBox.Image = null;
                            if (c.CustomerType == CustomerType.Regular)
                                radioRegular.Checked = true;
                            else
                                radioRetailer.Checked = true;
                            btnSubmit.Text = "Update";
                        }
                    }
            }
        }

        private void metroGrid1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {

                if (customerId > 0)
                {
                    if (MetroFramework.MetroMessageBox.Show(this, "Are you sure want to delete this record?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        using (Context context = new Context())
                        {
                            Customer c = context.Customers.FirstOrDefault(t => t.ID.Equals(customerId));
                            if (c != null)
                            {
                                c.Void = true;
                                context.SaveChanges();
                                metroGrid1.Rows.Remove(metroGrid1.CurrentRow);
                                ClearControl();
                            }
                        }
                    }
                }
            }
        }
      

        private void btnExport_Click(object sender, EventArgs e)
        {
            //string a = "艽";
            //int b=10125900;
            //string abcd=EncryptDecrypt(a,b);
            //PCust = new List<PrintCust>();
            try
            {

                if (btnSubmit.Text == "Update")
                {
                    if (MetroFramework.MetroMessageBox.Show(this, "Are you sure want to delete this record?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        using (Context context = new Context())
                        {
                            Customer c = context.Customers.FirstOrDefault(t => t.ID.Equals(customerId));
                            if (c != null)
                            {
                                c.Void = true;
                                context.SaveChanges();
                                metroGrid1.Rows.Remove(metroGrid1.CurrentRow);
                                ClearControl();
                            }
                        }
                    }
                    else
                    {
                        ClearControl();
                    }
                }
                //using (Context context = new Context())
                //{
                    //foreach (var item in context.Customers.Where(t => !t.Void))
                    //{
                    //    PrintCust Print = new PrintCust();
                    //    Print.CardNo = item.ID;
                    //    Print.CustomerName = item.Mobile + "-" + item.CustomerName;
                    //    Print.Address = item.Address;
                    //    PCust.Add(Print);
                    //}
                    //if (PCust.Count() > 0)
                    //{
                    //    POSApplication.Report.rptCustomerReport report = new POSApplication.Report.rptCustomerReport(PCust);
                    //    //POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                    //    report.ShowPreviewDialog();
                    //}
                    //PCust = new List<PrintCust>();
                //}
                //FolderBrowserDialog f = new FolderBrowserDialog();// { Description = "Select File Location", ShowNewFolderButton = true };
                //if (f.ShowDialog() == DialogResult.OK)
                //{
                //    using (Context context = new Context())
                //    {
                //        StringBuilder csv = new StringBuilder();
                //        csv.AppendLine("ID, Name, Address, Mobile, Phone, Credit Limit");
                //        foreach (Customer cust in context.Customers)
                //        {
                //            string customerAddress = string.Empty;
                //            if (cust.Address.Contains(','))
                //                customerAddress = String.Format("\"{0}\"", cust.Address);
                //            else
                //                customerAddress = cust.Address;

                //            customerAddress = customerAddress.Replace(Environment.NewLine, "\t");
                //            var newLine = string.Format("{0},{1},{2},{3},{4},{5}", cust.ID, cust.CustomerName, customerAddress, cust.Mobile, cust.CreditLimit);
                //            csv.AppendLine(newLine);
                //        }
                //        string path = f.SelectedPath + "\\Customer" + DateTime.Now.ToString().Replace(":", string.Empty).Replace("\\", "_").Replace("/", string.Empty) + ".csv";
                //        File.AppendAllText(path, csv.ToString());
                //        MetroFramework.MetroMessageBox.Show(this, "Exported Successfully On Location " + f.SelectedPath, "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    }
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //public static void WriteToCSV(List<Person> personList)
        //{
        //    string attachment = "attachment; filename=PersonList.csv";
        //    HttpContext.Current.Response.Clear();
        //    HttpContext.Current.Response.ClearHeaders();
        //    HttpContext.Current.Response.ClearContent();
        //    HttpContext.Current.Response.AddHeader("content-disposition", attachment);
        //    HttpContext.Current.Response.ContentType = "text/csv";
        //    HttpContext.Current.Response.AddHeader("Pragma", "public");
        //    WriteColumnName();
        //    foreach (Person person in personList)
        //    {
        //        WriteUserInfo(person);
        //    }
        //    HttpContext.Current.Response.End();
        //}

        //private static void WriteUserInfo(Person person)
        //{
        //    StringBuilder stringBuilder = new StringBuilder();
        //    AddComma(person.Name, stringBuilder);
        //    AddComma(person.Family, stringBuilder);
        //    AddComma(person.Age.ToString(), stringBuilder);
        //    AddComma(string.Format("{0:C2}", person.Salary), stringBuilder);
        //    HttpContext.Current.Response.Write(stringBuilder.ToString());
        //    HttpContext.Current.Response.Write(Environment.NewLine);
        //}

        //private static void AddComma(string value, StringBuilder stringBuilder)
        //{
        //    stringBuilder.Append(value.Replace(',', ' '));
        //    stringBuilder.Append(", ");
        //}

        //private static void WriteColumnName()
        //{
        //    string columnNames = "Name, Family, Age, Salary";
        //    HttpContext.Current.Response.Write(columnNames);
        //    HttpContext.Current.Response.Write(Environment.NewLine);
        //}


        private int g_rHandle, g_retCode;
        public static byte g_Sec;
        private byte[] g_pKey = new byte[6];
        private bool g_isConnected = false;

        private string SelectCard()
        {
            //=====================================================================
            // This function selects a single card in range and return the Serial No.
            //=====================================================================

            //Variable Declarations
            byte[] ResultSN = new byte[11];
            byte ResultTag = 0x00;
            byte[] TagType = new byte[51];
            int ctr = 0;
            string SN = "";


            //Select specific card based from serial number	
            g_retCode = ACR120U.ACR120_Select(g_rHandle, ref TagType[0], ref ResultTag, ref ResultSN[0]);
            if (g_retCode < 0)

                return ACR120U.GetErrMsg(g_retCode);

            else
            {
                //DisplayMessage("Select Success");
                //get serial number and convert to hex

                if ((TagType[0] == 4) || (TagType[0] == 5))
                {

                    SN = "";
                    for (ctr = 0; ctr < 7; ctr++)
                    {
                        SN = SN + string.Format("{0:X2} ", ResultSN[ctr]);
                    }

                }
                else
                {

                    SN = "";
                    for (ctr = 0; ctr < ResultTag; ctr++)
                    {
                        SN = SN + string.Format("{0:X2} ", ResultSN[ctr]);
                    }

                }

                return SN;

                //Display Serial Number

                // MessageBox.Show(SN + Environment.NewLine + ACR120U.GetTagType1(TagType[0]));
                // DisplayMessage("( i ) Card Serial Number: " + SN + " ( " + ACR120U.GetTagType1(TagType[0]) + " )");
            }

        }

        private void Login()
        {
            //=====================================================================
            // This function is for the authentication to access one sector of a card.
            // Only one sector at a time can be accessed.
            //=====================================================================

            long sto = 0;
            byte vKeyType = 0x00;
            int tmpInt, PhysicalSector = 0;

            //Login loginForm = new Login();
            //if (loginForm.ShowDialog() == DialogResult.Cancel)
            //    return;



            //switch (loginForm.cbLoginType.SelectedIndex)
            //{

            //    case 0: vKeyType = ACR120U.ACR120_LOGIN_KEYTYPE_A;
            //        break;
            //    case 1: vKeyType = ACR120U.ACR120_LOGIN_KEYTYPE_B;
            //        break;
            //    case 2: vKeyType = ACR120U.ACR120_LOGIN_KEYTYPE_DEFAULT_A;
            //        break;
            //    case 3: vKeyType = ACR120U.ACR120_LOGIN_KEYTYPE_DEFAULT_B;
            //        break;
            //    case 4: vKeyType = ACR120U.ACR120_LOGIN_KEYTYPE_DEFAULT_F;
            //        break;
            //    case 5: vKeyType = ACR120U.ACR120_LOGIN_KEYTYPE_STORED_A;
            //        break;
            //    case 6: vKeyType = ACR120U.ACR120_LOGIN_KEYTYPE_STORED_B;
            //        break;

            //}

            vKeyType = ACR120U.ACR120_LOGIN_KEYTYPE_A;
            g_pKey[0] = Convert.ToByte("FF", 16);
            g_pKey[1] = Convert.ToByte("FF", 16);
            g_pKey[2] = Convert.ToByte("FF", 16);
            g_pKey[3] = Convert.ToByte("FF", 16);
            g_pKey[4] = Convert.ToByte("FF", 16);
            g_pKey[5] = Convert.ToByte("FF", 16);
            //switch (loginForm.cbLoginType.SelectedIndex)
            //{

            //    case 0:
            //    case 1:
            //        g_pKey[0] = Convert.ToByte(loginForm.tKey1.Text, 16);
            //        g_pKey[1] = Convert.ToByte(loginForm.tKey2.Text, 16);
            //        g_pKey[2] = Convert.ToByte(loginForm.tKey3.Text, 16);
            //        g_pKey[3] = Convert.ToByte(loginForm.tKey4.Text, 16);
            //        g_pKey[4] = Convert.ToByte(loginForm.tKey5.Text, 16);
            //        g_pKey[5] = Convert.ToByte(loginForm.tKey6.Text, 16);
            //        break;
            //    case 2:
            //    case 3:
            //    case 4:
            //        for (ctr = 0; ctr < 6; ctr++)
            //            g_pKey[ctr] = 0xFF;
            //        break;
            //    case 5:
            //    case 6:
            //        sto = Convert.ToInt32(loginForm.tStoredNo.Text);
            //        break;

            //}

            //tmpInt = Convert.ToInt16(loginForm.tSector.Text);
            tmpInt = 3;
            g_Sec = Convert.ToByte(tmpInt);

            //Computation for obtaining the actual Physical Sector.
            if (Convert.ToInt16(g_Sec) > 31)
                PhysicalSector = Convert.ToInt16(g_Sec) + ((Convert.ToInt16(g_Sec) - 32) * 3);
            else
                PhysicalSector = Convert.ToInt16(g_Sec);

            g_retCode = ACR120U.ACR120_Login(g_rHandle, Convert.ToByte(PhysicalSector), Convert.ToInt16(vKeyType),
                Convert.ToByte(sto), ref g_pKey[0]);
            if (g_retCode < 0)

                MessageBox.Show("[X] " + ACR120U.GetErrMsg(g_retCode));

            else
            {
                // DisplayMessage("Login Success");
                // DisplayMessage("Log at Logical Sector: " + String.Format("{0}", Convert.ToInt16(g_Sec)));
                // DisplayMessage("Log at Physical Sector: " + String.Format("{0}", PhysicalSector));
                // DisplayMessage("Login Type index: " + string.Format("{0}", loginForm.cbLoginType.SelectedIndex));
            }
        }

        private string Read()
        {
            //=======================================================================
            // This function reads a block within the sector where you login
            //=======================================================================

            //Variable Declarations
            byte[] dataRead = new byte[16];
            string dstr;
            int ctr, tmpInt = 0;
            byte Blck = 0;

            //readForm readF = new readForm();
            //if (readF.ShowDialog() == DialogResult.Cancel)
            //    return;

            //Blck = Convert.ToByte(readF.tBlockNo.Text);
            Blck = Convert.ToByte("0");
            //To access the exact block on the card you must Multiply Sector where you Login by 4
            //and add the Block.

            //Computation for exact block to Access
            tmpInt = Convert.ToInt16(Blck);
            if (Convert.ToInt16(g_Sec) > 31)
                tmpInt = tmpInt + ((Convert.ToInt16(g_Sec) - 32) * 16) + 128;
            else
                tmpInt = tmpInt + Convert.ToInt16(g_Sec) * 4;
            Blck = Convert.ToByte(tmpInt);

            g_retCode = ACR120U.ACR120_Read(g_rHandle, Blck, ref dataRead[0]);
            if (g_retCode < 0)
            {
                MessageBox.Show("[X] " + ACR120U.GetErrMsg(g_retCode));
                return string.Empty;
            }

            else
            {
                DisplayMessage("Read Block Success");
                // convert bytes read to chosen option (e.g. AS HEX, AS ASCII)
                dstr = "";
                for (ctr = 0; ctr < 16; ctr++)
                {
                    //if (readF.rbHex.Checked == true)
                    //{
                    //    dstr = dstr + string.Format("{0:X2} ", dataRead[ctr]);
                    //}
                    //else
                    //{
                    //    dstr = dstr + char.ToString((char)(dataRead[ctr]));
                    //}
                    dstr = dstr + char.ToString((char)(dataRead[ctr]));
                }

                return dstr;

                //DisplayMessage("Read Block " + String.Format("{0}", Blck) + ": " + dstr);

                //  textBox1.Text = dstr;
            }
        }

        private void DisplayMessage(string Message)
        {
            // lbMessage.Items.Add(Message);
            // lbMessage.SelectedIndex = lbMessage.Items.Count - 1;
        }

        private void Connect()
        {
            try
            {
                //=====================================================================
                // This function opens the port(connection) to ACR120 reader
                //=====================================================================

                // Variable declarations
                int ctr = 0;
                byte[] FirmwareVer = new byte[31];
                byte[] FirmwareVer1 = new byte[20];
                byte infolen = 0x00;
                string FirmStr;
                ACR120U.tReaderStatus ReaderStat = new ACR120U.tReaderStatus();

                if (g_isConnected)
                {

                    DisplayMessage("Device is already connected.");
                    return;

                }

                g_rHandle = ACR120U.ACR120_Open(0);
                if (g_rHandle != 0)

                    DisplayMessage("[X] Invalid Handle: " + String.Format("{0}", g_rHandle));

                else
                {

                    //DisplayMessage("Connected to USB" + string.Format("{0}", cbPort.SelectedIndex + 1));
                    g_isConnected = true;

                    //Get the DLL version the program is using
                    g_retCode = ACR120U.ACR120_RequestDLLVersion(ref infolen, ref FirmwareVer[0]);
                    if (g_retCode < 0)

                        DisplayMessage("[X] " + ACR120U.GetErrMsg(g_retCode));

                    else
                    {
                        FirmStr = "";
                        for (ctr = 0; ctr < Convert.ToInt16(infolen) - 1; ctr++)
                            FirmStr = FirmStr + char.ToString((char)(FirmwareVer[ctr]));
                        DisplayMessage("DLL Version : " + FirmStr);
                    }

                    //Routine to get the firmware version.
                    g_retCode = ACR120U.ACR120_Status(g_rHandle, ref FirmwareVer1[0], ref ReaderStat);
                    if (g_retCode < 0)

                        DisplayMessage("[X] " + ACR120U.GetErrMsg(g_retCode));

                    else
                    {
                        FirmStr = "";
                        for (ctr = 0; ctr < Convert.ToInt16(infolen); ctr++)
                            if ((FirmwareVer1[ctr] != 0x00) && (FirmwareVer1[ctr] != 0xFF))
                                FirmStr = FirmStr + char.ToString((char)(FirmwareVer1[ctr]));
                        DisplayMessage("Firmware Version : " + FirmStr);
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                // throw;
            }
        }

        private bool isConnected()
        {
            try
            {
                g_rHandle = ACR120U.ACR120_Open(0);
                return g_rHandle != 0 ? false : true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public void WriteIntoSmartCard(string customerIDToInsert)
        {

            //=======================================================================
            // This function writes a block within the sector where you login
            //=======================================================================

            //Variable Declarations
            int ctr, tmpInt = 0;
            byte Blck = 0;
            byte[] dout = new byte[16];
            char[] charArray = new char[16];
            string inStr;

            //writeForm writeF = new writeForm();
            //if (writeF.ShowDialog() == DialogResult.Cancel)
            //    return;

            //To access the exact block on the card 
            // For Sectors 0 - 31, you must Multiply Sector where you Login by 4 and add Block
            // For Sectors 32 - 38, you must Multiply Sector where you Login by 16 and add Block + 128
            //Blck = Convert.ToByte(writeF.tBlockNo.Text);
            Blck = Convert.ToByte("0");
            //Computation for exact block to Access
            //This is for Trapping Accidental write to block 3 (Sector < 32) or block 15 which is the Trailer Block
            //If your not sure on how to setup Access Bit or what to write on Trailer Block
            tmpInt = Convert.ToInt16(Blck);
            if (Convert.ToInt16(g_Sec) > 31)
            {
                if (Blck == 0x0F)
                {
                    if (MessageBox.Show("Are you sure you want to write into the Trailer Block? If you do not want to modify your Access Bit, click Cancel.",
                        "Trailer Block Write Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.Cancel)
                        return;
                }
                else
                    tmpInt = tmpInt + ((Convert.ToInt16(g_Sec) - 32) * 16) + 128;
            }
            else
            {
                if (Blck == 0x03)
                {
                    if (MessageBox.Show("Are you sure you want to write into the Trailer Block? If you do not want to modify your Access Bit, click Cancel.",
                        "Trailer Block Write Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.Cancel)
                        return;
                }
                else
                    tmpInt = tmpInt + Convert.ToInt16(g_Sec) * 4;
            }
            Blck = Convert.ToByte(tmpInt);

            // Convert input data
            //if (writeF.rbHex.Checked == true)
            //{
            //    if (writeF.tHexVal1.Text == "")
            //        dout[0] = 0x00;
            //    else
            //        dout[0] = Convert.ToByte(writeF.tHexVal1.Text  ,16);
            //    if (writeF.tHexVal2.Text == "")
            //        dout[1] = 0x00;
            //    else
            //        dout[1] = Convert.ToByte(writeF.tHexVal2.Text  ,16);
            //    if (writeF.tHexVal3.Text == "")
            //        dout[2] = 0x00;
            //    else
            //        dout[2] = Convert.ToByte(writeF.tHexVal3.Text  ,16);
            //    if (writeF.tHexVal4.Text == "")
            //        dout[3] = 0x00;
            //    else
            //        dout[3] = Convert.ToByte(writeF.tHexVal4.Text  ,16);
            //    if (writeF.tHexVal5.Text == "")
            //        dout[4] = 0x00;
            //    else
            //        dout[4] = Convert.ToByte(writeF.tHexVal5.Text  ,16);
            //    if (writeF.tHexVal6.Text == "")
            //        dout[5] = 0x00;
            //    else
            //        dout[5] = Convert.ToByte(writeF.tHexVal6.Text  ,16);
            //    if (writeF.tHexVal7.Text == "")
            //        dout[6] = 0x00;
            //    else
            //        dout[6] = Convert.ToByte(writeF.tHexVal7.Text  ,16);
            //    if (writeF.tHexVal8.Text == "")
            //        dout[7] = 0x00;
            //    else
            //        dout[7] = Convert.ToByte(writeF.tHexVal8.Text  ,16);
            //    if (writeF.tHexVal9.Text == "")
            //        dout[8] = 0x00;
            //    else
            //        dout[8] = Convert.ToByte(writeF.tHexVal9.Text  ,16);
            //    if (writeF.tHexVal10.Text == "")
            //        dout[9] = 0x00;
            //    else
            //        dout[9] = Convert.ToByte(writeF.tHexVal10.Text  ,16);
            //    if (writeF.tHexVal11.Text == "")
            //        dout[10] = 0x00;
            //    else
            //        dout[10] = Convert.ToByte(writeF.tHexVal11.Text  ,16);
            //    if (writeF.tHexVal12.Text == "")
            //        dout[11] = 0x00;
            //    else
            //        dout[11] = Convert.ToByte(writeF.tHexVal12.Text  ,16);
            //    if (writeF.tHexVal13.Text == "")
            //        dout[12] = 0x00;
            //    else
            //        dout[12] = Convert.ToByte(writeF.tHexVal13.Text  ,16);
            //    if (writeF.tHexVal14.Text == "")
            //        dout[13] = 0x00;
            //    else
            //        dout[13] = Convert.ToByte(writeF.tHexVal14.Text  ,16);
            //    if (writeF.tHexVal15.Text == "")
            //        dout[14] = 0x00;
            //    else
            //        dout[14] = Convert.ToByte(writeF.tHexVal15.Text  ,16);
            //    if (writeF.tHexVal16.Text == "")
            //        dout[15] = 0x00;
            //    else
            //        dout[15] = Convert.ToByte(writeF.tHexVal16.Text  ,16);
            //    inStr = "";
            //    for(ctr=0;ctr<16;ctr++)
            //    {
            //        inStr = inStr + String.Format("{0:X2} ", dout[ctr]);
            //    }
            //}
            //else
            //{
            //    charArray = writeF.tAscVal.Text.ToCharArray();
            //    inStr = writeF.tAscVal.Text;
            //    for(ctr=0;ctr<writeF.tAscVal.Text.Length;ctr++)
            //    {
            //        dout[ctr] = Convert.ToByte(charArray[ctr]);
            //    }

            //}

            charArray = customerIDToInsert.ToString().ToCharArray();
            inStr = customerIDToInsert.ToString();
            for (ctr = 0; ctr < customerIDToInsert.ToString().Length; ctr++)
            {
                dout[ctr] = Convert.ToByte(charArray[ctr]);
            }

            g_retCode = ACR120U.ACR120_Write(g_rHandle, Blck, ref dout[0]);
            if (g_retCode < 0)

                MessageBox.Show("[X] " + ACR120U.GetErrMsg(g_retCode));

            //else
            //{
            //    DisplayMessage("Write Block Success");
            //    DisplayMessage("Write Block " + String.Format("{0}", Blck) + ": " + inStr);
            //}

            //}
        }

        private void metroLink1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "JPEG|*.jpg", ValidateNames = true, Multiselect = false })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                    pictureBox.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void txtMobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
       (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtCreditLimit_Enter(object sender, EventArgs e)
        {
            txtCreditLimit.SelectAll();
        }

        //private void btnSearch_Click(object sender, EventArgs e)
        //{
            //if (!string.IsNullOrEmpty(txtCustomerSearch.Text))
            //{
            //    using (Context context = new Context())
            //    {
            //        var customerDetail = context.Customers.FirstOrDefault(t => t.CustomerName.StartsWith(txtCustomerSearch.Text) || t.Mobile.StartsWith(txtCustomerSearch.Text));
            //        if (customerDetail != null)
            //        {
            //            customerId = (int)customerDetail.ID;
            //            txtCustomerName.Text = customerDetail.CustomerName;
            //            txtCustomerAddress.Text = customerDetail.Address;
            //            txtMobile.Text = customerDetail.Mobile;
            //            txtNotes.Text = customerDetail.Notes;
            //            txtCreditLimit.Text = customerDetail.CreditLimit.ToString();
            //            if (customerDetail.CustomerType == CustomerType.Regular)
            //                radioRegular.Checked = true;
            //            else
            //                radioRetailer.Checked = true;

            //            if (customerDetail.Image != null)
            //                pictureBox.Image = ConvertBytetoImage(customerDetail.Image);
            //            else
            //                pictureBox.Image = null;

            //            try
            //            {
            //                foreach (DataGridViewRow row in metroGrid1.Rows)
            //                {
            //                    if (row.Cells[1].Value.ToString().Equals(customerDetail.CustomerName))
            //                    {
            //                        row.Selected = true;
            //                        break;
            //                    }
            //                }
            //            }
            //            catch (Exception exc)
            //            {
            //                MessageBox.Show(exc.Message);
            //            }

            //           //metroGrid1.FirstDisplayedScrollingRowIndex=
            //            btnSubmit.Text = "Update";

            //            txtCustomerSearch.Text = string.Empty;
            //        }

            //        else
            //        {
            //            MessageBox.Show("Customer Not Found!!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //            txtCustomerSearch.BackColor = Color.Red;
            //            txtCustomerSearch.Text = string.Empty;// VBet.Data.Extension.VBetColor.RedRow; // System.Drawing.Color.Red;
            //        }

            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Please Enter Customer Name.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    txtCustomerSearch.Focus();
            //}


        //}
        private Image ConvertBytetoImage(byte[] photo)
        {
            Image newImage;
            using (MemoryStream ms = new MemoryStream(photo, 0, photo.Length))
            {
                ms.Write(photo, 0, photo.Length);
                newImage = Image.FromStream(ms, true);
            }
            return newImage;
        }

        private void btnSearchBySmartCard_Click(object sender, EventArgs e)
        {
            if (!isConnected())
            {
                MessageBox.Show("Please Connect SmartCardReader to Machine.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string cardSerailNumber = SelectCard();
            if (string.IsNullOrEmpty(cardSerailNumber))
            {
                MessageBox.Show("Please Place your card on the SmartCardReader.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (Context context = new Context())
            {
                Login();

                string readValue = Read().Replace('\0',' ').Trim();
                string DECID = EncryptDecrypt(Convert.ToString(readValue), 200);
                int i = Convert.ToInt32(DECID);
                if (!string.IsNullOrEmpty(readValue))
                {
                    var customerDetail = context.Customers.FirstOrDefault(t => t.ID .Equals(i));
                    if (customerDetail != null)
                    {

                        customerId = customerDetail.ID;
                        txtCustomerName.Text = customerDetail.CustomerName;
                        txtCustomerAddress.Text = customerDetail.Address;
                        txtMobile.Text = customerDetail.Mobile;
                        txtNotes.Text = customerDetail.Notes;
                        txtCreditLimit.Text = customerDetail.CreditLimit.ToString();
                        if (customerDetail.CustomerType == CustomerType.Regular)
                            radioRegular.Checked = true;
                        else
                            radioRetailer.Checked = true;
                        if (customerDetail.Image != null)
                            pictureBox.Image = ConvertBytetoImage(customerDetail.Image);
                        else
                            pictureBox.Image = null;
                        btnSubmit.Text = "Update";

                        try
                        {
                            foreach (DataGridViewRow row in metroGrid1.Rows)
                            {
                                if (row.Cells[1].Value.ToString().Equals(customerDetail.CustomerName))
                                {
                                    row.Selected = true;
                                    break;
                                }
                            }
                        }
                        catch (Exception exc)
                        {
                            MessageBox.Show(exc.Message);
                        }
                    }
                    else
                        MessageBox.Show("Customer Not Found!!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                else
                    MessageBox.Show("Customer Not Found!!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControl();
        }

        private void txtCustomerName_Click(object sender, EventArgs e)
        {

        }

        private void metroButton2_Click(object sender, EventArgs e)
        {

        }

        private void txtCustomerSearch_TextChanged(object sender, EventArgs e)
        {
            using (Context context = new Context())
            {
                int index = 0;
               var result = context.Customers.Where(t => t.CustomerName.Contains(txtCustomerSearch.Text) || t.Mobile.Contains(txtCustomerSearch.Text)).OrderByDescending(t => t.ID).Select(t => new { t.ID, t.CustomerName, t.Address, t.Mobile, t.CreditLimit, t.CB,t.DateTime, t.Void }).ToList();   // New changes
                
                metroGrid1.Rows.Clear();

                foreach (var item in result)
                {
                    if (!item.Void)
                    {
                        int datediff = (DateTime.Now - item.DateTime).Days;
                        if (item.CB > 0)
                        {
                            metroGrid1.Rows.Add(item.ID, metroGrid1.Rows.Count + 1, item.CustomerName, item.Address, item.Mobile, item.CreditLimit, item.CB);
                            if (datediff > 20)
                                metroGrid1.Rows[index].DefaultCellStyle.BackColor = Color.Red;
                            else
                                metroGrid1.Rows[index].DefaultCellStyle.BackColor = Color.DarkSalmon;
                        }
                        else
                        {
                            metroGrid1.Rows.Add(item.ID, metroGrid1.Rows.Count + 1, item.CustomerName, item.Address, item.Mobile, item.CreditLimit, item.CB);
                            metroGrid1.Rows[index].DefaultCellStyle.BackColor = Color.PaleGreen;
                        }
                        index += 1;
                        
                    }
                }
                //var amount = context.Customers.Where(t => !t.Void && t.CB>0).OrderByDescending(t => t.ID).Sum(t=>t.CB);
                //metroGrid1.Rows.Add(0, "", "", "", "CreditAmount", "", amount);
                metroGrid1.ClearSelection();
            }
        }
        List<PrintCust> PCust = new List<PrintCust>();

        private void metroGrid1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
