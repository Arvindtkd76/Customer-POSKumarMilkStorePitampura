using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PointOfSale.Extension;
using System.Security.Principal;

namespace PointOfSale
{
    public partial class testing : Form
    {
        public testing()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            foreach (var item in Enum.GetValues(typeof(Tax)))
            {
                metroComboBox1.Items.Add(item);
            }
            InitializeListView();
           
        }

        private void metroButton1_Click(object sender, EventArgs e)
        {
            if (metroComboBox1.SelectedItem != null)
            {
                Tax selectedMonth = (Tax)Enum.Parse(typeof(Tax), metroComboBox1.SelectedItem.ToString());
               string s =  Encoding.UTF8.GetString(Convert.FromBase64String(""));

               System.Threading.Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity("UserName"),null);
            }
          //  Tax t = (Tax)metroComboBox1.SelectedItem;
              
        }
        private void InitializeListView()
        {
            // Set the view to show details.
            listView1.View = View.Details;

            // Allow the user to edit item text.
            listView1.LabelEdit = true;

            // Allow the user to rearrange columns.
            listView1.AllowColumnReorder = true;

            // Select the item and subitems when selection is made.
            listView1.FullRowSelect = true;

            // Display grid lines.
            listView1.GridLines = true;

            // Sort the items in the list in ascending order.
            listView1.Sorting = SortOrder.Ascending;

            // Attach Subitems to the ListView
            listView1.Columns.Add("Title", 300, HorizontalAlignment.Left);
            listView1.Columns.Add("ID", 70, HorizontalAlignment.Left);
            listView1.Columns.Add("Price", 70, HorizontalAlignment.Left);
            listView1.Columns.Add("Publi-Date", 100, HorizontalAlignment.Left);
           

         
        }

       
    }
}
