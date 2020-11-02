namespace FoodPOS.Forms
{
    partial class Form_CustomerOrders
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_CustomerOrders));
            this.config_CustomerOrders1 = new FoodPOS.UserControls.Config_CustomerOrders();
            this.SuspendLayout();
            // 
            // config_CustomerOrders1
            // 
            this.config_CustomerOrders1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.config_CustomerOrders1.Location = new System.Drawing.Point(0, 0);
            this.config_CustomerOrders1.Name = "config_CustomerOrders1";
            this.config_CustomerOrders1.Size = new System.Drawing.Size(735, 465);
            this.config_CustomerOrders1.TabIndex = 0;
            // 
            // Form_CustomerOrders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(735, 465);
            this.Controls.Add(this.config_CustomerOrders1);
            this.DoubleBuffered = true;
            this.IconOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("Form_CustomerOrders.IconOptions.SvgImage")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_CustomerOrders";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Orders";
            this.TopMost = true;
            this.ResumeLayout(false);

        }

        #endregion

        private UserControls.Config_CustomerOrders config_CustomerOrders1;
    }
}