using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VBet.VbetExtensions
{
    public partial class VBetTextBox: TextBox
    {
        protected override void OnCreateControl()
        {
            base.OnCreateControl();

            if (!DesignMode)
            {
                CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            }
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {


            if (e.KeyChar == 13) { e.Handled = true; SendKeys.Send("{TAB}"); }



            //if (e.KeyChar == 13)
            //{
            //    if (this.Text != string.Empty)
            //    {
            //        e.Handled = true; SendKeys.Send("{TAB}");
            //    }
            //}
            base.OnKeyPress(e);
        }



    }
}
