using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PointOfSale
{
    public partial class SendRequestForm : Form
    {
        public SendRequestForm()
        {
            InitializeComponent();
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Microsoft.Win32.Registry.SetValue(SystemDetail.path, "SECMAN0", SystemDetail.Block);
        }

        private void sendRequestButton_Click(object sender, EventArgs e)
        {
            try
            {
                TopLevelControl.Cursor = Cursors.WaitCursor;
                if (!string.IsNullOrWhiteSpace(textBox1.Text) && !string.IsNullOrWhiteSpace(textBox2.Text) && !string.IsNullOrWhiteSpace(txtLog.Text) && !string.IsNullOrWhiteSpace(txtP.Text))
                {
                    Text = SystemDetail.SendRequest(textBox1.Text, textBox2.Text,txtLog.Text, txtP.Text);
                    if (!string.IsNullOrEmpty(Text))
                    {
                        Microsoft.Win32.Registry.SetValue(SystemDetail.path, "MC", Text);
                        SystemDetail.WriteNewLog("Registered Code is " + Text);
                    }
                    button2.Enabled = true;
                }
            }
            catch
            {
                Text = "Request Failed";
            }
            finally
            {
                TopLevelControl.Cursor = Cursors.Default;
            }
        }

        private void AcceptUserInformation()
        {
            try
            {
                if (SystemDetail.RegisterApp())
                {
                   
                   // VBet.Data.Extension.InfoCheck.WriteInfo();
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    throw new Exception();
                }
            }
            catch
            {
                //LogBook.ShowDialog(LogBook.ErrorCodes.SDAUI_RegistrationFailed, null, LogBook.LogAction.Validation, LogBook.InteractionLevel.Security);
                DialogResult = DialogResult.Cancel;
            }

            Close();
        }

        public static bool PickUserInformation()
        {
          //  SystemDetail.WriteLog("PickUserInformation: Started");
            bool success = SystemDetail.RegisterApp();
       //     SystemDetail.WriteLog("PickUserInformation: Ended");

            try
            {
                if (success)
                {
                    return true;
                }
                else
                {
                    using (SendRequestForm pickDialog = new SendRequestForm())
                    {
                        return (pickDialog.ShowDialog() == DialogResult.OK);
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(string.Format("{0}{1}{1}{2}.{3}", exception.Message, Environment.NewLine, exception.TargetSite.DeclaringType.Name, exception.TargetSite.Name), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }


            return false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AcceptUserInformation();
        }

        private void SendRequestForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsLetterOrDigit(e.KeyChar)     // Allowing only any letter OR Digit

           || e.KeyChar == '\b' || e.KeyChar==(char) 32)                 // Allowing BackSpace character
            {
                e.Handled = false;
            }

            else
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

       
    }
}
