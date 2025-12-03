namespace BMS
{
    partial class home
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(home));
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            Customer = new Button();
            label3 = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Blue;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(971, 57);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(452, 46);
            label1.TabIndex = 0;
            label1.Text = "Bank  System Management";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Red;
            panel2.Controls.Add(button6);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(Customer);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 57);
            panel2.Name = "panel2";
            panel2.Size = new Size(248, 506);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // button6
            // 
            button6.Location = new Point(31, 465);
            button6.Name = "button6";
            button6.Size = new Size(176, 29);
            button6.TabIndex = 7;
            button6.Text = "Employee";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.Location = new Point(31, 158);
            button5.Name = "button5";
            button5.Size = new Size(176, 29);
            button5.TabIndex = 6;
            button5.Text = "Dashboard";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Location = new Point(31, 286);
            button4.Name = "button4";
            button4.Size = new Size(176, 29);
            button4.TabIndex = 5;
            button4.Text = "Account";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new Point(31, 408);
            button3.Name = "button3";
            button3.Size = new Size(176, 29);
            button3.TabIndex = 4;
            button3.Text = "Loan";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(31, 348);
            button2.Name = "button2";
            button2.Size = new Size(176, 29);
            button2.TabIndex = 3;
            button2.Text = "Transaction";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Customer
            // 
            Customer.Location = new Point(31, 223);
            Customer.Name = "Customer";
            Customer.Size = new Size(176, 29);
            Customer.TabIndex = 2;
            Customer.Text = "Customer";
            Customer.UseVisualStyleBackColor = true;
            Customer.Click += Customer_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 80);
            label3.Name = "label3";
            label3.Size = new Size(0, 38);
            label3.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(44, 42);
            label2.Name = "label2";
            label2.Size = new Size(146, 76);
            label2.TabIndex = 0;
            label2.Text = "EverTrust \r\n   Bank";
            label2.Click += label2_Click;
            // 
            // home
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(971, 563);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "home";
            Text = "home";
            WindowState = FormWindowState.Maximized;
            Load += home_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button btnManageUsers;
        private Button button6;
        private Button button5;
        private Button Customer;
    }
}