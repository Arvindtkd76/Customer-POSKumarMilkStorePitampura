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
    public partial class AddUnitDialog : MetroFramework.Forms.MetroForm
    {
        public AddUnitDialog()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUnitName.Text))
                MetroFramework.MetroMessageBox.Show(this, "Please Enter Unit Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
          
            else
            {
                using (Context context = new Context())
                {
                    if (!context.Units.Any(t => t.Name.Equals(txtUnitName.Text)))
                    {
                        context.Units.Add(new Models.Unit { Name = txtUnitName.Text });
                        context.SaveChanges();
                        MetroFramework.MetroMessageBox.Show(this, "Added Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MetroFramework.MetroMessageBox.Show(this, "Already Exit!! Please Enter New Unit", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtUnitName.Focus();
                        txtUnitName.SelectAll();
                    }
                }

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
            Close();
        }
    }
}
