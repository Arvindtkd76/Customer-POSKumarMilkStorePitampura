using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PointOfSale.DataContext;
namespace PointOfSale
{
    public partial class AddCategoryDialog : MetroFramework.Forms.MetroForm
    {
        public AddCategoryDialog()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
                MetroFramework.MetroMessageBox.Show(this, "Please Enter Category Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                using (Context context = new Context())
                {
                    if (!context.Categories.Any(t => t.Name.Equals(txtCategoryName.Text)))
                    {
                        context.Categories.Add(new Models.Category { Name = txtCategoryName.Text });
                        context.SaveChanges();
                        MetroFramework.MetroMessageBox.Show(this, "Added Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MetroFramework.MetroMessageBox.Show(this, "Already Exit!! Please Enter New Category", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtCategoryName.Focus();
                        txtCategoryName.SelectAll();
                    }
                }
               
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void AcceptDialog()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
                {
                   // Comment = string.Empty;
                ///    Event = 0;
                    DialogResult = DialogResult.Cancel;
                }
                else
                {
                 //   Comment = textBox1.Text;
                    using (Context context = new Context())
                    {
                        if (!context.Categories.Any(t => t.Name.Equals(txtCategoryName.Text)))
                        {
                            context.Categories.Add(new Models.Category { Name = txtCategoryName.Text });
                            context.SaveChanges();
                        }
                        else
                        {
                            MetroFramework.MetroMessageBox.Show(this, "Already Exit!! Please Enter New Category", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    DialogResult = DialogResult.OK;
                }
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(string.Format("{0}{1}{1}{2}.{3}", exception.Message, Environment.NewLine, exception.TargetSite.DeclaringType.Name, exception.TargetSite.Name), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);//(LogBook.ErrorCodes.ERRA2_ErrorComputingDialogResult, exception, LogBook.LogAction.UserInterface, LogBook.LogSection.Application);
            }
        }

        private void CancelDialog()
        {
            try
            {
               // Comment = string.Empty;
               // Event = 0;
                DialogResult = DialogResult.Cancel;

                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(string.Format("{0}{1}{1}{2}.{3}", exception.Message, Environment.NewLine, exception.TargetSite.DeclaringType.Name, exception.TargetSite.Name), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);//(LogBook.ErrorCodes.ERRA2_ErrorComputingDialogResult, exception, LogBook.LogAction.UserInterface, LogBook.LogSection.Application);
            }
        }
    }
}
