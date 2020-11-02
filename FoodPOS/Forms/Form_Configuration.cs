using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace FoodPOS.Forms
{
    public partial class Form_Configuration : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm
    {
        protected override FormShowMode ShowMode
        {
            get
            {
                return FormShowMode.AfterInitialization;
            }
        }

        public Form_Configuration()
        {
            InitializeComponent();
           // Thread.Sleep(1000);
        }
    }
}
