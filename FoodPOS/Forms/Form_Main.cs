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

namespace FoodPOS.Forms
{
    public partial class Form_Main : DevExpress.XtraEditors.XtraForm
    {
        protected override FormShowMode ShowMode
        {
            get
            {
                return FormShowMode.AfterInitialization;
            }
        }
        public Form_Main()
        {
            InitializeComponent();
        }

        private void tileItem4_ItemClick(object sender, TileItemEventArgs e)
        {
            try
            {
                Form_Dashboard frm = new Form_Dashboard();
                frm.Show();
                //using (Form_Dashboard frm = new Form_Dashboard())
                //{
                //    frm.ShowDialog();
                //}
            }
            catch { }
        }

        private void tileItem5_ItemClick(object sender, TileItemEventArgs e)
        {
            try
            {
                using (Form_OrderList frm = new Form_OrderList())
                {
                    frm.ShowDialog();
                }
            }
            catch { }
        }

        private void tileItem6_ItemClick(object sender, TileItemEventArgs e)
        {
            try
            {
                Form_Configuration frm = new Form_Configuration();
                frm.Show();
            }
            catch { }
        }

        private void tileItem3_ItemClick(object sender, TileItemEventArgs e)
        {

        }
    }
}