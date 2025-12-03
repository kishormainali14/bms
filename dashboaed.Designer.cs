namespace BMS
{
    partial class dashboaed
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
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            lblcount1 = new Label();
            label3 = new Label();
            panel3 = new Panel();
            lblcount2 = new Label();
            label5 = new Label();
            panel4 = new Panel();
            lblcount3 = new Label();
            label7 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 84);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(166, 21);
            label1.Name = "label1";
            label1.Size = new Size(502, 46);
            label1.TabIndex = 0;
            label1.Text = "EVER TRUST BANK DASHBOARD";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.None;
            panel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel2.BackColor = Color.FromArgb(192, 0, 192);
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(lblcount1);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(49, 135);
            panel2.Name = "panel2";
            panel2.Size = new Size(238, 136);
            panel2.TabIndex = 4;
            // 
            // lblcount1
            // 
            lblcount1.AutoSize = true;
            lblcount1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblcount1.ForeColor = Color.White;
            lblcount1.Location = new Point(82, 70);
            lblcount1.Name = "lblcount1";
            lblcount1.Size = new Size(33, 38);
            lblcount1.TabIndex = 1;
            lblcount1.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(4, 12);
            label3.Name = "label3";
            label3.Size = new Size(227, 38);
            label3.TabIndex = 0;
            label3.Text = "Total Customers";
            label3.Click += label3_Click;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.None;
            panel3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel3.BackColor = Color.FromArgb(192, 0, 192);
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(lblcount2);
            panel3.Controls.Add(label5);
            panel3.Location = new Point(534, 135);
            panel3.Name = "panel3";
            panel3.Size = new Size(238, 136);
            panel3.TabIndex = 5;
            // 
            // lblcount2
            // 
            lblcount2.AutoSize = true;
            lblcount2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblcount2.ForeColor = Color.White;
            lblcount2.ImageAlign = ContentAlignment.MiddleRight;
            lblcount2.Location = new Point(66, 70);
            lblcount2.Name = "lblcount2";
            lblcount2.Size = new Size(33, 38);
            lblcount2.TabIndex = 1;
            lblcount2.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(35, 12);
            label5.Name = "label5";
            label5.Size = new Size(164, 38);
            label5.TabIndex = 0;
            label5.Text = "Total Loans";
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.None;
            panel4.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel4.BackColor = Color.FromArgb(192, 0, 192);
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Controls.Add(lblcount3);
            panel4.Controls.Add(label7);
            panel4.Location = new Point(294, 318);
            panel4.Name = "panel4";
            panel4.Size = new Size(238, 136);
            panel4.TabIndex = 6;
            // 
            // lblcount3
            // 
            lblcount3.AutoSize = true;
            lblcount3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblcount3.ForeColor = Color.White;
            lblcount3.Location = new Point(86, 62);
            lblcount3.Name = "lblcount3";
            lblcount3.Size = new Size(33, 38);
            lblcount3.TabIndex = 1;
            lblcount3.Text = "0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(2, 9);
            label7.Name = "label7";
            label7.Size = new Size(229, 38);
            label7.TabIndex = 0;
            label7.Text = "Total Employees";
            label7.Click += label7_Click;
            // 
            // dashboaed
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2025_07_26_2126321;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 532);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            DoubleBuffered = true;
            Name = "dashboaed";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "dashboaed";
            Load += dashboaed_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Label label3;
        private Label lblcount1;
        private Panel panel3;
        private Label lblcount2;
        private Label label5;
        private Panel panel4;
        private Label lblcount3;
        private Label label7;
    }
}