using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Data.CustomBtn
{
    public partial class EatInBtn : DevExpress.XtraEditors.XtraUserControl
    {
        public EatInBtn()
        {
            InitializeComponent();
            labelControl1.Parent = pictureEdit1;
            labelControl2.Parent = pictureEdit1;
        }
    }
}
