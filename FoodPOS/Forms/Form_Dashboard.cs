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
using DevExpress.XtraBars.Docking2010;

namespace FoodPOS.Forms
{
    public partial class Form_Dashboard : DevExpress.XtraEditors.XtraForm
    {
        protected override FormShowMode ShowMode
        {
            get
            {
                return FormShowMode.AfterInitialization;
            }
        }
        public Form_Dashboard()
        {
            InitializeComponent();
        }

        private void labelControl2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void checkButton5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void simpleButton14_Click(object sender, EventArgs e)
        {
            try
            {
                using (Form_Configuration frm = new Form_Configuration())
                {
                    frm.ShowDialog();
                }
            }
            catch { }
        }

        private void windowsUIButtonPanel1_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            //create an overlay form
            XtraForm overlayForm = new XtraForm();
            try
            {
                WindowsUIButton btn = e.Button as WindowsUIButton;
                if (btn.Tag != null && btn.Tag.Equals("Qty"))
                {
                    //int OfrTime = Convert.ToInt32(dgvOrder.CurrentRow.Cells["Qty"].Value) * Convert.ToInt32(dgvOrder.CurrentRow.Cells["OfferTime"].Value);
                    using (Form_Qty frmQty = new Form_Qty())
                    {
                        
                        overlayForm.StartPosition = FormStartPosition.Manual;
                        overlayForm.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                        overlayForm.Opacity = .70d;
                        overlayForm.BackColor = Color.Black;
                        overlayForm.WindowState = FormWindowState.Maximized;
                        overlayForm.Location = this.Location;
                        overlayForm.ShowInTaskbar = false;
                        overlayForm.TopMost = true;
                        overlayForm.Show();

                        //Show the dialog
                        frmQty.Owner = overlayForm;
                        frmQty.ShowDialog();
                        overlayForm.Dispose();
                    }
                }
            }
            catch { overlayForm.Dispose(); }
            finally { overlayForm.Dispose(); }
        }

        private void labelControl1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}