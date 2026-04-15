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
    public partial class SmartCardReader : Form
    {
        private int g_rHandle, g_retCode;
        public static byte g_Sec;
        private byte[] g_pKey = new byte[6];
        private bool g_isConnected = false;

        public SmartCardReader()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            Connect();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Select();
            Login();
            Read();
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

        private void DisplayMessage(string Message)
        {
           // lbMessage.Items.Add(Message);
           // lbMessage.SelectedIndex = lbMessage.Items.Count - 1;
        }

        private void Select()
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

                DisplayMessage("[X] " + ACR120U.GetErrMsg(g_retCode));

            else
            {
                DisplayMessage("Select Success");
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

                //Display Serial Number
               
                MessageBox.Show(SN + Environment.NewLine +  ACR120U.GetTagType1(TagType[0]));
                DisplayMessage("( i ) Card Serial Number: " + SN + " ( " + ACR120U.GetTagType1(TagType[0]) + " )");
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
            int ctr, tmpInt, PhysicalSector = 0;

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

                DisplayMessage("[X] " + ACR120U.GetErrMsg(g_retCode));

            else
            {
               // DisplayMessage("Login Success");
               // DisplayMessage("Log at Logical Sector: " + String.Format("{0}", Convert.ToInt16(g_Sec)));
               // DisplayMessage("Log at Physical Sector: " + String.Format("{0}", PhysicalSector));
               // DisplayMessage("Login Type index: " + string.Format("{0}", loginForm.cbLoginType.SelectedIndex));
            }
        }

        private void Read()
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

                DisplayMessage("[X] " + ACR120U.GetErrMsg(g_retCode));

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

                //DisplayMessage("Read Block " + String.Format("{0}", Blck) + ": " + dstr);

                textBox1.Text = dstr;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Read();
        }

      

        private void button4_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox3.Text))
            {
                Select();
                Login();
                Write();
                textBox3.Text = string.Empty;
            }
            else
            {
                MessageBox.Show("Please Enter Value to Write.");
                textBox3.Focus();
            }

        }

        public void Write()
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

                charArray = textBox3.Text.ToCharArray();
                inStr = textBox3.Text;
                for(ctr=0;ctr<textBox3.Text.Length;ctr++)
                {
                    dout[ctr] = Convert.ToByte(charArray[ctr]);
                }

			g_retCode = ACR120U.ACR120_Write(g_rHandle, Blck, ref dout[0]);
			if (g_retCode < 0)
	
				DisplayMessage("[X] " + ACR120U.GetErrMsg(g_retCode));
					
			else
			{
				DisplayMessage("Write Block Success");
				DisplayMessage("Write Block " + String.Format("{0}", Blck) + ": "+ inStr);
			}

		//}
        }
    }
}
