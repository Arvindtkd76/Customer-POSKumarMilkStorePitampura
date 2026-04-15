using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PointOfSale.Extension
{
    public partial class AutoCompleteMetroComboBox : MetroFramework.Controls.MetroComboBox
    {
        public event System.ComponentModel.CancelEventHandler NotInList;

        private bool _limitToList = true;
        public bool _inEditMode { get; set; }
        // private bool _inEditMode = false;

        public AutoCompleteMetroComboBox()
            : base()
        {
        }

        [Category("Behavior")]
        public bool LimitToList
        {
            get { return _limitToList; }
            set { _limitToList = value; }
        }

        protected virtual void
            OnNotInList(System.ComponentModel.CancelEventArgs e)
        {
            if (NotInList != null)
            {
                NotInList(this, e);
            }
        }

        protected override void OnTextChanged(System.EventArgs e)
        {
            if (_inEditMode)
            {
                string input = Text;
                int index = FindString(input);

                if (index >= 0)
                {
                    _inEditMode = false;
                    SelectedIndex = index;
                    _inEditMode = true;
                    Select(input.Length, Text.Length);
                }
            }

            base.OnTextChanged(e);
        }

        protected override void
            OnValidating(System.ComponentModel.CancelEventArgs e)
        {
            if (this.LimitToList)
            {
                int pos = this.FindStringExact(this.Text);

                if (pos == -1)
                {
                    OnNotInList(e);
                }
                else
                {
                    this.SelectedIndex = pos;
                }
            }

            base.OnValidating(e);
        }

        

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            e.KeyChar = e.KeyChar.ToString().ToUpper()[0];
            base.OnKeyPress(e);
        }
        protected override void OnKeyDown(System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (Text != string.Empty)
                {
                    { e.Handled = true; SendKeys.Send("{TAB}"); }
                }
            }
            else
                _inEditMode = (e.KeyCode != Keys.Back && e.KeyCode != Keys.Delete);

            base.OnKeyDown(e);

        }

        protected override void OnEnter(EventArgs e)
        {
          
            this.BackColor = ColorTranslator.FromHtml("#FFC080");
            base.OnEnter(e);
        }

        protected override void OnLeave(EventArgs e)
        {
            this.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            base.OnLeave(e);
        }
    }
}
