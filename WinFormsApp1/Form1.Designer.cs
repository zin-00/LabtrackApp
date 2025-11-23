namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            timer_lbl = new Label();
            data_lbl = new Label();
            tableLayoutPanel5 = new TableLayoutPanel();
            pictureBox1 = new PictureBox();
            tableLayoutPanel4 = new TableLayoutPanel();
            tableLayoutPanel6 = new TableLayoutPanel();
            label2 = new Label();
            Ip_lbl = new Label();
            label5 = new Label();
            lab_lbl = new Label();
            label6 = new Label();
            con_lbl = new Label();
            label1 = new Label();
            Pc_lbl = new Label();
            label3 = new Label();
            mc_lbl = new Label();
            label4 = new Label();
            state_lbl = new Label();
            tableLayoutPanel7 = new TableLayoutPanel();
            tableLayoutPanel9 = new TableLayoutPanel();
            label7 = new Label();
            tableLayoutPanel8 = new TableLayoutPanel();
            debug_lbl = new Label();
            timer2 = new System.Windows.Forms.Timer(components);
            timer1 = new System.Windows.Forms.Timer(components);
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            tableLayoutPanel7.SuspendLayout();
            tableLayoutPanel9.SuspendLayout();
            tableLayoutPanel8.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1.14638448F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 97.44268F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1.41093469F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1134, 730);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 0, 0);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel4, 0, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(16, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 35.58559F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 64.41441F));
            tableLayoutPanel2.Size = new Size(1099, 724);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.AutoSize = true;
            tableLayoutPanel3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(timer_lbl, 0, 1);
            tableLayoutPanel3.Controls.Add(data_lbl, 0, 2);
            tableLayoutPanel3.Controls.Add(tableLayoutPanel5, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 3;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel3.Size = new Size(1093, 251);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // timer_lbl
            // 
            timer_lbl.AutoSize = true;
            timer_lbl.Dock = DockStyle.Fill;
            timer_lbl.Font = new Font("Tahoma", 72F, FontStyle.Bold, GraphicsUnit.Point, 0);
            timer_lbl.ForeColor = SystemColors.ControlLightLight;
            timer_lbl.Location = new Point(3, 115);
            timer_lbl.Name = "timer_lbl";
            timer_lbl.Size = new Size(1087, 115);
            timer_lbl.TabIndex = 1;
            timer_lbl.Text = "00:00:00";
            timer_lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // data_lbl
            // 
            data_lbl.AutoSize = true;
            data_lbl.Dock = DockStyle.Fill;
            data_lbl.Font = new Font("Consolas", 10F, FontStyle.Bold);
            data_lbl.ForeColor = SystemColors.ControlLightLight;
            data_lbl.Location = new Point(3, 230);
            data_lbl.Name = "data_lbl";
            data_lbl.Size = new Size(1087, 21);
            data_lbl.TabIndex = 2;
            data_lbl.Text = "ddd, dd MMM yyyy";
            data_lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.AutoSize = true;
            tableLayoutPanel5.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel5.ColumnCount = 7;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.1579018F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.1578932F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.1578932F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21.0526333F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.1578932F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.1578932F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.1578932F));
            tableLayoutPanel5.Controls.Add(pictureBox1, 3, 1);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(3, 3);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 2;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            tableLayoutPanel5.Size = new Size(1087, 109);
            tableLayoutPanel5.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(432, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(222, 82);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.AutoSize = true;
            tableLayoutPanel4.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(tableLayoutPanel6, 0, 0);
            tableLayoutPanel4.Controls.Add(tableLayoutPanel7, 0, 1);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(3, 260);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 2;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new Size(1093, 461);
            tableLayoutPanel4.TabIndex = 1;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.AutoSize = true;
            tableLayoutPanel6.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel6.ColumnCount = 11;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.091073F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.091074F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.091074F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.091074F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.091074F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.091074F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.091074F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.091074F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.091074F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.090165F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.090165F));
            tableLayoutPanel6.Controls.Add(label2, 6, 1);
            tableLayoutPanel6.Controls.Add(Ip_lbl, 6, 2);
            tableLayoutPanel6.Controls.Add(label5, 6, 3);
            tableLayoutPanel6.Controls.Add(lab_lbl, 6, 4);
            tableLayoutPanel6.Controls.Add(label6, 6, 5);
            tableLayoutPanel6.Controls.Add(con_lbl, 6, 6);
            tableLayoutPanel6.Controls.Add(label1, 4, 1);
            tableLayoutPanel6.Controls.Add(Pc_lbl, 4, 2);
            tableLayoutPanel6.Controls.Add(label3, 4, 3);
            tableLayoutPanel6.Controls.Add(mc_lbl, 4, 4);
            tableLayoutPanel6.Controls.Add(label4, 4, 5);
            tableLayoutPanel6.Controls.Add(state_lbl, 4, 6);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(3, 3);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 9;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 9.091076F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 9.091076F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 9.091076F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 9.091076F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 9.091076F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 9.091076F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 9.091076F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 9.091076F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 9.091076F));
            tableLayoutPanel6.Size = new Size(1087, 224);
            tableLayoutPanel6.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Consolas", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(591, 24);
            label2.Name = "label2";
            label2.Size = new Size(80, 24);
            label2.TabIndex = 1;
            label2.Text = "IP ADDRESS";
            // 
            // Ip_lbl
            // 
            Ip_lbl.AutoSize = true;
            Ip_lbl.Font = new Font("Consolas", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Ip_lbl.ForeColor = SystemColors.ButtonHighlight;
            Ip_lbl.Location = new Point(591, 48);
            Ip_lbl.Name = "Ip_lbl";
            Ip_lbl.Size = new Size(90, 24);
            Ip_lbl.TabIndex = 9;
            Ip_lbl.Text = "000.000.0.1";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Consolas", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(591, 72);
            label5.Name = "label5";
            label5.Size = new Size(90, 24);
            label5.TabIndex = 4;
            label5.Text = "LABORATORY";
            // 
            // lab_lbl
            // 
            lab_lbl.AutoSize = true;
            lab_lbl.Font = new Font("Consolas", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lab_lbl.ForeColor = SystemColors.ButtonHighlight;
            lab_lbl.Location = new Point(591, 96);
            lab_lbl.Name = "lab_lbl";
            lab_lbl.Size = new Size(36, 19);
            lab_lbl.TabIndex = 10;
            lab_lbl.Text = "000";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Consolas", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(591, 120);
            label6.Name = "label6";
            label6.Size = new Size(90, 24);
            label6.TabIndex = 5;
            label6.Text = "CONNECTION";
            // 
            // con_lbl
            // 
            con_lbl.AutoSize = true;
            con_lbl.Font = new Font("Consolas", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            con_lbl.ForeColor = SystemColors.ButtonHighlight;
            con_lbl.Location = new Point(591, 144);
            con_lbl.Name = "con_lbl";
            con_lbl.Size = new Size(72, 19);
            con_lbl.TabIndex = 11;
            con_lbl.Text = "Unknown";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Consolas", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(395, 24);
            label1.Name = "label1";
            label1.Size = new Size(90, 24);
            label1.TabIndex = 0;
            label1.Text = "WORKSTATION";
            // 
            // Pc_lbl
            // 
            Pc_lbl.AutoSize = true;
            Pc_lbl.Font = new Font("Consolas", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Pc_lbl.ForeColor = SystemColors.ButtonHighlight;
            Pc_lbl.Location = new Point(395, 48);
            Pc_lbl.Name = "Pc_lbl";
            Pc_lbl.Size = new Size(54, 19);
            Pc_lbl.TabIndex = 6;
            Pc_lbl.Text = "00-00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Consolas", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(395, 72);
            label3.Name = "label3";
            label3.Size = new Size(40, 22);
            label3.TabIndex = 2;
            label3.Text = "MAC";
            // 
            // mc_lbl
            // 
            mc_lbl.AutoSize = true;
            mc_lbl.Font = new Font("Consolas", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mc_lbl.ForeColor = SystemColors.ButtonHighlight;
            mc_lbl.Location = new Point(395, 96);
            mc_lbl.Name = "mc_lbl";
            mc_lbl.Size = new Size(90, 24);
            mc_lbl.TabIndex = 7;
            mc_lbl.Text = "00-00-00-00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Consolas", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(395, 120);
            label4.Name = "label4";
            label4.Size = new Size(60, 22);
            label4.TabIndex = 3;
            label4.Text = "STATE";
            // 
            // state_lbl
            // 
            state_lbl.AutoSize = true;
            state_lbl.Font = new Font("Consolas", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            state_lbl.ForeColor = SystemColors.ButtonHighlight;
            state_lbl.Location = new Point(395, 144);
            state_lbl.Name = "state_lbl";
            state_lbl.Size = new Size(72, 19);
            state_lbl.TabIndex = 8;
            state_lbl.Text = "Unknown";
            // 
            // tableLayoutPanel7
            // 
            tableLayoutPanel7.ColumnCount = 2;
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.Controls.Add(tableLayoutPanel9, 1, 0);
            tableLayoutPanel7.Controls.Add(tableLayoutPanel8, 0, 0);
            tableLayoutPanel7.Dock = DockStyle.Fill;
            tableLayoutPanel7.Location = new Point(3, 233);
            tableLayoutPanel7.Name = "tableLayoutPanel7";
            tableLayoutPanel7.RowCount = 1;
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.Size = new Size(1087, 225);
            tableLayoutPanel7.TabIndex = 1;
            // 
            // tableLayoutPanel9
            // 
            tableLayoutPanel9.ColumnCount = 5;
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel9.Controls.Add(label7, 4, 5);
            tableLayoutPanel9.Dock = DockStyle.Fill;
            tableLayoutPanel9.Location = new Point(546, 3);
            tableLayoutPanel9.Name = "tableLayoutPanel9";
            tableLayoutPanel9.RowCount = 6;
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel9.Size = new Size(538, 219);
            tableLayoutPanel9.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Consolas", 6F);
            label7.ForeColor = Color.White;
            label7.Location = new Point(431, 180);
            label7.Name = "label7";
            label7.Size = new Size(98, 28);
            label7.TabIndex = 12;
            label7.Text = "Developed by: Zin.";
            // 
            // tableLayoutPanel8
            // 
            tableLayoutPanel8.AutoSize = true;
            tableLayoutPanel8.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel8.ColumnCount = 2;
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel8.Controls.Add(debug_lbl, 0, 0);
            tableLayoutPanel8.Dock = DockStyle.Fill;
            tableLayoutPanel8.Location = new Point(3, 3);
            tableLayoutPanel8.Name = "tableLayoutPanel8";
            tableLayoutPanel8.RowCount = 1;
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel8.Size = new Size(537, 219);
            tableLayoutPanel8.TabIndex = 0;
            // 
            // debug_lbl
            // 
            debug_lbl.AutoSize = true;
            debug_lbl.Dock = DockStyle.Fill;
            debug_lbl.FlatStyle = FlatStyle.System;
            debug_lbl.Font = new Font("Consolas", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            debug_lbl.ForeColor = SystemColors.ButtonHighlight;
            debug_lbl.Location = new Point(3, 0);
            debug_lbl.Name = "debug_lbl";
            debug_lbl.Size = new Size(262, 219);
            debug_lbl.TabIndex = 0;
            debug_lbl.Text = "Debug";
            debug_lbl.Click += debug_lbl_Click;
            // 
            // timer2
            // 
            timer2.Enabled = true;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.Black;
            ClientSize = new Size(1134, 730);
            Controls.Add(tableLayoutPanel1);
            Cursor = Cursors.Hand;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            ShowIcon = false;
            ShowInTaskbar = false;
            Text = "Labtrack";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel6.PerformLayout();
            tableLayoutPanel7.ResumeLayout(false);
            tableLayoutPanel7.PerformLayout();
            tableLayoutPanel9.ResumeLayout(false);
            tableLayoutPanel9.PerformLayout();
            tableLayoutPanel8.ResumeLayout(false);
            tableLayoutPanel8.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel3;
        private Label timer_lbl;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer1;
        private Label data_lbl;
        private TableLayoutPanel tableLayoutPanel5;
        private PictureBox pictureBox1;
        private TableLayoutPanel tableLayoutPanel4;
        private TableLayoutPanel tableLayoutPanel6;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label Pc_lbl;
        private Label mc_lbl;
        private Label state_lbl;
        private Label Ip_lbl;
        private Label lab_lbl;
        private Label con_lbl;
        private TableLayoutPanel tableLayoutPanel7;
        private TableLayoutPanel tableLayoutPanel9;
        private TableLayoutPanel tableLayoutPanel8;
        private Label debug_lbl;
        private Label label7;
    }
}
