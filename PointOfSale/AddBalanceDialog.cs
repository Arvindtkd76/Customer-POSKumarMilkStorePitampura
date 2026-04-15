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
    public partial class AddBalanceDialog : Form
    {
        public  decimal Amount { get; set; }
        public string Description { get; set; }
        public AddBalanceDialog()
        {
            InitializeComponent();
            dateTimePicker.Value = DateTime.Now;
        }

        protected override void OnShown(EventArgs e)
        {
            commentTextBox.Focus();
            base.OnShown(e);
        }
        private void okButton_Click(object sender, EventArgs e)
        {
            try
            {
                TopLevelControl.Cursor = Cursors.WaitCursor;
                AcceptDialog();
            }
            finally
            {
                TopLevelControl.Cursor = Cursors.Default;
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            try
            {
                TopLevelControl.Cursor = Cursors.WaitCursor;

                CancelDialog();
            }
            finally
            {
                TopLevelControl.Cursor = Cursors.Default;
            }
        }

        private void AcceptDialog()
        {
            try
            {
                //if (string.IsNullOrWhiteSpace(commentTextBox.Text))
                //{
                //    commentTextBox.Focus();
                //    throw new Exception("Comment cannot be blank.");
                //}
                if (Convert.ToDecimal(amountBox.Text) == 0)
                {
                    amountBox.Focus();  
                    throw new Exception("Amount cannot be 0");
                }
                else
                {
                    Amount = Convert.ToDecimal(amountBox.Text);
                    Description = commentTextBox.Text;
                    //UserAccountContext.AddBalance(dateTimePicker.Value, commentTextBox.Text, Convert.ToDecimal(amountBox.Text));
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(string.Format("{0}{1}{1}{2}.{3}", exception.Message, Environment.NewLine, exception.TargetSite.DeclaringType.Name, exception.TargetSite.Name), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                //MessageBox.Show(string.Format("{0}{1}{1}{2}.{3}", exception.Message, Environment.NewLine, exception.TargetSite.DeclaringType.Name, exception.TargetSite.Name), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);//(LogBook.ErrorCodes.ERRV1_ErrorMissingValues, exception, LogBook.LogAction.Load, LogBook.LogSection.Application);
            }
        }

        private void CancelDialog()
        {
            try
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(string.Format("{0}{1}{1}{2}.{3}", exception.Message, Environment.NewLine, exception.TargetSite.DeclaringType.Name, exception.TargetSite.Name), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);//(LogBook.ErrorCodes.ERRA1_ErroorLoadingForm, exception, LogBook.LogAction.Load, LogBook.LogSection.Application);
            }
        }

        public static DialogResult AddBalance()
        {
            try
            {
                using (AddBalanceDialog dialog = new AddBalanceDialog())
                {
                    return dialog.ShowDialog();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(string.Format("{0}{1}{1}{2}.{3}", exception.Message, Environment.NewLine, exception.TargetSite.DeclaringType.Name, exception.TargetSite.Name), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);//(LogBook.ErrorCodes.ERRA2_ErrorComputingDialogResult, exception, LogBook.LogAction.UserInterface, LogBook.LogSection.Application);
            }

            return DialogResult.Cancel;
        }
    }
}
