using PointOfSale.DataContext;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PointOfSale
{
    public partial class NewTransaction : Form
    {
        public int invoiceNumber { get; set; }
       
       
        public NewTransaction()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            LoadCustomer();
            cmbCustomer.SelectedIndex = -1;
           
        }

        private void label5_Click(object sender, EventArgs e)
        {
            //var optionsBuilder = new DbContextOptionsBuilder();
            //optionsBuilder.UseInMemoryStore();
            //using (var ctx = new SimpleContext(optionsBuilder.Options))
            //{
            //    var parent = new Parent
            //    {
            //        Id = Guid.NewGuid(),
            //        Name = "John"
            //    };
            //    var child = new Child { Name = "Dave", Id = Guid.NewGuid(), Parent = parent };
            //    ctx.Children.Add(child);
            //    ctx.SaveChanges();
            //}
        }
        private void LoadCustomer()
        {

            using (Context context = new Context())
            {
                List<KeyValuePair<int, string>> customer = context.Customers.Where(t => !t.Void && t.ID != 1).OrderBy(t=>t.CustomerName)
          .Select(o => new { custID = o.ID, custName = o.Mobile + "-" + o.CustomerName })// only two fields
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



        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            //if (!isConnected())
            //{
            //    MessageBox.Show("Please Connect SmartCardReader to Machine.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return;
            //}
            //string cardSerailNumber = SelectCard();


            //if (string.IsNullOrEmpty(cardSerailNumber))
            //{
            //    MessageBox.Show("Please Place your card on the SmartCardReader.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return;
            //}

            //using (Context context = new Context())
            //{
            //    Login();
            //    string readValue = Read().Replace('\0', ' ').Trim();
            //    try
            //    {
            //        int i = Convert.ToInt32(readValue);
            //        if (!string.IsNullOrEmpty(readValue))
            //        {
            //            var customerDetail = context.Customers.FirstOrDefault(t => t.ID.Equals(i) && t.SmartCardSerialNumber.Equals(cardSerailNumber));
            //            if (customerDetail != null)
            //            {
            //                txtCardNumber.Text = customerDetail.ID.ToString();
            //                txtUserName.Text = "CustomerName: " + customerDetail.CustomerName;
            //                txtMobile.Text = "Mobile: " + customerDetail.Mobile;
            //                if (customerDetail.CB > 0)
            //                    txtCardBalance.Text = "Credit Amount: " + customerDetail.CB;
            //                else if (customerDetail.CB < 0)
            //                    txtCardBalance.Text = "Debit Amount: " + customerDetail.CB;
            //                else
            //                    txtCardBalance.Text = "Credit Amount: " + customerDetail.CB;
            //                //txtCardBalance.Text = "Avbl Credit Limit: " + (customerDetail.CB > 0 ? customerDetail.CB : customerDetail.CB);
            //                txtCreditLimit.Text = "Credit Limit: " + customerDetail.CreditLimit.ToString();
            //                txtAmount.Focus();
            //            }
            //        }
            //    }
            //    catch
            //    {
            //        MessageBox.Show("Please Contact to Administrator!!!");
            //    }
            //}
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
                //DisplayMessage("Read Block Success");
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



        private int g_rHandle, g_retCode;
        public static byte g_Sec;
        private byte[] g_pKey = new byte[6];
        private bool g_isConnected = false;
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

        private void SaveData()
        {
            decimal previosBalance=0;
            decimal netBalance;
            if (string.IsNullOrEmpty(txtCardNumber.Text))
            {
                MessageBox.Show("Please Select Card First!!!");
                btnSelect.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtAmount.Text) || Convert.ToDecimal(txtAmount.Text) == 0)
            {
                MessageBox.Show("Please Enter Amount!!!");
                txtAmount.Focus();
                return;
            }
        
            using (Context context = new Context())
            {
                int i = Convert.ToInt32(txtCardNumber.Text);
                var customerDetail = context.Customers.FirstOrDefault(t => t.ID.Equals(i));
                if (customerDetail != null)
                {
                    //txtCardNumber.Text = customerDetail.ID.ToString();
                    //txtUserName.Text = "UserName: " + customerDetail.CustomerName;
                    //txtMobile.Text = "Mobile: " + customerDetail.Mobile;
                    //txtCardBalance.Text = "Card Balance: " + customerDetail.CB.ToString();
                    //previosBalance = customerDetail.CB < 0 ? customerDetail.CB * -1 : customerDetail.CB;
                    previosBalance = customerDetail.CB;
                    //txtCreditLimit.Text = "Credit Limit: " + customerDetail.CreditLimit.ToString();

                    try
                    {
                        if (btnSubmit.Text == "Submit")
                        {
                            var x = new Models.SmartCardTransaction
                            {
                                Amount = Convert.ToDecimal(txtAmount.Text),
                                CardNumber = i,
                                IsCredit = (radioButtonCredit.Checked==true ? false : true),
                                Datetime = dtTime.Value,
                                Remark = txtRemark.Text,
                            };
                            customerDetail.SmartCardTransactions.Add(x);
                            customerDetail.CB=(radioButtonCredit.Checked==true ? customerDetail.CB += Convert.ToDecimal(txtAmount.Text):customerDetail.CB -= Convert.ToDecimal(txtAmount.Text));
                            netBalance = customerDetail.CB;
                            if (customerDetail.CreditLimit > 0)
                            {
                                if (netBalance <= -50)
                                {
                                    decimal bal = netBalance * -1;
                                    if (customerDetail.CreditLimit <= bal)
                                    {
                                        context.SaveChanges();
                                        POSApplication.Report.rptInvoiceNew report = new POSApplication.Report.rptInvoiceNew(x, netBalance, previosBalance, customerDetail.CreditLimit);
                                        POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                                        report.PrintingSystem.StartPrint += Invoice_StartPrint;
                                        report.Print();

                                    }
                                    else if (customerDetail.CreditLimit >= bal)
                                    {
                                        if (MessageBox.Show("Debit Limit has been below !!!" + Environment.NewLine + "Do You want continue !!!", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == System.Windows.Forms.DialogResult.Yes)
                                        {
                                            context.SaveChanges();
                                            POSApplication.Report.rptInvoiceNew report = new POSApplication.Report.rptInvoiceNew(x, netBalance, previosBalance, customerDetail.CreditLimit);
                                            POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                                            report.PrintingSystem.StartPrint += Invoice_StartPrint;
                                            report.Print();
                                        }
                                        else
                                        {
                                            customerDetail.SmartCardTransactions.Remove(x);
                                            ClearControl();

                                        }
                                    }

                                }
                                else 
                                {
                                    MessageBox.Show("Your have not perfect debit amount !!!" + Environment.NewLine + "Please Add Debit Amount in Your Card !!!", "Information");
                                    customerDetail.SmartCardTransactions.Remove(x);
                                    ClearControl();
                                    return;
                                }
                              


                            }
                            else
                            {
                                context.SaveChanges();
                                POSApplication.Report.rptInvoiceNew report = new POSApplication.Report.rptInvoiceNew(x, netBalance, previosBalance, customerDetail.CreditLimit);
                                POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                                report.PrintingSystem.StartPrint += Invoice_StartPrint;
                                report.Print();

                            }

                            //if (netBalance > customerDetail.CreditLimit)
                            //{
                            //    if (MessageBox.Show("Credit Limit has been exceed !!!" + Environment.NewLine + "Do You want continue !!!", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == System.Windows.Forms.DialogResult.Yes)
                            //    {

                            //        context.SaveChanges();
                                  

                            //        POSApplication.Report.rptInvoiceNew report = new POSApplication.Report.rptInvoiceNew(x, netBalance, previosBalance, customerDetail.CreditLimit);
                            //        POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                                
                            //        report.PrintingSystem.StartPrint += Invoice_StartPrint;
                            //        report.Print();
                            //    }
                            //    else
                            //    {
                            //        customerDetail.SmartCardTransactions.Remove(x);
                            //        ClearControl();
                            //    }
                            //}
                            //else
                            //{
                            //    context.SaveChanges();
                               

                            //    POSApplication.Report.rptInvoiceNew report = new POSApplication.Report.rptInvoiceNew(x, netBalance, previosBalance, customerDetail.CreditLimit);
                            //    POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                               
                            //    report.PrintingSystem.StartPrint += Invoice_StartPrint;
                            //    report.Print();
                            //}
                        }

                        else
                        {
                            var smartCardTransaction = context.SmartCardTransactions.FirstOrDefault(t => t.ID.Equals(id));
                            if (smartCardTransaction != null)
                            {
                                var x = new Models.SmartCardTransaction
                                { 
                                    ID=id,
                                    Amount = Convert.ToDecimal(txtAmount.Text),
                                    CardNumber = i,
                                    IsCredit = (radioButtonCredit.Checked == true ? false : true),
                                    Datetime = dtTime.Value,
                                    Remark = txtRemark.Text,
                                };

                                decimal CurrentAmount = Convert.ToDecimal(txtAmount.Text);
                               
                                if(smartCardTransaction.IsCredit)
                                    customerDetail.CB = customerDetail.CB + smartCardTransaction.Amount - CurrentAmount;
                                else
                                customerDetail.CB = customerDetail.CB - smartCardTransaction.Amount + CurrentAmount;
                                smartCardTransaction.Datetime = dtTime.Value;
                                smartCardTransaction.Amount = CurrentAmount;
                                smartCardTransaction.Remark = txtRemark.Text;
                                netBalance = customerDetail.CB;
                                if (customerDetail.CreditLimit > 0)
                                {
                                    if (netBalance <= -50)
                                    {
                                       context.SaveChanges();
                                      MessageBox.Show("Updated Successfully!!!");
                                      POSApplication.Report.rptInvoiceNew report = new POSApplication.Report.rptInvoiceNew(x, netBalance, previosBalance - Convert.ToDecimal(txtAmount.Text), customerDetail.CreditLimit);
                                      POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                                      report.PrintingSystem.StartPrint += Invoice_StartPrint;
                                      report.Print();
                                    }
                                    else
                                    {
                                        MessageBox.Show("Your have not perfect debit amount !!!" + Environment.NewLine + "Please Add Debit Amount in Your Card !!!", "Information");
                                        ClearControl();
                                        return;
                                    }

                                  
                                }
                                else
                                {
                                    context.SaveChanges();
                                    MessageBox.Show("Updated Successfully!!!");
                                    POSApplication.Report.rptInvoiceNew report = new POSApplication.Report.rptInvoiceNew(x, netBalance, previosBalance - Convert.ToDecimal(txtAmount.Text), customerDetail.CreditLimit);
                                    POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                                    report.PrintingSystem.StartPrint += Invoice_StartPrint;
                                    report.Print();
                                }
                            }
                           
                        }
                    }
                    catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                    {

                        Exception raise = dbEx;
                        foreach (var validationErrors in dbEx.EntityValidationErrors)
                        {
                            foreach (var validationError in validationErrors.ValidationErrors)
                            {
                                string message = string.Format("{0}:{1}",
                                    validationErrors.Entry.Entity.ToString(),
                                    validationError.ErrorMessage);
                                // raise a new exception nesting  
                                // the current instance as InnerException  
                                raise = new InvalidOperationException(message, raise);
                            }
                        }

                    }
                    ClearControl();


                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
              SaveData();
        }        
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (string.IsNullOrEmpty(txtCardNumber.Text))
            {
                return false;
            }

            if (string.IsNullOrEmpty(txtAmount.Text) || Convert.ToDecimal(txtAmount.Text) == 0)
            {
               return false;
            }
            if (keyData == Keys.Enter)
            {
                SaveData();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void Invoice_StartPrint(object sender, DevExpress.XtraPrinting.PrintDocumentEventArgs e)
        {
            e.PrintDocument.PrinterSettings.Copies =1;
        }

        private void ClearControl()
        {
            cmbCustomer.SelectedIndex = -1;
            txtCardNumber.Text = string.Empty;
            txtAmount.Text = string.Empty;
            txtRemark.Text = string.Empty;
            txtCardBalance.Text = string.Empty;
            txtCreditLimit.Text = string.Empty;
            txtMobile.Text = string.Empty;
            txtUserName.Text = string.Empty;
            radioButtonCredit.Checked = true;
            radioButtonCredit.Enabled = true;
            radioButtonDebit.Enabled = true;
            dtTime.Value = DateTime.Now;
            btnSubmit.Text = "Submit";
            btnSelect.Focus();
            id = 0;
           
            //timer1.Start();
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControl();
            timer1.Start();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        int id = 0;
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //if (string.IsNullOrEmpty(txtCardNumber.Text))
            //{
            //    MessageBox.Show("Please Select Card First!!!");
            //    btnSelect.Focus();
            //    return;
            //}
            //int i = Convert.ToInt32(txtCardNumber.Text);
            using (InvoiceDialogNew inv = new InvoiceDialogNew())
            {
                if (inv.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    try
                    {

                        invoiceNumber = inv.invoiceNumber;
                        using (Context context = new Context())
                        {
                            var xx = context.SmartCardTransactions.ToList().FirstOrDefault(t => t.ID.Equals(invoiceNumber));
                            if (xx != null)
                            {
                                id = xx.ID;
                                cmbCustomer.SelectedValue = xx.CustomerID;
                                txtCardNumber.Text = xx.CardNumber.ToString();
                                txtAmount.Text = xx.Amount.ToString();
                                txtRemark.Text = xx.Remark;
                                radioButtonCredit.Enabled = true;
                                radioButtonDebit.Enabled = true;
                                if (xx.IsCredit == false)
                                {
                                    radioButtonCredit.Checked = true;
                                    radioButtonDebit.Enabled = false;
                                }
                                else
                                {
                                    radioButtonDebit.Checked = true;
                                    radioButtonCredit.Enabled = false;
                                }
                                dtTime.Text = xx.Datetime.ToString();

                                var customerDetail = context.Customers.FirstOrDefault(t => t.ID.Equals(xx.CustomerID));
                                if (customerDetail != null)
                                {
                                    cmbCustomer.SelectedValue = customerDetail.ID;
                                   
                                    txtUserName.Text = "CustomerName: " + customerDetail.CustomerName;
                                    txtMobile.Text = "Mobile: " + customerDetail.Mobile;
                                    if (customerDetail.CB > 0)
                                        txtCardBalance.Text = "Credit Amount: " + customerDetail.CB;
                                    else if (customerDetail.CB < 0)
                                        txtCardBalance.Text = "Debit Amount: " + customerDetail.CB;
                                    else
                                        txtCardBalance.Text = "Credit Amount: " + customerDetail.CB;
                                    //txtCardBalance.Text = "Avbl Credit Limit: " + (customerDetail.CB > 0 ? customerDetail.CB : customerDetail.CB);
                                    txtCreditLimit.Text = "Address: " + customerDetail.Address;
                                    txtAmount.Focus();
                                }


                                btnSubmit.Text = "Update";


                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }

                }
            }
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (e.KeyChar == '.' && txtAmount.Text.IndexOf('.') > -1))
                e.Handled = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            AutoCardSelect();
            timer1.Stop();

        }
       
       
        private void AutoCardSelect()
        {
            if (!isConnected())
            {
                //MessageBox.Show("Please Connect SmartCardReader to Machine.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string cardSerailNumber = SelectCard();


            if (string.IsNullOrEmpty(cardSerailNumber))
            {
                //MessageBox.Show("Please Place your card on the SmartCardReader.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

          
            using (Context context = new Context())
            {
                Login();
                string readValue = Read().Replace('\0', ' ').Trim();
                string DECID = EncryptDecrypt(Convert.ToString(readValue), 200);
                try
                {
                    int i = Convert.ToInt32(DECID);
                   
                    if (!string.IsNullOrEmpty(readValue))
                    {
                        var customerDetail = context.Customers.FirstOrDefault(t => t.ID.Equals(i) && t.SmartCardSerialNumber.Equals(cardSerailNumber));
                        if (customerDetail != null)
                        {
                            cmbCustomer.SelectedValue = customerDetail.ID;
                            txtCardNumber.Text = customerDetail.ID.ToString();
                            txtUserName.Text = "CustomerName: " + customerDetail.CustomerName;
                            txtMobile.Text = "Mobile: " + customerDetail.Mobile;
                            if (customerDetail.CB > 0)
                                txtCardBalance.Text = "Credit Amount: " + customerDetail.CB;
                            else if (customerDetail.CB < 0)
                                txtCardBalance.Text = "Debit Amount: " + customerDetail.CB;
                            else
                                txtCardBalance.Text = "Credit Amount: " + customerDetail.CB;
                            //txtCardBalance.Text = "Avbl Credit Limit: " + (customerDetail.CB > 0 ? customerDetail.CB : customerDetail.CB);
                            txtCreditLimit.Text = "Address: " + customerDetail.Address;
                            txtAmount.Focus();
                             
                        }
                    }
                }
                catch
                {
                    MessageBox.Show("Smart Card Is Blank !!! " + Environment.NewLine + "Please Write the Smart Card On Customer Form !!! ");
                }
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

        private void cmbCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            using (Context context = new Context())
            {
               if (cmbCustomer.SelectedValue != null)
                {
                int cid = Convert.ToInt32(cmbCustomer.SelectedValue);
              
                var customerDetail = context.Customers.FirstOrDefault(t => t.ID.Equals(cid));
                if (customerDetail != null)
                {
                    cmbCustomer.SelectedValue = customerDetail.ID;
                    txtCardNumber.Text = customerDetail.ID.ToString();
                    txtUserName.Text = "CustomerName: " + customerDetail.CustomerName;
                    txtMobile.Text = "Mobile: " + customerDetail.Mobile;
                    if (customerDetail.CB > 0)
                        txtCardBalance.Text = "Credit Amount: " + customerDetail.CB;
                    else if (customerDetail.CB < 0)
                        txtCardBalance.Text = "Debit Amount: " + customerDetail.CB;
                    else
                        txtCardBalance.Text = "Credit Amount: " + customerDetail.CB;
                    //txtCardBalance.Text = "Avbl Credit Limit: " + (customerDetail.CB > 0 ? customerDetail.CB : customerDetail.CB);
                    txtCreditLimit.Text = "Address: " + customerDetail.Address;
                    txtAmount.Focus();
                  }

                  }
               else
               {
                   MessageBox.Show("This Customer is not Available!!");
                   cmbCustomer.SelectedIndex = -1;
                   cmbCustomer.Focus();
               }

               
            }
          
        }

        private void cmbCustomer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                using (Context context = new Context())
                {
                    if (cmbCustomer.SelectedValue != null)
                    {
                        int cid = Convert.ToInt32(cmbCustomer.SelectedValue);

                        var customerDetail = context.Customers.FirstOrDefault(t => t.ID.Equals(cid));
                        if (customerDetail != null)
                        {
                            cmbCustomer.SelectedValue = customerDetail.ID;
                            txtCardNumber.Text = customerDetail.ID.ToString();
                            txtUserName.Text = "CustomerName: " + customerDetail.CustomerName;
                            txtMobile.Text = "Mobile: " + customerDetail.Mobile;
                            if (customerDetail.CB > 0)
                                txtCardBalance.Text = "Credit Amount: " + customerDetail.CB;
                            else if (customerDetail.CB < 0)
                                txtCardBalance.Text = "Debit Amount: " + customerDetail.CB;
                            else
                                txtCardBalance.Text = "Credit Amount: " + customerDetail.CB;
                            //txtCardBalance.Text = "Avbl Credit Limit: " + (customerDetail.CB > 0 ? customerDetail.CB : customerDetail.CB);
                            txtCreditLimit.Text = "Address: " + customerDetail.Address;
                            txtAmount.Focus();
                        }

                    }
                    else
                    {
                        MessageBox.Show("This Customer is not Available!!");
                        cmbCustomer.SelectedIndex = -1;
                        cmbCustomer.Focus();
                    }


                }
            }
        }

        private void dtTime_ValueChanged(object sender, EventArgs e)
        {
           
            dtTime.Value = DateTime.Now;
            
           
        }
      
   
       

    }
}
