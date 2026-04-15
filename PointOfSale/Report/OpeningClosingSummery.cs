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
using PointOfSale.Models;
using PointOfSale.DataContext;
using System.Data.Entity;
namespace POSApplication.FormReport
{
    public partial class OpeningClosingSummery : Form
    {
        List<SaleSummeryAllCustomer> detailAll = new List<SaleSummeryAllCustomer>();
        public OpeningClosingSummery()
        {
            InitializeComponent();
        }
        protected override void OnLoad(EventArgs e)
        {
           LoadCustomer();
           cmbCustomer.SelectedIndex = -1;
        }

        private void LoadCustomer()
        {

            using (Context context = new Context())
            {
                List<KeyValuePair<int, string>> customer = context.Customers.Where(t => !t.Void && t.ID != 1)
          .Select(o => new { custID=o.ID, custName=o.Mobile +"-"+ o.CustomerName  }) // only two fields
          .AsEnumerable() // to clients memory
          .Select(o => new KeyValuePair<int, string>(o.custID, o.custName))
          .ToList();
                //cmbCategory.DataSource = vendornew;
                //cmbCategory.DisplayMember = "Value";
                //cmbCategory.ValueMember = "Key";

                cmbCustomer.DataSource = customer;
                cmbCustomer.DisplayMember = "Value";
                cmbCustomer.ValueMember = "Key";

            }
        }

        private void btnPriview_Click(object sender, System.EventArgs e)
        {
            //if (dateTimePicker1.Value > dateTimePicker2.Value)
            //    MessageBox.Show("End Date Must be greater than Start Date");
            //else
            //{
            //    using (Context context = new Context())
            //    {

            //        int sn = 1;
            //        int customerID = Convert.ToInt32(cmbCustomer.SelectedValue);
            //        detailAll = new List<SaleSummeryAllCustomer>();
            //        foreach (SmartCardTransaction trans in context.SmartCardTransactions.Include(t => t.Customer).Where(t => !t.Void && DbFunctions.TruncateTime(t.Datetime) >= dateTimePicker1.Value.Date && DbFunctions.TruncateTime(t.Datetime) <= dateTimePicker2.Value.Date && t.CustomerID == customerID))
            //        {

            //            //grdTransAmount.Rows.Add(trans.ID, sn++, trans.Customer.CustomerName, trans.Amount);
            //            detailAll.Add(new SaleSummeryAllCustomer
            //            {
                            
            //                CustomerName= trans.Customer.CustomerName,
            //                TransType=trans.IsCredit==true?"Debit":"Credit",
            //                date=trans.Datetime,
            //                SL = sn++,
            //                Amount = trans.Amount
            //            });


            //        }

            //        POSApplication.Report.rptSaleSummeryNew report = new Report.rptSaleSummeryNew(detailAll);
            //        //POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
            //        report.ShowPreviewDialog();
            //    }
            //}
        }

        private void btnsubmit_Click(object sender, System.EventArgs e)
        {
            //grdTransAmount.Rows.Clear();
            if (dateTimePicker1.Value > dateTimePicker2.Value)
                MessageBox.Show("End Date Must be greater than Start Date");
             else
            {
                using (Context context = new Context())
                {

                    int sn = 1;
                    int sn1 = 1;
                    int sn2 = 1;
                    int index = 0;
                    int index1 = 0;
                    int index2 = 0;
                    int customerID = Convert.ToInt32(cmbCustomer.SelectedValue);

                    decimal opcreditAmount = 0;
                    decimal opdebitAmount = 0;
                    decimal clcreditAmount = 0;
                    decimal cldebitAmount = 0;

                    decimal lastcreditAmount = 0;
                    decimal lastdebitAmount = 0;
                    
                    grdOpeningAmount.Rows.Clear();
                    grdClosingAmount.Rows.Clear();
                    grdLastAmount.Rows.Clear();
                    foreach (SmartCardTransaction trans in context.SmartCardTransactions.Include(t => t.Customer).Where(t => !t.Void && DbFunctions.TruncateTime(t.Datetime) < dateTimePicker1.Value.Date && t.CustomerID == customerID))
                    {
                        if (trans.IsCredit == true)
                        {
                            grdOpeningAmount.Rows.Add(sn++, trans.Customer.CustomerName, trans.Datetime, "", trans.Amount);
                            grdOpeningAmount.Rows[index].DefaultCellStyle.BackColor = Color.LightGreen;
                            opdebitAmount += trans.Amount;
                        }
                        else
                        {
                            grdOpeningAmount.Rows.Add(sn++, trans.Customer.CustomerName, trans.Datetime, trans.Amount, "");
                            grdOpeningAmount.Rows[index].DefaultCellStyle.BackColor = Color.LightSalmon;
                            opcreditAmount += trans.Amount;
                        }
                        index += 1;
                    }


                    foreach (SmartCardTransaction trans in context.SmartCardTransactions.Include(t => t.Customer).Where(t => !t.Void && DbFunctions.TruncateTime(t.Datetime) >= dateTimePicker1.Value.Date && DbFunctions.TruncateTime(t.Datetime) <= dateTimePicker2.Value.Date && t.CustomerID == customerID))
                    {
                        if (trans.IsCredit == true)
                        {
                            grdClosingAmount.Rows.Add(sn1++, trans.Customer.CustomerName, trans.Datetime, "", trans.Amount);
                            grdClosingAmount.Rows[index1].DefaultCellStyle.BackColor = Color.LightGreen;
                            cldebitAmount += trans.Amount;
                        }
                        else
                        {
                            grdClosingAmount.Rows.Add(sn1++, trans.Customer.CustomerName, trans.Datetime, trans.Amount, "");
                            grdClosingAmount.Rows[index1].DefaultCellStyle.BackColor = Color.LightSalmon;
                            clcreditAmount += trans.Amount;
                        }
                        index1 += 1;
                    }

                    foreach (SmartCardTransaction trans in context.SmartCardTransactions.Include(t => t.Customer).Where(t => !t.Void &&  DbFunctions.TruncateTime(t.Datetime) >dateTimePicker2.Value.Date && t.CustomerID == customerID))
                    {
                        if (trans.IsCredit == true)
                        {
                            grdLastAmount.Rows.Add(sn2++, trans.Customer.CustomerName, trans.Datetime, "", trans.Amount);
                            grdLastAmount.Rows[index2].DefaultCellStyle.BackColor = Color.LightGreen;
                            lastdebitAmount += trans.Amount;
                        }
                        else
                        {
                            grdLastAmount.Rows.Add(sn2++, trans.Customer.CustomerName, trans.Datetime, trans.Amount, "");
                            grdLastAmount.Rows[index2].DefaultCellStyle.BackColor = Color.LightSalmon;
                            lastcreditAmount += trans.Amount;
                        }
                        index2 += 1;
                    }
                  opCreditAmoint.Text= opcreditAmount.ToString();
                  opDebitAmount.Text = opdebitAmount.ToString();
                  ClCreditAmount.Text = clcreditAmount.ToString();
                  ClDebitAmount.Text = cldebitAmount.ToString();
                  LastCreditAmount.Text = lastcreditAmount.ToString();
                  LastDebitAmount.Text = lastdebitAmount.ToString();
                  TotalCredit.Text = (opcreditAmount + clcreditAmount + lastcreditAmount).ToString();
                  TotalDebit.Text = (opdebitAmount + cldebitAmount + lastdebitAmount).ToString();
                }
            }
           
        }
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
   

        private void buttonSearch_Click(object sender, EventArgs e)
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

                string readValue = Read().Replace('\0', ' ').Trim();
                string DECID = EncryptDecrypt(Convert.ToString(readValue), 200);
                int i = Convert.ToInt32(DECID);
                if (!string.IsNullOrEmpty(readValue))
                {
                    var customerDetail = context.Customers.FirstOrDefault(t => t.ID.Equals(i));
                    if (customerDetail != null)
                    {

                        cmbCustomer.SelectedValue = customerDetail.ID;
                       
                    }
                    else
                        MessageBox.Show("Customer Not Found!!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                else
                    MessageBox.Show("Customer Not Found!!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

       

       
    }
}
