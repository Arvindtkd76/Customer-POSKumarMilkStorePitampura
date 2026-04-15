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
using System.Data.Entity;

namespace PointOfSale
{
    public partial class SmartCardReplace : Form
    {
        public SmartCardReplace()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        protected override void OnLoad(EventArgs e)
        {
          
            LoadCustomer();
            cmbCustomer.Text = "";
            
        }
      
        private void LoadCustomer()
        {

            using (Context context = new Context())
            {
                List<KeyValuePair<int, string>> customer = context.Customers.Where(t => !t.Void && t.ID!=1)
          .Select(o => new { custID = o.ID, custName = o.Mobile + "-" + o.CustomerName }) // only two fields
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbCustomer.Text = "";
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


        private void btnSubmit_Click(object sender, EventArgs e)
        {
           
            if (!isConnected())
            {
                MessageBox.Show("Please Connect SmartCardReader to Machine.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(cmbCustomer.Text) || Convert.ToInt32(cmbCustomer.SelectedValue)==0)
            {
                MessageBox.Show("Please select customer !!.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbCustomer.Focus();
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
                    int customerId = Convert.ToInt32(cmbCustomer.SelectedValue);
                      Customer update = context.Customers.FirstOrDefault(t => t.ID.Equals(customerId));
                      if (update != null)
                      {

                          update.SmartCardSerialNumber = cardSerailNumber;
                          Login();
                          string ENCID = EncryptDecrypt(Convert.ToString(update.ID), 200);
                          WriteIntoSmartCard(ENCID);
                          context.SaveChanges();
                          MessageBox.Show("Replace Card Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                      }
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
    }
}
