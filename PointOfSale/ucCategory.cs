using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PointOfSale.DataContext;
using PointOfSale.Models;

namespace PointOfSale
{
    public partial class ucCategory : MetroFramework.Controls.MetroUserControl
    {
        public ucCategory()
        {
            InitializeComponent();
        }
        int categoryId = 0;
        private void ucCategory_Load(object sender, EventArgs e)
        {
            LoadGrid();
            txtCategory.Focus();
            metroGrid1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            metroGrid1.AllowUserToAddRows = false;
            metroGrid1.AllowUserToDeleteRows = false;
            metroGrid1.ReadOnly = true;
            metroGrid1.RowHeadersVisible = false;
            metroGrid1.MultiSelect = false;
            metroGrid1.AutoGenerateColumns = false;
            //  metroGrid1.DefaultCellStyle.BackColor = VBet.Data.Extension.VBetColor.YellowRow;
            //   metroGrid1.AlternatingRowsDefaultCellStyle.BackColor = VBet.Data.Extension.VBetColor.PinkRow;
            metroGrid1.AllowUserToResizeRows = false;

        }
        private void txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtCategory.Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }
        }
        private void LoadGrid()
        {
            using (Context context = new Context())
            {
                foreach (Category item in context.Categories.Where(t=>!t.Void).OrderByDescending(t => t.ID))
                {
                    metroGrid1.Rows.Add(item.ID, item.Name);
                }
            }
        }
        void ClearControl()
        {
            txtCategory.Text = string.Empty;
            metroGrid1.ClearSelection();
            categoryId = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtCategory.Text))
                {
                    MessageBox.Show("Please Etner Category Name");
                    txtCategory.Focus();
                    return;
                }
               
                else
                {
                    using (Context context = new Context())
                    {
                        Category c = new Category();
                        c.Name = txtCategory.Text;
                        if (btnSubmit.Text == "Save")
                        {

                            context.Categories.Add(c);
                            context.SaveChanges();
                            MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            metroGrid1.Rows.Insert(0, c.ID, c.Name);
                        }
                        else
                        {
                            // Perform Updatation Here
                            Category update = context.Categories.FirstOrDefault(t => t.ID.Equals(categoryId));
                            if (update != null)
                            {
                                update.Name = c.Name;
                                context.SaveChanges();
                                DataGridViewRow row = metroGrid1.CurrentRow;
                                row.Cells[1].Value = c.Name;
                                btnSubmit.Text = "Save";
                                MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                        }
                        ClearControl();
                    }
                }
            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void metroGrid1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            categoryId = (int)metroGrid1.CurrentRow.Cells[0].Value;
            using (Context context = new Context())
            {
                Category c = context.Categories.FirstOrDefault(t => t.ID.Equals(categoryId));
                if (c != null)
                {
                    txtCategory.Text = c.Name;
                    btnSubmit.Text = "Update";
                }
            }
        }

        private void metroGrid1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (MetroFramework.MetroMessageBox.Show(this, "Are you sure want to delete this record?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (Context context = new Context())
                    {
                        Category c = context.Categories.FirstOrDefault(t => t.ID.Equals(categoryId));
                        if (c != null)
                        {
                            c.Void = true;
                            context.SaveChanges();
                            metroGrid1.Rows.Remove(metroGrid1.CurrentRow);
                            ClearControl();
                        }
                    }
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ClearControl();
            btnSubmit.Text = "Save";
            txtCategory.Focus();
        }
    }
}
