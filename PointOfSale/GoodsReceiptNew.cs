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
    public partial class GoodsReceiptNew : Form
    {
        public int invoiceNumber { get; set; }
        public GoodsReceiptNew()
        {
            InitializeComponent();
        }

        //protected override void OnShown(EventArgs e)
        //{
        //    btnSelect.Focus();
        //}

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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
        //    if (!isConnected())
        //    {
        //        MessageBox.Show("Please Connect SmartCardReader to Machine.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        return;
        //    }
        //    string cardSerailNumber = SelectCard();


        //    if (string.IsNullOrEmpty(cardSerailNumber))
        //    {
        //        MessageBox.Show("Please Place your card on the SmartCardReader.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        return;
        //    }

        //    using (Context context = new Context())
        //    {
        //        Login();
        //        string readValue = Read().Replace('\0', ' ').Trim();
        //        try
        //        {
        //            int i = Convert.ToInt32(readValue);
        //            if (!string.IsNullOrEmpty(readValue))
        //            {
        //                var customerDetail = context.Customers.FirstOrDefault(t => t.ID.Equals(i));
        //                if (customerDetail != null)
        //                {
        //                    txtCardNumber.Text = customerDetail.ID.ToString();
        //                    lblUserName.Text = "UserName: " + customerDetail.CustomerName;
        //                    lblMobile.Text = "Mobile: " + customerDetail.Mobile;
        //                    lblCardBalance.Text = "Avbl Credit Limit: " + (customerDetail.CB < 0 ? customerDetail.CB * -1 : customerDetail.CB);
        //                    lblCreditLimit.Text = "Credit Limit: " + customerDetail.CreditLimit.ToString();
        //                    txtAmount.Focus();
        //                }
        //            }
        //        }
        //        catch
        //        {
        //            MessageBox.Show("Please Contact to Administrator!!!");
        //        }
        //    }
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

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            //decimal previosBalance;
            //decimal netBalance;
            //if (string.IsNullOrEmpty(txtCardNumber.Text))
            //{
            //    MessageBox.Show("Please Select Card First!!!");
            //    btnSelect.Focus();
            //    return;
            //}

            //if (string.IsNullOrEmpty(txtAmount.Text) || Convert.ToInt32(txtAmount.Text) == 0)
            //{
            //    MessageBox.Show("Please Enter Amount!!!");
            //    txtAmount.Focus();
            //    return;
            //}

            //using (Context context = new Context())
            //{
            //    int i = Convert.ToInt32(txtCardNumber.Text);
            //    var customerDetail = context.Customers.FirstOrDefault(t => t.ID.Equals(i));
            //    if (customerDetail != null)
            //    {
            //        txtCardNumber.Text = customerDetail.ID.ToString();
            //        lblUserName.Text = "UserName: " + customerDetail.CustomerName;
            //        lblMobile.Text = "Mobile: " + customerDetail.Mobile;
            //        lblCardBalance.Text = "Card Balance: " + customerDetail.CB.ToString();
            //        previosBalance = customerDetail.CB < 0 ? customerDetail.CB * -1 : customerDetail.CB;
            //        previosBalance = customerDetail.CB;
            //        lblCreditLimit.Text = "Credit Limit: " + customerDetail.CreditLimit.ToString();

            //        try
            //        {
            //            if (btnSubmit.Text == "Submit")
            //            {
            //                var x = new Models.SmartCardTransaction
            //                {
            //                    Amount = Convert.ToDecimal(txtAmount.Text),
            //                    CardNumber = i,
            //                    Datetime = DateTime.Now,
            //                    Remark = txtRemark.Text,
            //                };
            //                customerDetail.SmartCardTransactions.Add(x);
            //                customerDetail.CB += Convert.ToDecimal(txtAmount.Text);
            //                  netBalance = customerDetail.CB < 0 ? customerDetail.CB * -1 : customerDetail.CB;
            //                netBalance = customerDetail.CB;
            //                context.SaveChanges();
            //                MessageBox.Show("Transaction Done!!!");

            //                POSApplication.Report.rptInvoiceNew report = new POSApplication.Report.rptInvoiceNew(x, netBalance, previosBalance);
            //                POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
            //                report.ShowPreviewDialog();
            //            }

            //            else
            //            {
            //                var smartCardTransaction = context.SmartCardTransactions.FirstOrDefault(t => t.ID.Equals(id));
            //                if (smartCardTransaction != null)
            //                {
            //                    decimal CurrentAmount = Convert.ToDecimal(txtAmount.Text);
            //                    customerDetail.CB = customerDetail.CB - smartCardTransaction.Amount + CurrentAmount;
            //                    smartCardTransaction.Amount = CurrentAmount;
            //                    smartCardTransaction.Remark = txtRemark.Text;
            //                    context.SaveChanges();
            //                    MessageBox.Show("Updated Successfully!!!");
            //                }
                           
            //            }

            //        }
            //        catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            //        {

            //            Exception raise = dbEx;
            //            foreach (var validationErrors in dbEx.EntityValidationErrors)
            //            {
            //                foreach (var validationError in validationErrors.ValidationErrors)
            //                {
            //                    string message = string.Format("{0}:{1}",
            //                        validationErrors.Entry.Entity.ToString(),
            //                        validationError.ErrorMessage);
            //                     raise a new exception nesting  
            //                     the current instance as InnerException  
            //                    raise = new InvalidOperationException(message, raise);
            //                }
            //            }

            //        }
            //        ClearControl();
            //    }
            //}
        }

        private void ClearControl()
        {
            //txtCardNumber.Text = string.Empty;
            //txtAmount.Text = string.Empty;
            //txtRemark.Text = string.Empty;
            lblCardBalance.Text = string.Empty;
            lblCreditLimit.Text = string.Empty;
            lblMobile.Text = string.Empty;
            lblUserName.Text = string.Empty;
            btnSubmit.Text = "Submit";
            
            id = 0;
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControl();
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
            //using (InvoiceDialogNew inv = new InvoiceDialogNew(i))
            //{
            //    if (inv.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            //    {
            //        try
            //        {

            //            invoiceNumber = inv.invoiceNumber;
            //            using (Context context = new Context())
            //            {
            //                var xx = context.SmartCardTransactions.ToList().FirstOrDefault(t => t.ID.Equals(invoiceNumber));
            //                id = xx.ID;
            //                txtAmount.Text = xx.Amount.ToString();
            //                txtRemark.Text = xx.Remark;
            //                dtTime.Text = xx.Datetime.ToString();
            //                btnSubmit.Text = "Update";
            //            }
            //        }
            //        catch (Exception ex)
            //        {
            //            throw;
            //        }

            //    }
            //}
        }

        private void txtRemark_Click(object sender, EventArgs e)
        {

        }

        private void metroLabel2_Click(object sender, EventArgs e)
        {

        }

       




    }
}
