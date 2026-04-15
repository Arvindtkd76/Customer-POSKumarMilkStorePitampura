using System;
using System.Collections.Generic;
using POSApplication.Report;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PointOfSale.Models;
using PointOfSale.DataContext;
using System.Data.Entity;
using PointOfSale.Report;
namespace POSApplication.FormReport
{
    public partial class DuePaySummary : Form
    {
        
        List<DuePay> DueAll = new List<DuePay>();
        public DuePaySummary()
        {
            InitializeComponent();
        }
        protected override void OnLoad(EventArgs e)
        {
          
           cmbCustomer.SelectedIndex = -1;
        }

      

        private void btnPriview_Click(object sender, System.EventArgs e)
        {
            if (cmbCustomer.Text == string.Empty)
                MessageBox.Show("Please Select Selected Type !!!");
            else
            {
                using (Context context = new Context())
                {

                    int sn = 1;
                    DueAll = new List<DuePay>();
                    if (cmbCustomer.Text == "All")
                    {
                        //foreach (Customer custs in context.Customers.Where(t => !t.Void && t.ID > 1 && t.CB > 0).OrderBy(t => t.CustomerName))
                        //{
                        //    //grdTransAmount.Rows.Add(custs.ID, sn++, custs.Mobile + "-" + custs.CustomerName, custs.Address, custs.CB);
                        //    DueAll.Add(new DuePay
                        //    {

                        //        CustomerName = custs.Mobile + "-" + custs.CustomerName,
                        //        Address = custs.Address,
                        //        Amount = custs.CB,
                        //        SL = sn++
                        //    });
                        //}
                       
                       

                        var item = (from t in context.SmartCardTransactions.Include(t => t.Customer).ToList()
                                    where (!t.Void && t.Datetime <= dateTimePicker1.Value.Date)
                                    group t by new { t.Customer.CustomerName, t.Customer.Mobile, t.Customer.Address, t.Customer.ID } into tt
                                    select new { tt.Key.CustomerName, tt.Key.Mobile, tt.Key.Address, tt.Key.ID, Amount = tt.Where(t => !t.IsCredit).Sum(t => t.Amount) - tt.Where(t => t.IsCredit).Sum(t => t.Amount) }).ToList().OrderByDescending(t => t.CustomerName);
                        foreach (var ttt in item)
                        {
                            decimal dueAmount = 0;
                            if (ttt.Amount >= 0)
                            {
                                dueAmount += ttt.Amount;
                                DueAll.Add(new DuePay
                                {

                                    CustomerName = ttt.Mobile + "-" + ttt.CustomerName,
                                    Address = ttt.Address,
                                    Amount = dueAmount,
                                    SL = sn++
                                });
                                
                            }

                        }


                    }
                    else if (cmbCustomer.Text == "Date Selected")
                    {
                        var custID = context.SmartCardTransactions.Where(t => !t.Void && DbFunctions.TruncateTime(t.Datetime) >= dateTimePicker1.Value.Date && DbFunctions.TruncateTime(t.Datetime) <= dateTimePicker2.Value.Date).Select(x => x.CustomerID).ToList();

                        var cust = context.Customers.Where(t => !custID.Contains(t.ID) && !t.Void && t.ID > 1 && t.CB > 0).Select(v => new { v.CustomerName, v.Mobile, v.Address, v.CB, v.ID });
                        foreach (var item in cust.OrderBy(t => t.CustomerName))
                        {
                            //grdTransAmount.Rows.Add(item.ID, sn++, item.Mobile + "-" + item.CustomerName, item.Address, item.CB);
                            DueAll.Add(new DuePay
                            {

                                CustomerName = item.Mobile+"-"+item.CustomerName,
                                Address = item.Address,
                                Amount = item.CB,
                                SL = sn++
                            });
                        }



                    }
                    POSApplication.Report.rptDueSummery report = new Report.rptDueSummery(DueAll);
                    //POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
                    report.ShowPreviewDialog();
                }
            }
                   

             
            //if (dateTimePicker1.Value > dateTimePicker2.Value)
            //    MessageBox.Show("End Date Must be greater than Start Date");
            //else
            //{
            //    using (Context context = new Context())
            //    {

            //        int sn = 1;
            //        int customerID = Convert.ToInt32(cmbCustomer.SelectedValue);
            //        detailAll = new List<SaleSummeryAllCustomer>();
            //        foreach (SmartCardTransaction trans in context.SmartCardTransactions.Include(t => t.Customer).Where(t => !t.Void && DbFunctions.TruncateTime(t.Datetime) >= dateTimePicker1.Value.Date && DbFunctions.TruncateTime(t.Datetime) <= dateTimePicker2.Value.Date && t.CustomerID == customerID))
            //        {

            //            //grdTransAmount.Rows.Add(trans.ID, sn++, trans.Customer.CustomerName, trans.Amount);
            //            detailAll.Add(new SaleSummeryAllCustomer
            //            {
                            
            //                CustomerName= trans.Customer.CustomerName,
            //                TransType=trans.IsCredit==true?"Debit":"Credit",
            //                date=trans.Datetime,
            //                SL = sn++,
            //                Amount = trans.Amount
            //            });


            //        }

            //        POSApplication.Report.rptSaleSummeryNew report = new Report.rptSaleSummeryNew(detailAll);
            //        //POSApplication.Report.SinglePageHelper.GenerateSinglePageReport(report);
            //        report.ShowPreviewDialog();
            //    }
            //}
        }

        private void btnsubmit_Click(object sender, System.EventArgs e)
        {
            grdTransAmount.Rows.Clear();
            if (cmbCustomer.Text==string.Empty)
                MessageBox.Show("Please Select Selected Type !!!");
            else
            {
                using (Context context = new Context())
                {

                    int sn = 1;
                   
                    if (cmbCustomer.Text == "All")
                    {
                        //foreach (Customer custs in context.Customers.Where(t =>!t.Void && t.ID>1 && t.CB>0 ).OrderBy(t=>t.CustomerName))
                        //{
                        //    grdTransAmount.Rows.Add(custs.ID, sn++, custs.Mobile + "-" + custs.CustomerName, custs.Address, custs.CB);
                        //}
                        decimal dueAmount = 0;

                        var item = (from t in context.SmartCardTransactions.Include(t => t.Customer).ToList()
                                    where (!t.Void && t.Datetime<=dateTimePicker1.Value.Date)
                                    group t by new { t.Customer.CustomerName, t.Customer.Mobile, t.Customer.Address, t.Customer.ID } into tt
                                    select new { tt.Key.CustomerName, tt.Key.Mobile, tt.Key.Address, tt.Key.ID, Amount = tt.Where(t => !t.IsCredit).Sum(t => t.Amount) - tt.Where(t => t.IsCredit).Sum(t => t.Amount) }).ToList().OrderByDescending(t => t.CustomerName);
                        foreach (var ttt in item)
                        {
                            if (ttt.Amount >= 0)
                            {
                                dueAmount += ttt.Amount;
                                grdTransAmount.Rows.Add(ttt.ID, sn++, ttt.Mobile + "-" + ttt.CustomerName, ttt.Address, ttt.Amount);
                            }

                        }

                    }
                    else if (cmbCustomer.Text == "Date Selected")
                    {
                        var custID = context.SmartCardTransactions.Where(t => !t.Void && DbFunctions.TruncateTime(t.Datetime) >= dateTimePicker1.Value.Date && DbFunctions.TruncateTime(t.Datetime) <= dateTimePicker2.Value.Date).Select(x =>x.CustomerID).ToList();

                        var cust = context.Customers.Where(t => !custID.Contains(t.ID) && !t.Void && t.ID > 1 && t.CB > 0).Select(v => new { v.CustomerName, v.Mobile, v.Address, v.CB,v.ID });
                        foreach (var item in cust.OrderBy(t=>t.CustomerName))
                        {
                            grdTransAmount.Rows.Add(item.ID, sn++, item.Mobile + "-" + item.CustomerName, item.Address, item.CB);
                        }
                      
                       
                        
                    }

                   

                }
            }
           
        }
      
       

       
    }
}
