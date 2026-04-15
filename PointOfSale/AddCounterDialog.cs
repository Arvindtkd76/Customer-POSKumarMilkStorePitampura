using PointOfSale.DataContext;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PointOfSale
{
    public partial class AddCounterDialog : MetroFramework.Forms.MetroForm
    {
        public AddCounterDialog()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCounterName.Text))
                MetroFramework.MetroMessageBox.Show(this, "Please Enter Counter Name", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                using (Context context = new Context())
                {
                    if (!context.Counters.Any(t => t.Name.Equals(txtCounterName.Text)))
                    {
                        context.Counters.Add(new Models.Counter { Name = txtCounterName.Text });
                        context.SaveChanges();
                        MetroFramework.MetroMessageBox.Show(this, "Added Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MetroFramework.MetroMessageBox.Show(this, "Already Exit!! Please Enter New Counter", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtCounterName.Focus();
                        txtCounterName.SelectAll();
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
