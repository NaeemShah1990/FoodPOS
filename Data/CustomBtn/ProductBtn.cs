using System;

namespace Data.CustomBtn
{
    public partial class ProductBtn : DevExpress.XtraEditors.XtraUserControl
    {
        public ProductBtn()
        {
            InitializeComponent();
            labelControl1.Parent = pictureEdit1;
            labelControl2.Parent = pictureEdit1;
            panelControl1.Parent = pictureEdit1;
        }

        private void labelControl1_Click(object sender, EventArgs e)
        {
            base.OnClick(e);
        }
    }
}
