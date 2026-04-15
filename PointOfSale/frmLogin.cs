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
using System.Threading;
using PointOfSale.Extension;
using PointOfSale.Models;

namespace PointOfSale
{
    public partial class frmLogin : MetroFramework.Forms.MetroForm
    {
      
        public frmLogin()
        {
           // Thread t = new Thread(new ThreadStart(Loading));
           // t.Start();
            InitializeComponent();
           // t.Abort();
        }

        static frmLogin _instance;
        public static frmLogin Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new frmLogin();
                return _instance;

            }
        }
       
        void Loading()
        {
            frmSplashScreen s = new frmSplashScreen();
            Application.Run(s);
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            //  Thread.CurrentThread.Suspend();
            //  Application.Exit();
            base.OnClosing(e);
        }

       
        private void UserFormNew_Load(object sender, EventArgs e)
        {
            _instance = this;
            this.StyleManager = metroStyleManager1;
            metroStyleManager1.Theme = MetroFramework.MetroThemeStyle.Light;
            metroStyleManager1.Style = MetroFramework.MetroColorStyle.Green;

            if (Properties.Settings.Default.RememberMe)
            {
                txtUserName.Text = Properties.Settings.Default.UserName;
                txtPassword.Text = Properties.Settings.Default.Password;
                chkRememberMe.Checked = true;
            }
        }
      
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                MetroFramework.MetroMessageBox.Show(this, "Please enter your username", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserName.Focus();
                return;
            }
            try
            {
                if (chkRememberMe.Checked)
                {
                    Properties.Settings.Default.UserName = txtUserName.Text;
                    Properties.Settings.Default.Password = txtPassword.Text;
                }
                else
                {
                    Properties.Settings.Default.UserName = null;
                    Properties.Settings.Default.Password = null;
                }
                Properties.Settings.Default.RememberMe = chkRememberMe.Checked;
                Properties.Settings.Default.Save();
                using (Context context = new Context())
                {
                    // context.Database.CreateIfNotExists();
                    var x = context.Users.FirstOrDefault(t => t.UserName.Equals(txtUserName.Text) && t.Password.Equals(txtPassword.Text));
                    if (x != null)
                    {
                        GlobalData.UserIDName = new KeyValuePair<int, string>(x.UserID, x.UserName);
                        //if (!GlobalData.UserIDName.Value.Equals("Admin"))
                        //{
                        //    DesingTouch d = new DesingTouch();
                        //    this.Hide();
                        //    d.ShowDialog();
                        //}

                        //else
                        //{
                            using (MainForm m = new MainForm())
                            {
                                this.Hide();
                                m.ShowDialog();
                            }
                        //}
                    }
                    else
                        MetroFramework.MetroMessageBox.Show(this, "Your username and password don't match", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {

                Exception raise = dbEx;
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        string message = string.Format("{0}:{1}",
                            validationErrors.Entry.Entity.ToString(),
                            validationError.ErrorMessage);
                        // raise a new exception nesting  
                        // the current instance as InnerException  
                        raise = new InvalidOperationException(message, raise);
                    }
                }

            }
            catch (Exception ex)
            {
                MetroFramework.MetroMessageBox.Show(this, ex.Message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void chkRememberMe_CheckedChanged(object sender, EventArgs e)
        {
            if (chkRememberMe.Checked)
            {
                Properties.Settings.Default.UserName = txtUserName.Text;
                Properties.Settings.Default.Password = txtPassword.Text;
            }
            else
            {
                Properties.Settings.Default.UserName = null;
                Properties.Settings.Default.Password = null;
            }
            Properties.Settings.Default.RememberMe = chkRememberMe.Checked;
            Properties.Settings.Default.Save();
        }

        private void metroLink1_Click(object sender, EventArgs e)
        {
            if (metroLink1.Text == "Show Password")
                txtPassword.PasswordChar = '\0';
            else
                txtPassword.PasswordChar = '*';
            metroLink1.Text = metroLink1.Text == "Show Password" ? "Hide Password" : "Show Password";
        }
    }
}
