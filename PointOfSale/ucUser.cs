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
    public partial class ucUser : MetroFramework.Controls.MetroUserControl
    {
        int UserId = 0;
        public ucUser()
        {
            InitializeComponent();
            LoadGrid();
        }

        private void LoadGrid()
        {
            using (Context context = new Context())
            {
                foreach (User item in context.Users.OrderByDescending(t => t.UserID))
                {
                    metroGrid1.Rows.Insert(0, item.UserID, item.FullName, item.UserName, item.Password);
                }
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            txtFullName.Focus();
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
            base.OnLoad(e);
        }
        private void txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty((sender as MetroFramework.Controls.MetroTextBox).Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtFullName.Text))
                {
                    MessageBox.Show("Please Enter User Full Name");
                    txtFullName.Focus();
                    return;
                }

                else if (string.IsNullOrEmpty(txtUserName.Text))
                {
                    MessageBox.Show("Please Enter UseName");
                    txtUserName.Focus();
                    return;
                }

                else if (string.IsNullOrEmpty(txtPassword.Text))
                {
                    MessageBox.Show("Please Enter Password Full Name");
                    txtPassword.Focus();
                    return;
                }

                else
                {
                    using (Context context = new Context())
                    {

                        User u = new User { UserName = txtUserName.Text, Password = txtPassword.Text, FullName = txtFullName.Text, DateTime = DateTime.Now };
                        
                        if (btnSubmit.Text == "Save")
                        {
                            if (!context.Users.Any(t => t.UserName.Equals(txtUserName.Text)))
                            {
                                context.Users.Add(u);
                                context.SaveChanges();
                                MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                metroGrid1.Rows.Insert(0, u.UserID, u.FullName, u.UserName, u.Password);
                            }
                            else
                            {
                                MessageBox.Show("User is already Exit");
                                txtUserName.Focus();
                                return;
                            }
                        }
                        else
                        {
                            // Perform Updatation Here
                            User update = context.Users.FirstOrDefault(t => t.UserID.Equals(UserId));
                            if (update != null)
                            {
                                update.FullName= u.FullName;
                                update.Password = u.Password;
                                context.SaveChanges();
                                DataGridViewRow row = metroGrid1.CurrentRow;
                                row.Cells[1].Value =u.FullName;
                                row.Cells[3].Value = u.Password;
                                btnSubmit.Text = "Save";
                                txtUserName.Enabled = true;
                                MetroFramework.MetroMessageBox.Show(this, "Update Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            UserId = (int)metroGrid1.CurrentRow.Cells[0].Value;
            using (Context context = new Context())
            {
                User c = context.Users.FirstOrDefault(t => t.UserID.Equals(UserId));
                if (c != null)
                {
                    txtFullName.Text = c.FullName;
                    txtPassword.Text = c.Password;
                    txtUserName.Text = c.UserName;
                    btnSubmit.Text = "Update";
                    txtUserName.Enabled = false;
                }
            }
        }

        private void txtFullName_Click(object sender, EventArgs e)
        {

        }

        void ClearControl()
        {
            txtFullName.Text = string.Empty;
            txtUserName.Text = string.Empty;
            txtPassword.Text = string.Empty;
            metroGrid1.ClearSelection();
            UserId = 0;
            txtFullName.Focus();
           
        }

        private void metroLink1_Click(object sender, EventArgs e)
        {
            if (metroLink1.Text == "Show Password")
                txtPassword.PasswordChar = '\0';
            else
                txtPassword.PasswordChar = '*';
            metroLink1.Text = metroLink1.Text == "Show Password" ? "Hide Password" : "Show Password";
        }

        private void metroButton1_Click(object sender, EventArgs e)
        {
            ClearControl();
            txtUserName.Enabled = true;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

      
    }
}
