using PointOfSale.DataContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PointOfSale
{
    public partial class ProductAutoCompleteTextBox : TextBox
    {
        Timer timer;

        //public int UserIdentity { get; private set; }

        //public string UserName { get; private set; }

        //public bool IsValid { get; private set; }

        void TimerTick(object sender, EventArgs e)
        {
            SelectAll();
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();

            if (!DesignMode)
            {
                AutoCompleteCustomSource.AddRange(GetProduct().Select(t => t.Key).ToArray());
                timer = new Timer { Interval = 20000 };
                timer.Tick += new EventHandler(TimerTick);
                CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            }
        }

        private  List<KeyValuePair<string, int>> GetProduct()
        {
            using (Context context = new Context())
            {
               return context.Products.ToList().Where(t =>!t.Void).OrderBy(t=>t.ProductName).Select(t => new KeyValuePair<string, int>(t.ProductName, t.ID)).ToList();   // New changes
            }
        }



        //protected override void OnKeyDown(KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter) { e.Handled = true; SendKeys.Send("{TAB}"); SendKeys.Send("{TAB}"); SendKeys.Send("{TAB}"); }

        //    base.OnKeyDown(e);
        //}
        protected override void OnEnter(EventArgs e)
        {
            timer.Start();
            base.OnEnter(e);
        }

        protected override void OnLeave(EventArgs e)
        {
            timer.Stop();
            //try
            //{
            //    var keyValue = GetProduct().FirstOrDefault(t => t.Key.Equals(Text));
            //    IsValid = keyValue.Value > 0;
            //    UserName = keyValue.Key;
            //    UserIdentity = keyValue.Value;
            //}
            //catch
            //{
            //    IsValid = false;
            //    UserIdentity = 0;
            //    UserName = string.Empty;
            //}
            base.OnLeave(e);
        }

    }
}
