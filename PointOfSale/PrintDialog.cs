using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PointOfSale.Extension;

namespace PointOfSale
{
    public partial class PrintDialog : Form
    {
        public PrintDialog()
        {
            InitializeComponent();
        }
        protected override void OnLoad(EventArgs e)
        {
            txtInvoice.Focus();
            txtInvoice.Text =GlobalData.NoOfCopiesForInvoice.ToString();
            txtKOT.Text = GlobalData.NoOfCopiesForKOT.ToString();
            cmbPrint.SelectedIndex = GlobalData.PrintKOTorInvoice;
        }


        ///// <summary>
        ///// To disable Close event on the Form
        ///// </summary>
        //private const int CP_NOCLOSE_BUTTON = 0x200;
        //protected override CreateParams CreateParams
        //{
        //    get
        //    {
        //        CreateParams myCp = base.CreateParams;
        //        myCp.ClassStyle = myCp.ClassStyle | CP_NOCLOSE_BUTTON;
        //        return myCp;
        //    }
        //} 

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtInvoice.Text))
            {
                MessageBox.Show("Please enter no of Invoice to print");
                return;
            }
            else if (string.IsNullOrEmpty(txtKOT.Text))
            {
                MessageBox.Show("Please enter no of KOT to print");
                return;
            }
            else
            {
                GlobalData.NoOfCopiesForInvoice = Convert.ToByte(txtInvoice.Text);
                GlobalData.NoOfCopiesForKOT = Convert.ToByte(txtKOT.Text);
                GlobalData.PrintKOTorInvoice = (byte)((Invoice)Enum.Parse(typeof(Invoice), cmbPrint.SelectedItem.ToString()));
                DialogResult = System.Windows.Forms.DialogResult.OK;
            }
        }

        private void txtInvoice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (txtInvoice.Text != string.Empty)
                {
                    e.Handled = true; SendKeys.Send("{TAB}");
                }
            }

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void cmbPrint_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbPrint.SelectedText != string.Empty)
                {
                    { e.Handled = true; SendKeys.Send("{TAB}"); }
                }
            }
        }

        private void cmbPrint_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.KeyChar = e.KeyChar.ToString().ToUpper()[0];
            base.OnKeyPress(e);
        }
    }
}
