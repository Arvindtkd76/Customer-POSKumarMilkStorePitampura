using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Extension
{
    public partial class NormalTextBox : MetroFramework.Controls.MetroTextBox
    {
        protected override void OnKeyPress(System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) { e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}"); }
            base.OnKeyPress(e);
        }
    }
}
