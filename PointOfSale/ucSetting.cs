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
using PointOfSale.Extension;
using PointOfSale.Models;

namespace PointOfSale
{
    public partial class ucSetting : MetroFramework.Controls.MetroUserControl
    {
        public ucSetting()
        {
            InitializeComponent();
        }

        private void ucSetting_Load(object sender, EventArgs e)
        {
            using (Context context = new Context())
            {
                List<TaxSetting> taxes = context.TaxSettings.ToList();
                if (taxes != null && taxes.Count > 0)
                {
                    txtTax1.Text = taxes[0].TaxName;
                    txtTaxValue1.Text = taxes[0].TaxValue.ToString();
                    if (taxes[0].TaxAppliedOn > 0)
                        cmb1.SelectedIndex = taxes[0].TaxAppliedOn - 1;
                    else
                        cmb1.SelectedIndex = -1;
                    chk1.Checked = taxes[0].IsTaxApplied;

                    txtTax2.Text = taxes[1].TaxName;
                    txtTaxValue2.Text = taxes[1].TaxValue.ToString();
                    if (taxes[1].TaxAppliedOn > 0)
                        cmb2.SelectedIndex = taxes[1].TaxAppliedOn - 1;
                    else
                        cmb2.SelectedIndex = -1;
                    chk2.Checked = taxes[1].IsTaxApplied;

                    txtTax3.Text = taxes[2].TaxName;
                    txtTaxValue3.Text = taxes[2].TaxValue.ToString();
                    if (taxes[2].TaxAppliedOn > 0)
                        cmb3.SelectedIndex = taxes[2].TaxAppliedOn - 1;
                    else
                        cmb3.SelectedIndex = -1;
                    chk3.Checked = taxes[2].IsTaxApplied;


                    txtTax4.Text = taxes[3].TaxName;
                    txtTaxValue4.Text = taxes[3].TaxValue.ToString();
                    if (taxes[3].TaxAppliedOn > 0)
                        cmb4.SelectedIndex = taxes[3].TaxAppliedOn - 1;
                    else
                        cmb4.SelectedIndex = -1;
                    chk4.Checked = taxes[3].IsTaxApplied;


                    txtTax5.Text = taxes[4].TaxName;
                    txtTaxValue5.Text = taxes[4].TaxValue.ToString();
                    if (taxes[4].TaxAppliedOn > 0)
                        cmb5.SelectedIndex = taxes[4].TaxAppliedOn - 1;
                    else
                        cmb5.SelectedIndex = -1;
                    chk5.Checked = taxes[4].IsTaxApplied;

                }

                Setting s = context.Settings.FirstOrDefault();
                if (s != null)
                {
                    cmbNoOfPrintForKOT.Text = s.NoOfCopiesForKOT.ToString();
                    cmbNoOfPrintForInvoice.Text = s.NoOfCopiesForInvoice.ToString();
                    cmbPrintInvoiceKOT.SelectedIndex = s.PrintKOTorInvoice;
                    txtEmailID.Text = s.EmailID;
                    txtPassword.Text = s.Password;
                    txtSendEmail.Text = s.SendEmailTo;
                }

                //if(context.MessageApiCredentails.Any())
               // {
                    foreach (MessageApiCredential item in context.MessageApiCredentails.ToList())
                    {
                            if(item.UserType.Equals((byte)ApiUserType.Promotional))
                            {
                                txtUserIDPromotionalMessage.Text = item.UserID;
                                txtPasswordPromotionalMessage.Text = item.Password;
                            }
                            else if(item.UserType.Equals((byte)ApiUserType.Transactional))
                            {
                                txtUserIDTransactionalMessage.Text = item.UserID;
                                txtPasswordTransactionalMessage.Text = item.Password;
                            }
                    }
                //}

                    foreach (User item in context.Users.ToList())
                    {
                        userGrid.Rows.Add(item.UserID, item.FullName, item.UserName, item.Password);
                    }
                    metroGridCompany.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
                    metroGridCompany.AllowUserToAddRows = false;
                    metroGridCompany.AllowUserToDeleteRows = false;
                    metroGridCompany.ReadOnly = true;
                    metroGridCompany.RowHeadersVisible = false;
                    metroGridCompany.MultiSelect = false;
                    metroGridCompany.AutoGenerateColumns = false;
                    metroGridCompany.BackColor = Color.DarkGray;
                    //   metroGrid1.AlternatingRowsDefaultCellStyle.BackColor = VBet.Data.Extension.VBetColor.PinkRow;
                    metroGridCompany.AllowUserToResizeRows = false;


                    foreach (Brand item in context.Brands.ToList())
                    {
                        metroGridCompany.Rows.Add(item.ID, item.CompanyName, item.CompanyAddress, item.GSTNO);
                    }

            }

            mbColor.SelectedIndex = 0;
            mbTheme.SelectedIndex = 0;
            txtNameOfUser.Focus();
            ClearControl();
        }

        private void metroButton1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTax1.Text))
            {
                MessageBox.Show("Please enter Tax1 Name");
                txtTax1.Focus();
                return;
            }

            else if (string.IsNullOrEmpty(txtTax2.Text))
            {
                MessageBox.Show("Please Enter Tax2 Name");
                txtTax2.Focus();
                return;
            }

            else
            {
                
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void cmbTaxApply_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void mbTheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (mbTheme.SelectedIndex)
            {
                case 0:
                    MainForm.Instance.metroStyleManager.Theme = MetroFramework.MetroThemeStyle.Light;
                    break;
                case 1:
                    MainForm.Instance.metroStyleManager.Theme = MetroFramework.MetroThemeStyle.Dark;
                    break;

                default:
                    break;
            }
        }


        private void mbColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            MainForm.Instance.metroStyleManager.Style = (MetroFramework.MetroColorStyle)Convert.ToInt32(mbColor.SelectedIndex);
        }

    
        private void btnTaxSubmit_Click(object sender, EventArgs e)
        {
            List<TaxSetting> taxes = new List<TaxSetting>();
            if (chk1.Checked)
            {
                if (string.IsNullOrEmpty(txtTax1.Text))
                {
                    MessageBox.Show("Please Enter Tax1 Name");
                    return;
                }
                else if (string.IsNullOrEmpty(txtTaxValue1.Text))
                {
                    MessageBox.Show("Please Select Tax1 Value");
                    return;
                }

                else if (string.IsNullOrEmpty(cmb1.Text))
                {
                    MessageBox.Show("Please Select Tax For which it is Applicable");
                    return;
                }
                else if (cmb1.SelectedItem != null)
                {
                    Tax taxSelected = (Tax)Enum.Parse(typeof(Tax), cmb1.SelectedItem.ToString());
                    taxes.Add(new TaxSetting { ID = 1, IsTaxApplied = true, TaxName = txtTax1.Text, TaxValue = Convert.ToDecimal(txtTaxValue1.Text), TaxAppliedOn = (byte)taxSelected });
                }

            }
            else
                taxes.Add(new TaxSetting { ID = 1, IsTaxApplied = false, TaxName = string.Empty, TaxValue = 0, TaxAppliedOn = 0});

            if (chk2.Checked)
            {
                if (string.IsNullOrEmpty(txtTax2.Text))
                {
                    MessageBox.Show("Please Enter Tax2 Name");
                    return;
                }
                else if (string.IsNullOrEmpty(txtTaxValue2.Text))
                {
                    MessageBox.Show("Please Select Tax2 Value");
                    return;
                }
                else if (string.IsNullOrEmpty(cmb2.Text))
                {
                    MessageBox.Show("Please Select Tax For which it is Applicable");
                    return;
                }
                else   if (cmb2.SelectedItem != null)
                {
                    Tax taxSelected = (Tax)Enum.Parse(typeof(Tax), cmb2.SelectedItem.ToString());
                    taxes.Add(new TaxSetting { ID = 2, IsTaxApplied = true, TaxName = txtTax2.Text, TaxValue = Convert.ToDecimal(txtTaxValue2.Text), TaxAppliedOn = (byte)taxSelected });
                }
            }
            else
                taxes.Add(new TaxSetting { ID = 2, IsTaxApplied = false, TaxName = string.Empty, TaxValue = 0, TaxAppliedOn = 0 });


            if (chk3.Checked)
            {
                if (string.IsNullOrEmpty(txtTax3.Text))
                {
                    MessageBox.Show("Please Enter Tax3 Name");
                    return;
                }
                else if (string.IsNullOrEmpty(txtTaxValue3.Text))
                {
                    MessageBox.Show("Please Select Tax3 Value");
                    return;
                }
                else if (string.IsNullOrEmpty(cmb3.Text))
                {
                    MessageBox.Show("Please Select Tax For which it is Applicable");
                    return;
                }

                else if (cmb3.SelectedItem != null)
                {
                    Tax taxSelected = (Tax)Enum.Parse(typeof(Tax), cmb3.SelectedItem.ToString());
                    taxes.Add(new TaxSetting { ID = 3, IsTaxApplied = true, TaxName = txtTax3.Text, TaxValue = Convert.ToDecimal(txtTaxValue3.Text), TaxAppliedOn = (byte)taxSelected });
                }
            }
            else
                taxes.Add(new TaxSetting { ID = 3, IsTaxApplied = false, TaxName = string.Empty, TaxValue = 0, TaxAppliedOn = 0 });

            if (chk4.Checked)
            {
                if (string.IsNullOrEmpty(txtTax4.Text))
                {
                    MessageBox.Show("Please Enter Tax4 Name");
                    return;
                }
                else if (string.IsNullOrEmpty(txtTaxValue4.Text))
                {
                    MessageBox.Show("Please Select Tax4 Value");
                    return;
                }
                else if (string.IsNullOrEmpty(cmb4.Text))
                {
                    MessageBox.Show("Please Select Tax For which it is Applicable");
                    return;
                }
                else if (cmb4.SelectedItem != null)
                {
                    Tax taxSelected = (Tax)Enum.Parse(typeof(Tax), cmb4.SelectedItem.ToString());
                    taxes.Add(new TaxSetting { ID = 4, IsTaxApplied = true, TaxName = txtTax4.Text, TaxValue = Convert.ToDecimal(txtTaxValue4.Text), TaxAppliedOn = (byte)taxSelected });
                }
             
            }
            else
                taxes.Add(new TaxSetting { ID = 4, IsTaxApplied = false, TaxName = string.Empty, TaxValue = 0, TaxAppliedOn = 0 });


            if (chk5.Checked)
            {
                if (string.IsNullOrEmpty(txtTax5.Text))
                {
                    MessageBox.Show("Please Enter Tax5 Name");
                    return;
                }
                else if (string.IsNullOrEmpty(txtTaxValue5.Text))
                {
                    MessageBox.Show("Please Select Tax5 Value");
                    return;
                }
                else if (string.IsNullOrEmpty(cmb5.Text))
                {
                    MessageBox.Show("Please Select Tax For which it is Applicable");
                    return;
                }
                if (cmb3.SelectedItem != null)
                {
                    Tax taxSelected = (Tax)Enum.Parse(typeof(Tax), cmb3.SelectedItem.ToString());
                    taxes.Add(new TaxSetting { ID = 4, IsTaxApplied = true, TaxName = txtTax4.Text, TaxValue = Convert.ToDecimal(txtTaxValue4.Text), TaxAppliedOn = (byte)taxSelected });
                }
                else if (cmb5.SelectedItem != null)
                {
                    Tax taxSelected = (Tax)Enum.Parse(typeof(Tax), cmb5.SelectedItem.ToString());
                    taxes.Add(new TaxSetting { ID = 5, IsTaxApplied = true, TaxName = txtTax5.Text, TaxValue = Convert.ToDecimal(txtTaxValue5.Text), TaxAppliedOn = (byte)taxSelected });
                }
               
            }
            else
                taxes.Add(new TaxSetting { ID = 5, IsTaxApplied = false, TaxName = string.Empty, TaxValue = 0, TaxAppliedOn = 0 });


            foreach (var item in taxes)
            {
                using (Context context = new Context())
                {
                    TaxSetting tt = context.TaxSettings.FirstOrDefault(t => t.ID.Equals(item.ID));
                    
                        tt.IsTaxApplied = item.IsTaxApplied;
                        tt.TaxAppliedOn = item.TaxAppliedOn;
                        tt.TaxName = item.TaxName;
                        tt.TaxValue = item.TaxValue;
                        context.SaveChanges();
                }
            }
            MetroFramework.MetroMessageBox.Show(this, "Setting Updated Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            GlobalData.LoadGlobalData();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
              if (cmbNoOfPrintForInvoice.SelectedItem != null && cmbNoOfPrintForKOT.SelectedItem != null && cmbPrintInvoiceKOT.SelectedItem !=null)
                {
                    Invoice noOfPrintForInvoice = (Invoice)Enum.Parse(typeof(Invoice), cmbNoOfPrintForInvoice.SelectedItem.ToString());
                    Invoice noOfPrintForKOT = (Invoice)Enum.Parse(typeof(Invoice), cmbNoOfPrintForKOT.SelectedItem.ToString());
                    Invoice WhatToPrint = (Invoice)Enum.Parse(typeof(Invoice), cmbPrintInvoiceKOT.SelectedItem.ToString());
                    using (Context context = new Context())
                    {
                        Setting s = context.Settings.FirstOrDefault();
                        if (s != null)
                        {
                            s.NoOfCopiesForKOT =(byte)noOfPrintForKOT;
                            s.NoOfCopiesForInvoice = (byte)noOfPrintForInvoice;
                            s.PrintKOTorInvoice = (byte)WhatToPrint;
                            context.SaveChanges();
                            MetroFramework.MetroMessageBox.Show(this, "Setting Updated Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            GlobalData.LoadGlobalData();

                        }
                    }
                }
        }

        private void btnPromotionalMessage_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtUserIDPromotionalMessage.Text) && !string.IsNullOrEmpty(txtPasswordPromotionalMessage.Text))
            {
                
            }
        }

        private void btnTransactionalMessage_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtUserIDTransactionalMessage.Text) && !string.IsNullOrEmpty(txtPasswordTransactionalMessage.Text))
            {

            }
        }

        private void metroTabPage2_Click(object sender, EventArgs e)
        {

        }

        private void btnEmailSetting_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtEmailID.Text) && !string.IsNullOrEmpty(txtPassword.Text))
            {
                using (Context context = new Context())
                {
                    Setting s = context.Settings.FirstOrDefault(t => t.ID.Equals(1));
                    if (s != null)
                    {
                        s.EmailID = txtEmailID.Text;
                        s.Password = txtPassword.Text;
                        s.SendEmailTo = txtSendEmail.Text;
                        context.SaveChanges();
                        MessageBox.Show("Updated Successfully");
                        GlobalData.LoadGlobalData();
                    }
                }
            }
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void metroTextBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtUserName.Text) && !string.IsNullOrEmpty(txtUserPassword.Text) && !string.IsNullOrEmpty(txtNameOfUser.Text))
            {
                using (Context context = new Context())
                {

                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }

        private void txtTaxValue3_Click(object sender, EventArgs e)
        {

        }
        void ClearControl()
        {
            metroTxtCompanyName.Text = string.Empty;
            metroTxtCompanyAddress.Text = string.Empty;
            metroTxtGstNo.Text = string.Empty;
            metroBtnOK.Text = "Save";
            metroGridCompany.ClearSelection();
            companyId = 0;
            metroTxtCompanyName.Focus();

        }
        int companyId = 0;

        private void metroBtnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(metroTxtCompanyName.Text))
                {
                    MessageBox.Show("Please Entner Company Name !!! ");
                    metroTxtCompanyName.Focus();
                    return;
                }

                else if (string.IsNullOrEmpty(metroTxtCompanyAddress.Text))
                {
                    MessageBox.Show("Please Enter Company Address !!!");
                    metroTxtCompanyAddress.Focus();
                    return;
                }

                //else if (string.IsNullOrEmpty(metroTxtGstNo.Text))
                //{
                //    MessageBox.Show("Please Entner Company GST No !!!");
                //    metroTxtGstNo.Focus();
                //    return;
                //}

                else
                {
                    using (Context context = new Context())
                    {

                        Brand u = new Brand { CompanyName = metroTxtCompanyName.Text, CompanyAddress = metroTxtCompanyAddress.Text, GSTNO = metroTxtGstNo.Text };

                        if (metroBtnOK.Text == "Save")
                        {
                            if (!context.Brands.Any(t => t.CompanyName.Equals(metroTxtCompanyName.Text)))
                            {
                                context.Brands.Add(u);
                                context.SaveChanges();
                                MetroFramework.MetroMessageBox.Show(this, "Saved Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                metroGridCompany.Rows.Insert(0, u.ID, u.CompanyName, u.CompanyAddress, u.GSTNO);
                            }
                            else
                            {
                                MessageBox.Show("Company is already Exit");
                                metroTxtCompanyName.Focus();
                                return;
                            }
                        }
                        else
                        {
                            // Perform Updatation Here
                            Brand update = context.Brands.FirstOrDefault(t => t.ID.Equals(companyId));
                            if (update != null)
                            {
                                update.CompanyName = u.CompanyName;
                                update.CompanyAddress = u.CompanyAddress;
                                update.GSTNO = u.GSTNO;
                                context.SaveChanges();
                                DataGridViewRow row = metroGridCompany.CurrentRow;
                                row.Cells[1].Value = u.CompanyName;
                                row.Cells[2].Value = u.CompanyAddress;
                                row.Cells[3].Value = u.GSTNO;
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

        private void metroGridCompany_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            companyId = (int)metroGridCompany.CurrentRow.Cells[0].Value;
            using (Context context = new Context())
            {
                Brand c = context.Brands.FirstOrDefault(t => t.ID.Equals(companyId));
                if (c != null)
                {
                    metroTxtCompanyName.Text = c.CompanyName;
                    metroTxtCompanyAddress.Text = c.CompanyAddress;
                    metroTxtGstNo.Text = c.GSTNO;
                    metroBtnOK.Text = "Update";

                }
            }
        }

        private void metroBtnCancel_Click(object sender, EventArgs e)
        {
            ClearControl();
        }

       

     

    }
}
