using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PointOfSale.Extension
{
    public partial class NumericBox : TextBox
    {
        public bool AllowDecimal { get; set; }

        public bool AllowHotKey { get; set; }

        public bool AllowNegative { get; set; }

        public bool NoPreference { get; set; }

        public bool HasValue
        {
            get
            {
                decimal temp = 0;
                return (decimal.TryParse(Text, out temp) && temp != 0);
            }
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();

            if (!DesignMode)
            {
                Text = string.Empty;
                TextAlign = HorizontalAlignment.Right;
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
        }

        protected override void OnEnter(EventArgs e)
        {
            SelectAll();
            base.OnEnter(e);
        }

        protected override void OnLeave(EventArgs e)
        {
            decimal temp = 0;

            if (decimal.TryParse(Text, out temp))
            {
                if (false && !NoPreference)
                 // if (GOBD.AllowDecimal && !NoPreference)
                {
                    Text = string.Format("{0:0.00}", temp);
                }
                else if (AllowDecimal)
                    Text = string.Format("{0:0.0000}", temp);
                else
                    Text = string.Format("{0:0}", temp);
            }

            base.OnLeave(e);
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) { e.Handled = true; SendKeys.Send("{TAB}"); }

            if (AllowHotKey)
            {
                try
                {
                    if (Convert.ToDecimal(Text) > 0)
                    {
                        //switch (e.KeyChar)
                        //{
                        //    case 'Q':
                        //    case 'q':
                        //        if (AllowDecimal || (GOBD.AllowDecimal && !NoPreference))
                        //            Text = string.Format("{0:0.00}", (250 * Convert.ToDecimal(Text)));
                        //        else
                        //            Text = string.Format("{0:0}", (25000 * Convert.ToDecimal(Text)));

                        //        SelectAll();
                        //        e.Handled = true;
                        //        break;
                        //    case 'T':
                        //    case 't':
                        //        if (AllowDecimal || (GOBD.AllowDecimal && !NoPreference))
                        //            Text = string.Format("{0:0.00}", (100 * Convert.ToDecimal(Text)));
                        //        else
                        //            Text = string.Format("{0:0}", (10000 * Convert.ToDecimal(Text)));

                        //        SelectAll();
                        //        e.Handled = true;
                        //        break;
                        //    case 'L':
                        //    case 'l':
                        //        if (AllowDecimal || (GOBD.AllowDecimal && !NoPreference))
                        //            Text = string.Format("{0:0.00}", (1000 * Convert.ToDecimal(Text)));
                        //        else
                        //            Text = string.Format("{0:0}", (100000 * Convert.ToDecimal(Text)));

                        //        SelectAll();
                        //        e.Handled = true;
                        //        break;
                        //}
                    }
                }
                catch
                { }
            }

            if (AllowDecimal || (false && !NoPreference))
               // if (AllowDecimal || (GOBD.AllowDecimal && !NoPreference))
            {
                if (AllowNegative)
                {
                    if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.') && (e.KeyChar != '-')) || (SelectedText != Text && e.KeyChar == '.' && Text.IndexOf('.') > -1))
                        e.Handled = true;
                }
                else
                {
                    if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (SelectedText != Text && e.KeyChar == '.' && Text.IndexOf('.') > -1))
                        e.Handled = true;
                }
            }
            else
            {
                if (AllowNegative)
                {
                    if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '-'))
                        e.Handled = true;
                }
                else
                {
                    if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                        e.Handled = true;
                }
            }
            base.OnKeyPress(e);
        }

        protected override void OnClick(EventArgs e)
        {
            SelectAll();
            base.OnClick(e);
        }
    }
}
