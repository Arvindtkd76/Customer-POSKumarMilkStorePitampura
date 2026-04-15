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
    public partial class PromotionalMessage : Form
    {
        public PromotionalMessage()
        {
            InitializeComponent();
        }

        private void PromotionalMessage_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using(BSWS.BSWS consumeWebService = new BSWS.BSWS())
            {
               System.Xml.XmlElement xmlResult;
                string strSenderNo =string.Empty;

                //Bind the results of SubmitSMS to lblResult
                if (string.IsNullOrEmpty(txtMobileNos.Text) && string.IsNullOrEmpty(txtScheduleDateTime.Text) && string.IsNullOrEmpty(txtRetryMin.Text) && string.IsNullOrEmpty(txtSenderID.Text))
                {
                    //Check Amount Balance
                    xmlResult = consumeWebService.BSAcBalance(txtUserID.Text, txtPassword.Text) as System.Xml.XmlElement;
                    lblText.Text = "Your Account Balance :";
                    lblResult.Text = xmlResult.InnerText.ToString() + "SMS";
                }

                else
                {
                    xmlResult = consumeWebService.SubmitSMS(txtUserID.Text, txtPassword.Text, txtMobileNos.Text, txtMsg.Text, txtScheduleDateTime.Text, Convert.ToInt32(txtRetryMin.Text), txtSenderID.Text, strSenderNo) as System.Xml.XmlElement;
                    lblText.Text = "Response :";
                    lblResult.Text = xmlResult.InnerText.ToString();
                }

                //Similarly you can add code for change password a
                // Add Text Field for new password in desing view
                // xmlResult = consumeWebService.BSChangePwd(txtUserId.Text, txtPassword.Text, txtNewPassword.Text);
                // lblResult.Text = xmlResult.InnerText.ToString();
            }
        }

     
    }
}
