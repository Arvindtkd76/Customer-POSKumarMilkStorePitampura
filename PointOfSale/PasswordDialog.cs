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
    public partial class PasswordDialog : Form
    {
        public bool Authorized { get; private set; }

        private string DefaultValue { get; set; }

        private byte Counter = 0;

        public PasswordDialog(string defaultValue)
        {
            InitializeComponent();

            DefaultValue = defaultValue;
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
                if (!DefaultValue.Equals(passwordTextBox.Text))
                    throw new Exception("Wrong password");
                
                Authorized = true;
                DialogResult = DialogResult.OK;

                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(string.Format("{0}{1}{1}{2}.{3}", exception.Message, Environment.NewLine, exception.TargetSite.DeclaringType.Name, exception.TargetSite.Name), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);//(LogBook.ErrorCodes.ERRA2_ErrorComputingDialogResult, exception, LogBook.LogAction.Accept, LogBook.LogSection.Application);
                Counter++;
            }
            finally
            {
                if (Counter > 3)
                {
                    Authorized = false;
                    Close();
                }
            }
        }

        private void CancelDialog()
        {
            try
            {
                DialogResult = DialogResult.Cancel;
                Authorized = false;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(string.Format("{0}{1}{1}{2}.{3}", exception.Message, Environment.NewLine, exception.TargetSite.DeclaringType.Name, exception.TargetSite.Name), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);//(LogBook.ErrorCodes.ERRA2_ErrorComputingDialogResult, exception, LogBook.LogAction.Cancel, LogBook.LogSection.Application);
            }
        }

        public static bool ValidatePassword(string defaultValue = null)
        {
            try
            {
                using (PasswordDialog dialog = new PasswordDialog(defaultValue))
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        return dialog.Authorized;
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(string.Format("{0}{1}{1}{2}.{3}", exception.Message, Environment.NewLine, exception.TargetSite.DeclaringType.Name, exception.TargetSite.Name), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);//(LogBook.ErrorCodes.ERRA2_ErrorComputingDialogResult, exception, LogBook.LogAction.Load, LogBook.LogSection.Application);
            }

            return false;
        }

    }
}
