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
    public partial class POSMain : MetroFramework.Forms.MetroForm
    {
        bool _logOut;
        
        public POSMain(string userName)
        {
            InitializeComponent();
            lblUserInfo.Text = userName;
        }

        private void lnkLogOut_Click(object sender, EventArgs e)
        {
            _logOut = true;
            this.Close();
            frmLogin.Instance.Show();
        }

        private void POSMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            //main form closed
            if (!_logOut)
                Application.Exit();
        }

        private void productMetroTile_Click(object sender, EventArgs e)
        {
            NewLogin newlogin = new NewLogin();
            newlogin.Show();
        }

        private void categoryMetroTile_Click(object sender, EventArgs e)
        {
            
        }

        private void customerMetroTile_Click(object sender, EventArgs e)
        {

        }

        private void transactionMetroTile_Click(object sender, EventArgs e)
        {
            DesingTouch d = new DesingTouch();
            d.ShowDialog();
        }

        private void metroTile16_Click(object sender, EventArgs e)
        {
           // MainForm f = new MainForm();
          //  f.Show();
        }

        private void metroTile14_Click(object sender, EventArgs e)
        {
            NewLogin l = new NewLogin();
            l.ShowDialog();
        }
    }
}
