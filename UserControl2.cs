using System;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace OnlinePharmacy
{
    public partial class UserControl2 : UserControl
    {
        private Panel scrollPanel;
        private Guna2VScrollBar guna2VScrollBar1;

        // Example medicine panels (add your actual panels here)
        private Panel panel1, panel2, panel3;

        public UserControl2()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.scrollPanel = new Panel();
            this.guna2VScrollBar1 = new Guna2VScrollBar();

            // Example panels (replace with your actual medicine panels)
            this.panel1 = new Panel();
            this.panel2 = new Panel();
            this.panel3 = new Panel();

            // 
            // scrollPanel
            // 
            this.scrollPanel.Dock = DockStyle.Fill;
            this.scrollPanel.AutoScroll = false; // Disable default scrollbars
            this.scrollPanel.BackColor = System.Drawing.Color.White;
            this.scrollPanel.Location = new System.Drawing.Point(0, 0);
            this.scrollPanel.Name = "scrollPanel";
            this.scrollPanel.Size = new System.Drawing.Size(1085, 483);
            this.scrollPanel.TabIndex = 0;

            // Add example panels to scrollPanel (arrange as needed)
            this.panel1.BackColor = System.Drawing.Color.Gainsboro;
            this.panel1.Location = new System.Drawing.Point(20, 20);
            this.panel1.Size = new System.Drawing.Size(233, 379);

            this.panel2.BackColor = System.Drawing.Color.Gainsboro;
            this.panel2.Location = new System.Drawing.Point(273, 20);
            this.panel2.Size = new System.Drawing.Size(233, 379);

            this.panel3.BackColor = System.Drawing.Color.Gainsboro;
            this.panel3.Location = new System.Drawing.Point(526, 20);
            this.panel3.Size = new System.Drawing.Size(233, 379);

            this.scrollPanel.Controls.Add(this.panel1);
            this.scrollPanel.Controls.Add(this.panel2);
            this.scrollPanel.Controls.Add(this.panel3);

            // 
            // guna2VScrollBar1
            // 
            this.guna2VScrollBar1.BindingContainer = this.scrollPanel;
            this.guna2VScrollBar1.Dock = DockStyle.Right;
            this.guna2VScrollBar1.FillColor = System.Drawing.Color.Gainsboro;
            this.guna2VScrollBar1.ThumbColor = System.Drawing.Color.FromArgb(182, 174, 0); // Match your theme
            this.guna2VScrollBar1.Size = new System.Drawing.Size(12, 483);
            this.guna2VScrollBar1.Name = "guna2VScrollBar1";
            this.guna2VScrollBar1.TabIndex = 1;

            // 
            // UserControl2
            // 
            this.Controls.Add(this.scrollPanel);
            this.scrollPanel.Controls.Add(this.guna2VScrollBar1);
            this.Name = "UserControl2";
            this.Size = new System.Drawing.Size(1085, 483);
        }

        // Example event for AddToCart (implement as needed)
        public event Action<string, decimal> AddToCart;
    }
}
