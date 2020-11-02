using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Threading;

namespace FoodPOS.Forms
{
    public partial class Form_Login : DevExpress.XtraEditors.XtraForm
    {
        public Form_Login()
        {
            InitializeComponent();
            lblDateTime.Text = DateTime.Now.ToString("HH:mm:ss");
            Thread.Sleep(7000);
        }

        private void svgImageBox1_Click(object sender, EventArgs e)
        {

        }

        private void labelControl2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void simpleButton10_Click(object sender, EventArgs e)
        {
            try 
            {
                using (Form_Dashboard frm = new Form_Dashboard()) 
                {
                    this.Hide();
                    frm.ShowDialog();
                    this.Dispose();
                }
            }
            catch { }
        }
    }
}