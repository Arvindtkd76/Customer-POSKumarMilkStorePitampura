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
    public partial class ucSubCategory : MetroFramework.Controls.MetroUserControl
    {
        public ucSubCategory()
        {
            InitializeComponent();
        }
        int SubcategoryId = 0;

        private void ucCategory_Load(object sender, EventArgs e)
        {
            LoadGrid();
            LoadCategory();
            cmbCategory.SelectedIndex = -1;
            cmbCategory.Focus();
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

        public void LoadCategory()
        {
            using (Context context = new Context())
            {
                cmbCategory.DataSource = context.Categories.OrderByDescending(t => t.ID).ToList();
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "ID";
            }
        }
        private void txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtSubCategory.Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }
        }

        private void cmb_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cmbCategory.Text != string.Empty)
                {
                    { e.Handled = true; SendKeys.Send("{TAB}"); }
                }
            }
        }

        private void cmb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.KeyChar = e.KeyChar.ToString().ToUpper()[0];
        }
        private void LoadGrid()
        {
            using (Context context = new Context())
            {
                foreach (SubCategory item in context.SubCategories.Where(t=>!t.Void).ToList().OrderByDescending(t => t.ID))
                {
                    metroGrid1.Rows.Add(item.ID, item.Name, item.Category.Name, item.CategoryId);
                }
            }
        }
        void ClearControl()
        {
            txtSubCategory.Text = string.Empty;
            cmbCategory.SelectedIndex = -1;
            metroGrid1.ClearSelection();
            SubcategoryId = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCategory.SelectedValue == null)
                {
                    MessageBox.Show("Please Select Category First");
                    cmbCategory.Focus();
                    return;
                }

                else  if (string.IsNullOrEmpty(txtSubCategory.Text))
                {
                    MessageBox.Show("Please Etner SubCategory Name");
                    txtSubCategory.Focus();
                    return;
                }
               
                else
                {
                    using (Context context = new Context())
                    {
                        SubCategory c = new SubCategory();
                        c.CategoryId = (int)cmbCategory.SelectedValue;
                        c.Name = txtSubCategory.Text;
                        if (btnSubmit.Text == "Save")
                        {

                            context.SubCategories.Add(c);
                            context.SaveChanges();
                            MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            metroGrid1.Rows.Insert(0, c.ID, c.Name, cmbCategory.Text, c.CategoryId);
                        }
                        else
                        {
                            // Perform Updatation Here
                            SubCategory update = context.SubCategories.FirstOrDefault(t => t.ID.Equals(SubcategoryId));
                            if (update != null)
                            {
                                update.Name = c.Name;
                                update.CategoryId = c.CategoryId;
                                context.SaveChanges();
                                DataGridViewRow row = metroGrid1.CurrentRow;
                                row.Cells[1].Value = c.Name;
                                row.Cells[2].Value = c.Name;
                                row.Cells[3].Value = c.CategoryId;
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
            SubcategoryId = (int)metroGrid1.CurrentRow.Cells[0].Value;
            using (Context context = new Context())
            {
                SubCategory c = context.SubCategories.FirstOrDefault(t => t.ID.Equals(SubcategoryId));
                if (c != null)
                {
                    txtSubCategory.Text = c.Name;
                    cmbCategory.SelectedValue = c.CategoryId;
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
                        Category c = context.Categories.FirstOrDefault(t => t.ID.Equals(SubcategoryId));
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

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearControl();
            btnSubmit.Text = "Save";
        }

      
    }
}
