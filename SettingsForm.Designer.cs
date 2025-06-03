namespace TRPIntegriCheck
{
    partial class SettingsForm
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
            tabControl1 = new TabControl();
            tabDevice = new TabPage();
            tableLayoutPanel5 = new TableLayoutPanel();
            groupBox3 = new GroupBox();
            radio300W = new RadioButton();
            radioTCLVanGogh = new RadioButton();
            radioYOGA = new RadioButton();
            groupBox4 = new GroupBox();
            txtIP = new TextBox();
            btnAddOrDelete = new Button();
            listBox1 = new ListBox();
            tabPage1 = new TabPage();
            tableLayoutPanel2 = new TableLayoutPanel();
            groupBox1 = new GroupBox();
            tableLayoutPanel3 = new TableLayoutPanel();
            cmbThreshold2 = new ComboBox();
            cmbThreshold3 = new ComboBox();
            txtThreshold2 = new TextBox();
            txtThreshold3 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtThreshold1 = new TextBox();
            cmbThreshold1 = new ComboBox();
            tabPage2 = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            groupBox2 = new GroupBox();
            tableLayoutPanel4 = new TableLayoutPanel();
            cmbFinger10 = new ComboBox();
            cmbFinger9 = new ComboBox();
            cmbFinger8 = new ComboBox();
            cmbFinger7 = new ComboBox();
            cmbFinger6 = new ComboBox();
            cmbFinger5 = new ComboBox();
            cmbFinger4 = new ComboBox();
            cmbFinger3 = new ComboBox();
            cmbFinger2 = new ComboBox();
            cmbFinger1 = new ComboBox();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            tabControl1.SuspendLayout();
            tabDevice.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            tabPage1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            groupBox1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tabPage2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            groupBox2.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabDevice);
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(325, 408);
            tabControl1.TabIndex = 0;
            // 
            // tabDevice
            // 
            tabDevice.Controls.Add(tableLayoutPanel5);
            tabDevice.Location = new Point(4, 24);
            tabDevice.Name = "tabDevice";
            tabDevice.Padding = new Padding(3);
            tabDevice.Size = new Size(317, 380);
            tabDevice.TabIndex = 0;
            tabDevice.Text = "Device Setting";
            tabDevice.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 1;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.Controls.Add(groupBox3, 0, 0);
            tableLayoutPanel5.Controls.Add(groupBox4, 0, 1);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(3, 3);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 2;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            tableLayoutPanel5.Size = new Size(311, 374);
            tableLayoutPanel5.TabIndex = 1;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(radio300W);
            groupBox3.Controls.Add(radioTCLVanGogh);
            groupBox3.Controls.Add(radioYOGA);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(3, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(305, 68);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            groupBox3.Text = "Device Select";
            // 
            // radio300W
            // 
            radio300W.AutoSize = true;
            radio300W.Location = new Point(16, 28);
            radio300W.Name = "radio300W";
            radio300W.Size = new Size(58, 19);
            radio300W.TabIndex = 0;
            radio300W.TabStop = true;
            radio300W.Text = "300W";
            radio300W.UseVisualStyleBackColor = true;
            radio300W.CheckedChanged += DeviceRadio_CheckedChanged;
            // 
            // radioTCLVanGogh
            // 
            radioTCLVanGogh.AutoSize = true;
            radioTCLVanGogh.Location = new Point(188, 28);
            radioTCLVanGogh.Name = "radioTCLVanGogh";
            radioTCLVanGogh.Size = new Size(100, 19);
            radioTCLVanGogh.TabIndex = 2;
            radioTCLVanGogh.TabStop = true;
            radioTCLVanGogh.Text = "TCLVanGogh";
            radioTCLVanGogh.UseVisualStyleBackColor = true;
            radioTCLVanGogh.CheckedChanged += DeviceRadio_CheckedChanged;
            // 
            // radioYOGA
            // 
            radioYOGA.AutoSize = true;
            radioYOGA.Location = new Point(100, 28);
            radioYOGA.Name = "radioYOGA";
            radioYOGA.Size = new Size(59, 19);
            radioYOGA.TabIndex = 1;
            radioYOGA.TabStop = true;
            radioYOGA.Text = "YOGA";
            radioYOGA.UseVisualStyleBackColor = true;
            radioYOGA.CheckedChanged += DeviceRadio_CheckedChanged;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtIP);
            groupBox4.Controls.Add(btnAddOrDelete);
            groupBox4.Controls.Add(listBox1);
            groupBox4.Dock = DockStyle.Fill;
            groupBox4.Location = new Point(3, 77);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(305, 294);
            groupBox4.TabIndex = 10;
            groupBox4.TabStop = false;
            groupBox4.Text = "TCP/IP Setting";
            // 
            // txtIP
            // 
            txtIP.Location = new Point(90, 253);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(209, 23);
            txtIP.TabIndex = 2;
            // 
            // btnAddOrDelete
            // 
            btnAddOrDelete.Location = new Point(9, 253);
            btnAddOrDelete.Name = "btnAddOrDelete";
            btnAddOrDelete.Size = new Size(75, 23);
            btnAddOrDelete.TabIndex = 1;
            btnAddOrDelete.Text = "Add";
            btnAddOrDelete.UseVisualStyleBackColor = true;
            btnAddOrDelete.Click += btnAddOrDelete_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(6, 22);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(293, 214);
            listBox1.TabIndex = 0;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(tableLayoutPanel2);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(317, 380);
            tabPage1.TabIndex = 1;
            tabPage1.Text = "Point Test";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(groupBox1, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(311, 374);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tableLayoutPanel3);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(305, 368);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(cmbThreshold2, 2, 2);
            tableLayoutPanel3.Controls.Add(cmbThreshold3, 2, 3);
            tableLayoutPanel3.Controls.Add(txtThreshold2, 1, 2);
            tableLayoutPanel3.Controls.Add(txtThreshold3, 1, 3);
            tableLayoutPanel3.Controls.Add(label3, 0, 1);
            tableLayoutPanel3.Controls.Add(label2, 0, 2);
            tableLayoutPanel3.Controls.Add(label1, 0, 3);
            tableLayoutPanel3.Controls.Add(txtThreshold1, 1, 1);
            tableLayoutPanel3.Controls.Add(cmbThreshold1, 2, 1);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 19);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 5;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(299, 346);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // cmbThreshold2
            // 
            cmbThreshold2.FormattingEnabled = true;
            cmbThreshold2.Location = new Point(143, 63);
            cmbThreshold2.Name = "cmbThreshold2";
            cmbThreshold2.Size = new Size(93, 23);
            cmbThreshold2.TabIndex = 8;
            cmbThreshold2.Visible = false;
            // 
            // cmbThreshold3
            // 
            cmbThreshold3.FormattingEnabled = true;
            cmbThreshold3.Location = new Point(143, 93);
            cmbThreshold3.Name = "cmbThreshold3";
            cmbThreshold3.Size = new Size(93, 23);
            cmbThreshold3.TabIndex = 7;
            cmbThreshold3.Visible = false;
            // 
            // txtThreshold2
            // 
            txtThreshold2.Dock = DockStyle.Fill;
            txtThreshold2.Location = new Point(43, 63);
            txtThreshold2.Name = "txtThreshold2";
            txtThreshold2.Size = new Size(94, 23);
            txtThreshold2.TabIndex = 5;
            txtThreshold2.Visible = false;
            // 
            // txtThreshold3
            // 
            txtThreshold3.Dock = DockStyle.Fill;
            txtThreshold3.Location = new Point(43, 93);
            txtThreshold3.Name = "txtThreshold3";
            txtThreshold3.Size = new Size(94, 23);
            txtThreshold3.TabIndex = 4;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Location = new Point(4, 37);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 2;
            label3.Text = "上限";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Location = new Point(12, 67);
            label2.Name = "label2";
            label2.Size = new Size(16, 15);
            label2.TabIndex = 1;
            label2.Text = "~";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Location = new Point(4, 97);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 0;
            label1.Text = "下限";
            // 
            // txtThreshold1
            // 
            txtThreshold1.Dock = DockStyle.Fill;
            txtThreshold1.Location = new Point(43, 33);
            txtThreshold1.Name = "txtThreshold1";
            txtThreshold1.Size = new Size(94, 23);
            txtThreshold1.TabIndex = 3;
            // 
            // cmbThreshold1
            // 
            cmbThreshold1.FormattingEnabled = true;
            cmbThreshold1.Location = new Point(143, 33);
            cmbThreshold1.Name = "cmbThreshold1";
            cmbThreshold1.Size = new Size(93, 23);
            cmbThreshold1.TabIndex = 6;
            cmbThreshold1.Visible = false;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tableLayoutPanel1);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(317, 380);
            tabPage2.TabIndex = 2;
            tabPage2.Text = "Trace Test";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(groupBox2, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(311, 374);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tableLayoutPanel4);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(3, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(305, 368);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Finger Color";
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Controls.Add(cmbFinger10, 1, 10);
            tableLayoutPanel4.Controls.Add(cmbFinger9, 1, 9);
            tableLayoutPanel4.Controls.Add(cmbFinger8, 1, 8);
            tableLayoutPanel4.Controls.Add(cmbFinger7, 1, 7);
            tableLayoutPanel4.Controls.Add(cmbFinger6, 1, 6);
            tableLayoutPanel4.Controls.Add(cmbFinger5, 1, 5);
            tableLayoutPanel4.Controls.Add(cmbFinger4, 1, 4);
            tableLayoutPanel4.Controls.Add(cmbFinger3, 1, 3);
            tableLayoutPanel4.Controls.Add(cmbFinger2, 1, 2);
            tableLayoutPanel4.Controls.Add(cmbFinger1, 1, 1);
            tableLayoutPanel4.Controls.Add(label13, 0, 10);
            tableLayoutPanel4.Controls.Add(label12, 0, 9);
            tableLayoutPanel4.Controls.Add(label11, 0, 8);
            tableLayoutPanel4.Controls.Add(label10, 0, 7);
            tableLayoutPanel4.Controls.Add(label9, 0, 6);
            tableLayoutPanel4.Controls.Add(label8, 0, 4);
            tableLayoutPanel4.Controls.Add(label7, 0, 5);
            tableLayoutPanel4.Controls.Add(label6, 0, 3);
            tableLayoutPanel4.Controls.Add(label5, 0, 2);
            tableLayoutPanel4.Controls.Add(label4, 0, 1);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(3, 19);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 12;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel4.Size = new Size(299, 346);
            tableLayoutPanel4.TabIndex = 1;
            // 
            // cmbFinger10
            // 
            cmbFinger10.FormattingEnabled = true;
            cmbFinger10.Location = new Point(93, 303);
            cmbFinger10.Name = "cmbFinger10";
            cmbFinger10.Size = new Size(93, 23);
            cmbFinger10.TabIndex = 22;
            // 
            // cmbFinger9
            // 
            cmbFinger9.FormattingEnabled = true;
            cmbFinger9.Location = new Point(93, 273);
            cmbFinger9.Name = "cmbFinger9";
            cmbFinger9.Size = new Size(93, 23);
            cmbFinger9.TabIndex = 21;
            // 
            // cmbFinger8
            // 
            cmbFinger8.FormattingEnabled = true;
            cmbFinger8.Location = new Point(93, 243);
            cmbFinger8.Name = "cmbFinger8";
            cmbFinger8.Size = new Size(93, 23);
            cmbFinger8.TabIndex = 20;
            // 
            // cmbFinger7
            // 
            cmbFinger7.FormattingEnabled = true;
            cmbFinger7.Location = new Point(93, 213);
            cmbFinger7.Name = "cmbFinger7";
            cmbFinger7.Size = new Size(93, 23);
            cmbFinger7.TabIndex = 19;
            // 
            // cmbFinger6
            // 
            cmbFinger6.FormattingEnabled = true;
            cmbFinger6.Location = new Point(93, 183);
            cmbFinger6.Name = "cmbFinger6";
            cmbFinger6.Size = new Size(93, 23);
            cmbFinger6.TabIndex = 18;
            // 
            // cmbFinger5
            // 
            cmbFinger5.FormattingEnabled = true;
            cmbFinger5.Location = new Point(93, 153);
            cmbFinger5.Name = "cmbFinger5";
            cmbFinger5.Size = new Size(93, 23);
            cmbFinger5.TabIndex = 17;
            // 
            // cmbFinger4
            // 
            cmbFinger4.FormattingEnabled = true;
            cmbFinger4.Location = new Point(93, 123);
            cmbFinger4.Name = "cmbFinger4";
            cmbFinger4.Size = new Size(93, 23);
            cmbFinger4.TabIndex = 16;
            // 
            // cmbFinger3
            // 
            cmbFinger3.FormattingEnabled = true;
            cmbFinger3.Location = new Point(93, 93);
            cmbFinger3.Name = "cmbFinger3";
            cmbFinger3.Size = new Size(93, 23);
            cmbFinger3.TabIndex = 15;
            // 
            // cmbFinger2
            // 
            cmbFinger2.FormattingEnabled = true;
            cmbFinger2.Location = new Point(93, 63);
            cmbFinger2.Name = "cmbFinger2";
            cmbFinger2.Size = new Size(93, 23);
            cmbFinger2.TabIndex = 14;
            // 
            // cmbFinger1
            // 
            cmbFinger1.FormattingEnabled = true;
            cmbFinger1.Location = new Point(93, 33);
            cmbFinger1.Name = "cmbFinger1";
            cmbFinger1.Size = new Size(93, 23);
            cmbFinger1.TabIndex = 13;
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.None;
            label13.AutoSize = true;
            label13.Location = new Point(17, 307);
            label13.Name = "label13";
            label13.Size = new Size(56, 15);
            label13.TabIndex = 12;
            label13.Text = "Finger10";
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.None;
            label12.AutoSize = true;
            label12.Location = new Point(20, 277);
            label12.Name = "label12";
            label12.Size = new Size(49, 15);
            label12.TabIndex = 11;
            label12.Text = "Finger9";
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.None;
            label11.AutoSize = true;
            label11.Location = new Point(20, 247);
            label11.Name = "label11";
            label11.Size = new Size(49, 15);
            label11.TabIndex = 10;
            label11.Text = "Finger8";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.None;
            label10.AutoSize = true;
            label10.Location = new Point(20, 217);
            label10.Name = "label10";
            label10.Size = new Size(49, 15);
            label10.TabIndex = 9;
            label10.Text = "Finger7";
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.None;
            label9.AutoSize = true;
            label9.Location = new Point(20, 187);
            label9.Name = "label9";
            label9.Size = new Size(49, 15);
            label9.TabIndex = 8;
            label9.Text = "Finger6";
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.None;
            label8.AutoSize = true;
            label8.Location = new Point(20, 127);
            label8.Name = "label8";
            label8.Size = new Size(49, 15);
            label8.TabIndex = 7;
            label8.Text = "Finger4";
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.None;
            label7.AutoSize = true;
            label7.Location = new Point(20, 157);
            label7.Name = "label7";
            label7.Size = new Size(49, 15);
            label7.TabIndex = 6;
            label7.Text = "Finger5";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.None;
            label6.AutoSize = true;
            label6.Location = new Point(20, 97);
            label6.Name = "label6";
            label6.Size = new Size(49, 15);
            label6.TabIndex = 5;
            label6.Text = "Finger3";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.Location = new Point(20, 67);
            label5.Name = "label5";
            label5.Size = new Size(49, 15);
            label5.TabIndex = 4;
            label5.Text = "Finger2";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Location = new Point(20, 37);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 3;
            label4.Text = "Finger1";
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(325, 408);
            Controls.Add(tabControl1);
            Name = "SettingsForm";
            Text = "SettingsForm";
            FormClosed += SettingsForm_FormClosed;
            Load += SettingsForm_Load;
            tabControl1.ResumeLayout(false);
            tabDevice.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            tabPage1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tabPage2.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TableLayoutPanel tableLayoutPanel2;
        private GroupBox groupBox1;
        private TableLayoutPanel tableLayoutPanel3;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cmbThreshold2;
        private ComboBox cmbThreshold3;
        private TextBox txtThreshold2;
        private TextBox txtThreshold3;
        private TextBox txtThreshold1;
        private ComboBox cmbThreshold1;
        private TableLayoutPanel tableLayoutPanel1;
        private GroupBox groupBox2;
        private TableLayoutPanel tableLayoutPanel4;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private ComboBox cmbFinger10;
        private ComboBox cmbFinger9;
        private ComboBox cmbFinger8;
        private ComboBox cmbFinger7;
        private ComboBox cmbFinger6;
        private ComboBox cmbFinger5;
        private ComboBox cmbFinger4;
        private ComboBox cmbFinger3;
        private ComboBox cmbFinger2;
        private ComboBox cmbFinger1;
        private TabPage tabDevice;
        private TableLayoutPanel tableLayoutPanel5;
        private GroupBox groupBox3;
        private RadioButton radio300W;
        private RadioButton radioTCLVanGogh;
        private RadioButton radioYOGA;
        private GroupBox groupBox4;
        private ListBox listBox1;
        private TextBox txtIP;
        private Button btnAddOrDelete;
    }
}