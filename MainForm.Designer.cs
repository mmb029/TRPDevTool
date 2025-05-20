using System.Xml.XPath;

namespace TRPIntegriCheck
{
    partial class MainForm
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            panelInfo = new Panel();
            tableLayoutPanel5 = new TableLayoutPanel();
            listBoxInfo = new ListBox();
            panelData = new BufferedPanel();
            panelControl = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            chkRawTest = new CheckBox();
            tableLayoutPanel11 = new TableLayoutPanel();
            lblSNR = new Label();
            lblFrameRate = new Label();
            lblFrames = new Label();
            btnRewind = new Button();
            btnNext = new Button();
            btnPrevious = new Button();
            btnPlayPause = new Button();
            progressBarFrames = new ProgressBar();
            cmbTouchType = new ComboBox();
            chkSaveFrame = new CheckBox();
            lblExit = new Label();
            lblFullScreen = new Label();
            lblZoomIn = new Label();
            lblLoad = new Label();
            lblSave = new Label();
            lblSetting = new Label();
            lblDisplay = new Label();
            lblStartStop = new Label();
            panel3 = new Panel();
            panel2 = new Panel();
            btnExit = new Button();
            btnFullScreen = new Button();
            btnZoomIn = new Button();
            btnLoad = new Button();
            btnSave = new Button();
            btnSetting = new Button();
            btnDisplay = new Button();
            btnStartStop = new Button();
            cmbDataType = new ComboBox();
            chkShowData = new CheckBox();
            panel1 = new Panel();
            panelMessage = new Panel();
            tableLayoutPanel4 = new TableLayoutPanel();
            lblMessage = new Label();
            tabPage2 = new TabPage();
            tableLayoutPanel6 = new TableLayoutPanel();
            panelControl_Trace = new Panel();
            tableLayoutPanel7 = new TableLayoutPanel();
            label6 = new Label();
            button1 = new Button();
            cmbTraceStyle = new ComboBox();
            txtYMinorOffset = new TextBox();
            txtXMinorOffset = new TextBox();
            label1 = new Label();
            btnTraceSetting = new Button();
            label3 = new Label();
            lblClear = new Label();
            button3 = new Button();
            button2 = new Button();
            label12 = new Label();
            label10 = new Label();
            label11 = new Label();
            txtXMajorOffset = new TextBox();
            txtYMajorOffset = new TextBox();
            label9 = new Label();
            txtYLimit = new TextBox();
            txtXLimit = new TextBox();
            label8 = new Label();
            checkBox1 = new CheckBox();
            panelMessage_Trace = new Panel();
            tableLayoutPanel8 = new TableLayoutPanel();
            lblTraceMessage = new Label();
            tableLayoutPanel9 = new TableLayoutPanel();
            panelTrace = new BufferedPanel();
            panel4 = new Panel();
            tableLayoutPanel10 = new TableLayoutPanel();
            label4 = new Label();
            listBoxCoordinates = new ListBox();
            tmrPlayFrames = new System.Windows.Forms.Timer(components);
            tabPage3 = new TabPage();
            formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            panelInfo.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            panelControl.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel11.SuspendLayout();
            panelMessage.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tabPage2.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            panelControl_Trace.SuspendLayout();
            tableLayoutPanel7.SuspendLayout();
            panelMessage_Trace.SuspendLayout();
            tableLayoutPanel8.SuspendLayout();
            tableLayoutPanel9.SuspendLayout();
            panel4.SuspendLayout();
            tableLayoutPanel10.SuspendLayout();
            tabPage3.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1224, 561);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(tableLayoutPanel1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1216, 533);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Point Test";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 0, 1);
            tableLayoutPanel1.Controls.Add(panelControl, 0, 0);
            tableLayoutPanel1.Controls.Add(panelMessage, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.Size = new Size(1210, 527);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            tableLayoutPanel3.Controls.Add(panelInfo, 1, 0);
            tableLayoutPanel3.Controls.Add(panelData, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 95);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(1204, 399);
            tableLayoutPanel3.TabIndex = 1;
            // 
            // panelInfo
            // 
            panelInfo.BackColor = Color.FromArgb(64, 64, 64);
            panelInfo.Controls.Add(tableLayoutPanel5);
            panelInfo.Dock = DockStyle.Fill;
            panelInfo.Location = new Point(1007, 3);
            panelInfo.Name = "panelInfo";
            panelInfo.Size = new Size(194, 393);
            panelInfo.TabIndex = 0;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 1;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.Controls.Add(listBoxInfo, 0, 0);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(0, 0);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Absolute, 396F));
            tableLayoutPanel5.Size = new Size(194, 393);
            tableLayoutPanel5.TabIndex = 1;
            // 
            // listBoxInfo
            // 
            listBoxInfo.Dock = DockStyle.Fill;
            listBoxInfo.Font = new Font("Microsoft JhengHei UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            listBoxInfo.FormattingEnabled = true;
            listBoxInfo.ItemHeight = 35;
            listBoxInfo.Location = new Point(3, 3);
            listBoxInfo.Name = "listBoxInfo";
            listBoxInfo.Size = new Size(188, 387);
            listBoxInfo.TabIndex = 2;
            // 
            // panelData
            // 
            panelData.Dock = DockStyle.Fill;
            panelData.Location = new Point(3, 3);
            panelData.Name = "panelData";
            panelData.Size = new Size(998, 393);
            panelData.TabIndex = 1;
            panelData.Paint += panelData_Paint;
            // 
            // panelControl
            // 
            panelControl.BackColor = Color.FromArgb(64, 64, 64);
            panelControl.Controls.Add(tableLayoutPanel2);
            panelControl.Dock = DockStyle.Fill;
            panelControl.Location = new Point(3, 3);
            panelControl.Name = "panelControl";
            panelControl.Size = new Size(1204, 86);
            panelControl.TabIndex = 3;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 24;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 13F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 13F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 13F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 2F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 13F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 336F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 13F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 2F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 13F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 13F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 2F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 13F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Controls.Add(chkRawTest, 23, 1);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel11, 10, 0);
            tableLayoutPanel2.Controls.Add(cmbTouchType, 2, 1);
            tableLayoutPanel2.Controls.Add(chkSaveFrame, 4, 1);
            tableLayoutPanel2.Controls.Add(lblExit, 21, 2);
            tableLayoutPanel2.Controls.Add(lblFullScreen, 17, 2);
            tableLayoutPanel2.Controls.Add(lblZoomIn, 16, 2);
            tableLayoutPanel2.Controls.Add(lblLoad, 15, 2);
            tableLayoutPanel2.Controls.Add(lblSave, 14, 2);
            tableLayoutPanel2.Controls.Add(lblSetting, 6, 2);
            tableLayoutPanel2.Controls.Add(lblDisplay, 5, 2);
            tableLayoutPanel2.Controls.Add(lblStartStop, 0, 2);
            tableLayoutPanel2.Controls.Add(panel3, 19, 0);
            tableLayoutPanel2.Controls.Add(panel2, 12, 0);
            tableLayoutPanel2.Controls.Add(btnExit, 21, 0);
            tableLayoutPanel2.Controls.Add(btnFullScreen, 17, 0);
            tableLayoutPanel2.Controls.Add(btnZoomIn, 16, 0);
            tableLayoutPanel2.Controls.Add(btnLoad, 15, 0);
            tableLayoutPanel2.Controls.Add(btnSave, 14, 0);
            tableLayoutPanel2.Controls.Add(btnSetting, 6, 0);
            tableLayoutPanel2.Controls.Add(btnDisplay, 5, 0);
            tableLayoutPanel2.Controls.Add(btnStartStop, 0, 0);
            tableLayoutPanel2.Controls.Add(cmbDataType, 2, 0);
            tableLayoutPanel2.Controls.Add(chkShowData, 4, 0);
            tableLayoutPanel2.Controls.Add(panel1, 8, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(1204, 86);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // chkRawTest
            // 
            chkRawTest.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkRawTest.AutoSize = true;
            chkRawTest.ForeColor = SystemColors.ControlLightLight;
            chkRawTest.Location = new Point(1259, 44);
            chkRawTest.Name = "chkRawTest";
            chkRawTest.Size = new Size(1, 19);
            chkRawTest.TabIndex = 35;
            chkRawTest.Text = "Raw Test";
            chkRawTest.UseVisualStyleBackColor = true;
            chkRawTest.CheckedChanged += cmbDataType_SelectedIndexChanged;
            // 
            // tableLayoutPanel11
            // 
            tableLayoutPanel11.ColumnCount = 6;
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
            tableLayoutPanel11.Controls.Add(lblSNR, 3, 2);
            tableLayoutPanel11.Controls.Add(lblFrameRate, 3, 0);
            tableLayoutPanel11.Controls.Add(lblFrames, 2, 0);
            tableLayoutPanel11.Controls.Add(btnRewind, 5, 1);
            tableLayoutPanel11.Controls.Add(btnNext, 4, 1);
            tableLayoutPanel11.Controls.Add(btnPrevious, 1, 1);
            tableLayoutPanel11.Controls.Add(btnPlayPause, 0, 1);
            tableLayoutPanel11.Controls.Add(progressBarFrames, 2, 1);
            tableLayoutPanel11.Dock = DockStyle.Fill;
            tableLayoutPanel11.Location = new Point(444, 0);
            tableLayoutPanel11.Margin = new Padding(0);
            tableLayoutPanel11.Name = "tableLayoutPanel11";
            tableLayoutPanel11.RowCount = 3;
            tableLayoutPanel2.SetRowSpan(tableLayoutPanel11, 3);
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.Size = new Size(336, 86);
            tableLayoutPanel11.TabIndex = 34;
            // 
            // lblSNR
            // 
            lblSNR.AutoSize = true;
            lblSNR.Dock = DockStyle.Bottom;
            lblSNR.ForeColor = SystemColors.ControlLightLight;
            lblSNR.Location = new Point(191, 71);
            lblSNR.Name = "lblSNR";
            lblSNR.Size = new Size(74, 15);
            lblSNR.TabIndex = 38;
            lblSNR.Text = "SNR：0";
            lblSNR.Visible = false;
            // 
            // lblFrameRate
            // 
            lblFrameRate.AutoSize = true;
            lblFrameRate.Dock = DockStyle.Bottom;
            lblFrameRate.ForeColor = SystemColors.ControlLightLight;
            lblFrameRate.Location = new Point(191, 17);
            lblFrameRate.Name = "lblFrameRate";
            lblFrameRate.Size = new Size(74, 15);
            lblFrameRate.TabIndex = 37;
            lblFrameRate.Text = "FPS：0";
            // 
            // lblFrames
            // 
            lblFrames.AutoSize = true;
            lblFrames.Dock = DockStyle.Bottom;
            lblFrames.ForeColor = SystemColors.ControlLightLight;
            lblFrames.Location = new Point(71, 17);
            lblFrames.Name = "lblFrames";
            lblFrames.Size = new Size(114, 15);
            lblFrames.TabIndex = 36;
            lblFrames.Text = "Framenum：0";
            // 
            // btnRewind
            // 
            btnRewind.BackgroundImage = Properties.Resources.rewind;
            btnRewind.BackgroundImageLayout = ImageLayout.Stretch;
            btnRewind.Dock = DockStyle.Fill;
            btnRewind.FlatStyle = FlatStyle.Flat;
            btnRewind.Location = new Point(305, 35);
            btnRewind.Name = "btnRewind";
            btnRewind.Size = new Size(28, 28);
            btnRewind.TabIndex = 35;
            btnRewind.UseVisualStyleBackColor = false;
            btnRewind.Click += btnRewind_Click;
            // 
            // btnNext
            // 
            btnNext.BackgroundImage = Properties.Resources.next;
            btnNext.BackgroundImageLayout = ImageLayout.Stretch;
            btnNext.Dock = DockStyle.Fill;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Location = new Point(271, 35);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(28, 28);
            btnNext.TabIndex = 34;
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.BackgroundImage = Properties.Resources.previous;
            btnPrevious.BackgroundImageLayout = ImageLayout.Stretch;
            btnPrevious.Dock = DockStyle.Fill;
            btnPrevious.FlatStyle = FlatStyle.Flat;
            btnPrevious.Location = new Point(37, 35);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(28, 28);
            btnPrevious.TabIndex = 33;
            btnPrevious.UseVisualStyleBackColor = false;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // btnPlayPause
            // 
            btnPlayPause.BackgroundImage = Properties.Resources.play;
            btnPlayPause.BackgroundImageLayout = ImageLayout.Stretch;
            btnPlayPause.Dock = DockStyle.Fill;
            btnPlayPause.FlatStyle = FlatStyle.Flat;
            btnPlayPause.Location = new Point(3, 35);
            btnPlayPause.Name = "btnPlayPause";
            btnPlayPause.Size = new Size(28, 28);
            btnPlayPause.TabIndex = 32;
            btnPlayPause.UseVisualStyleBackColor = false;
            btnPlayPause.Click += btnPlayPause_Click;
            // 
            // progressBarFrames
            // 
            tableLayoutPanel11.SetColumnSpan(progressBarFrames, 2);
            progressBarFrames.Dock = DockStyle.Fill;
            progressBarFrames.Location = new Point(71, 35);
            progressBarFrames.Name = "progressBarFrames";
            progressBarFrames.Size = new Size(194, 28);
            progressBarFrames.TabIndex = 31;
            progressBarFrames.MouseClick += progressBarFrames_MouseClick;
            // 
            // cmbTouchType
            // 
            cmbTouchType.FormattingEnabled = true;
            cmbTouchType.Items.AddRange(new object[] { "Touch", "Finger", "Gesture" });
            cmbTouchType.Location = new Point(86, 35);
            cmbTouchType.Name = "cmbTouchType";
            cmbTouchType.Size = new Size(77, 23);
            cmbTouchType.TabIndex = 33;
            cmbTouchType.SelectedIndexChanged += cmbDataType_SelectedIndexChanged;
            // 
            // chkSaveFrame
            // 
            chkSaveFrame.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkSaveFrame.AutoSize = true;
            chkSaveFrame.ForeColor = SystemColors.ControlLightLight;
            chkSaveFrame.Location = new Point(189, 44);
            chkSaveFrame.Name = "chkSaveFrame";
            chkSaveFrame.Size = new Size(83, 19);
            chkSaveFrame.TabIndex = 31;
            chkSaveFrame.Text = "Record(R)";
            chkSaveFrame.UseVisualStyleBackColor = true;
            chkSaveFrame.CheckedChanged += chkSaveFrame_CheckedChanged;
            // 
            // lblExit
            // 
            lblExit.Anchor = AnchorStyles.Top;
            lblExit.AutoSize = true;
            lblExit.ForeColor = SystemColors.ControlLightLight;
            lblExit.Location = new Point(1137, 66);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size(27, 15);
            lblExit.TabIndex = 29;
            lblExit.Text = "Exit";
            lblExit.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblFullScreen
            // 
            lblFullScreen.Anchor = AnchorStyles.Top;
            lblFullScreen.AutoSize = true;
            lblFullScreen.Font = new Font("Microsoft JhengHei UI", 9F);
            lblFullScreen.ForeColor = SystemColors.ControlLightLight;
            lblFullScreen.Location = new Point(1021, 66);
            lblFullScreen.Name = "lblFullScreen";
            lblFullScreen.Size = new Size(64, 15);
            lblFullScreen.TabIndex = 28;
            lblFullScreen.Text = "FullScreen";
            lblFullScreen.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblZoomIn
            // 
            lblZoomIn.Anchor = AnchorStyles.Top;
            lblZoomIn.AutoSize = true;
            lblZoomIn.ForeColor = SystemColors.ControlLightLight;
            lblZoomIn.Location = new Point(962, 66);
            lblZoomIn.Name = "lblZoomIn";
            lblZoomIn.Size = new Size(41, 15);
            lblZoomIn.TabIndex = 27;
            lblZoomIn.Text = "Zoom";
            lblZoomIn.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblLoad
            // 
            lblLoad.Anchor = AnchorStyles.Top;
            lblLoad.AutoSize = true;
            lblLoad.ForeColor = SystemColors.ControlLightLight;
            lblLoad.Location = new Point(893, 66);
            lblLoad.Name = "lblLoad";
            lblLoad.Size = new Size(39, 15);
            lblLoad.TabIndex = 26;
            lblLoad.Text = "Open";
            lblLoad.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblSave
            // 
            lblSave.Anchor = AnchorStyles.Top;
            lblSave.AutoSize = true;
            lblSave.ForeColor = SystemColors.ControlLightLight;
            lblSave.Location = new Point(826, 66);
            lblSave.Name = "lblSave";
            lblSave.Size = new Size(34, 15);
            lblSave.TabIndex = 25;
            lblSave.Text = "Save";
            lblSave.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblSetting
            // 
            lblSetting.Anchor = AnchorStyles.Top;
            lblSetting.AutoSize = true;
            lblSetting.ForeColor = SystemColors.ControlLightLight;
            lblSetting.Location = new Point(357, 66);
            lblSetting.Name = "lblSetting";
            lblSetting.Size = new Size(47, 15);
            lblSetting.TabIndex = 24;
            lblSetting.Text = "Setting";
            lblSetting.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblDisplay
            // 
            lblDisplay.Anchor = AnchorStyles.Top;
            lblDisplay.AutoSize = true;
            lblDisplay.ForeColor = SystemColors.ControlLightLight;
            lblDisplay.Location = new Point(280, 66);
            lblDisplay.Name = "lblDisplay";
            lblDisplay.Size = new Size(61, 20);
            lblDisplay.TabIndex = 23;
            lblDisplay.Text = "Display(D)";
            lblDisplay.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblStartStop
            // 
            lblStartStop.Anchor = AnchorStyles.Top;
            lblStartStop.AutoSize = true;
            lblStartStop.ForeColor = SystemColors.ControlLightLight;
            lblStartStop.Location = new Point(11, 66);
            lblStartStop.Name = "lblStartStop";
            lblStartStop.Size = new Size(48, 15);
            lblStartStop.TabIndex = 22;
            lblStartStop.Text = "Start(S)";
            lblStartStop.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(1101, 0);
            panel3.Margin = new Padding(0);
            panel3.Name = "panel3";
            tableLayoutPanel2.SetRowSpan(panel3, 3);
            panel3.Size = new Size(2, 86);
            panel3.TabIndex = 20;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(793, 0);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            tableLayoutPanel2.SetRowSpan(panel2, 3);
            panel2.Size = new Size(2, 86);
            panel2.TabIndex = 19;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.None;
            btnExit.BackgroundImage = Properties.Resources.exit;
            btnExit.BackgroundImageLayout = ImageLayout.Stretch;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Location = new Point(1121, 3);
            btnExit.Name = "btnExit";
            tableLayoutPanel2.SetRowSpan(btnExit, 2);
            btnExit.Size = new Size(60, 59);
            btnExit.TabIndex = 10;
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnFullScreen
            // 
            btnFullScreen.Anchor = AnchorStyles.None;
            btnFullScreen.BackgroundImage = Properties.Resources.fullscreen;
            btnFullScreen.BackgroundImageLayout = ImageLayout.Stretch;
            btnFullScreen.FlatStyle = FlatStyle.Flat;
            btnFullScreen.Location = new Point(1023, 3);
            btnFullScreen.Name = "btnFullScreen";
            tableLayoutPanel2.SetRowSpan(btnFullScreen, 2);
            btnFullScreen.Size = new Size(60, 59);
            btnFullScreen.TabIndex = 9;
            btnFullScreen.UseVisualStyleBackColor = false;
            btnFullScreen.Click += btnFullScreen_Click;
            // 
            // btnZoomIn
            // 
            btnZoomIn.Anchor = AnchorStyles.None;
            btnZoomIn.BackgroundImage = Properties.Resources.zoom_in;
            btnZoomIn.BackgroundImageLayout = ImageLayout.Stretch;
            btnZoomIn.FlatStyle = FlatStyle.Flat;
            btnZoomIn.Location = new Point(953, 3);
            btnZoomIn.Name = "btnZoomIn";
            tableLayoutPanel2.SetRowSpan(btnZoomIn, 2);
            btnZoomIn.Size = new Size(60, 59);
            btnZoomIn.TabIndex = 8;
            btnZoomIn.UseVisualStyleBackColor = false;
            // 
            // btnLoad
            // 
            btnLoad.Anchor = AnchorStyles.None;
            btnLoad.BackgroundImage = Properties.Resources.folder_open;
            btnLoad.BackgroundImageLayout = ImageLayout.Stretch;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Location = new Point(883, 3);
            btnLoad.Name = "btnLoad";
            tableLayoutPanel2.SetRowSpan(btnLoad, 2);
            btnLoad.Size = new Size(60, 59);
            btnLoad.TabIndex = 7;
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.None;
            btnSave.BackgroundImage = Properties.Resources.save;
            btnSave.BackgroundImageLayout = ImageLayout.Stretch;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(813, 3);
            btnSave.Name = "btnSave";
            tableLayoutPanel2.SetRowSpan(btnSave, 2);
            btnSave.Size = new Size(60, 59);
            btnSave.TabIndex = 6;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnSetting
            // 
            btnSetting.Anchor = AnchorStyles.None;
            btnSetting.BackgroundImage = Properties.Resources.settings;
            btnSetting.BackgroundImageLayout = ImageLayout.Stretch;
            btnSetting.FlatStyle = FlatStyle.Flat;
            btnSetting.Location = new Point(351, 3);
            btnSetting.Name = "btnSetting";
            tableLayoutPanel2.SetRowSpan(btnSetting, 2);
            btnSetting.Size = new Size(60, 59);
            btnSetting.TabIndex = 5;
            btnSetting.UseVisualStyleBackColor = false;
            btnSetting.Click += btnSetting_Click;
            // 
            // btnDisplay
            // 
            btnDisplay.Anchor = AnchorStyles.None;
            btnDisplay.BackgroundImage = Properties.Resources.display;
            btnDisplay.BackgroundImageLayout = ImageLayout.Stretch;
            btnDisplay.FlatStyle = FlatStyle.Flat;
            btnDisplay.Location = new Point(281, 3);
            btnDisplay.Name = "btnDisplay";
            tableLayoutPanel2.SetRowSpan(btnDisplay, 2);
            btnDisplay.Size = new Size(60, 59);
            btnDisplay.TabIndex = 4;
            btnDisplay.UseVisualStyleBackColor = false;
            btnDisplay.Click += btnDisplay_Click;
            // 
            // btnStartStop
            // 
            btnStartStop.Anchor = AnchorStyles.None;
            btnStartStop.BackgroundImage = Properties.Resources.start;
            btnStartStop.BackgroundImageLayout = ImageLayout.Stretch;
            btnStartStop.FlatStyle = FlatStyle.Flat;
            btnStartStop.Location = new Point(5, 3);
            btnStartStop.Name = "btnStartStop";
            tableLayoutPanel2.SetRowSpan(btnStartStop, 2);
            btnStartStop.Size = new Size(60, 59);
            btnStartStop.TabIndex = 1;
            btnStartStop.UseVisualStyleBackColor = false;
            btnStartStop.Click += btnStartStop_Click;
            // 
            // cmbDataType
            // 
            cmbDataType.FormattingEnabled = true;
            cmbDataType.Items.AddRange(new object[] { "Rawdata", "DVData", "Baseline", "Noise", "ADC", "Avg" });
            cmbDataType.Location = new Point(86, 3);
            cmbDataType.Name = "cmbDataType";
            cmbDataType.Size = new Size(77, 23);
            cmbDataType.TabIndex = 2;
            cmbDataType.SelectedIndexChanged += cmbDataType_SelectedIndexChanged;
            // 
            // chkShowData
            // 
            chkShowData.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkShowData.AutoSize = true;
            chkShowData.ForeColor = SystemColors.ControlLightLight;
            chkShowData.Location = new Point(189, 10);
            chkShowData.Name = "chkShowData";
            chkShowData.Size = new Size(84, 19);
            chkShowData.TabIndex = 3;
            chkShowData.Text = "ShowData";
            chkShowData.UseVisualStyleBackColor = true;
            chkShowData.CheckedChanged += chkShowData_CheckedChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(429, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            tableLayoutPanel2.SetRowSpan(panel1, 3);
            panel1.Size = new Size(2, 86);
            panel1.TabIndex = 18;
            // 
            // panelMessage
            // 
            panelMessage.BackColor = Color.FromArgb(64, 64, 64);
            panelMessage.Controls.Add(tableLayoutPanel4);
            panelMessage.Dock = DockStyle.Fill;
            panelMessage.Location = new Point(3, 500);
            panelMessage.Name = "panelMessage";
            panelMessage.Size = new Size(1204, 24);
            panelMessage.TabIndex = 4;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 860F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Controls.Add(lblMessage, 0, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(0, 0);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            tableLayoutPanel4.Size = new Size(1204, 24);
            tableLayoutPanel4.TabIndex = 3;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Dock = DockStyle.Fill;
            lblMessage.ForeColor = SystemColors.ControlLightLight;
            lblMessage.Location = new Point(3, 0);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(854, 24);
            lblMessage.TabIndex = 0;
            lblMessage.Text = "Device is disconnected";
            lblMessage.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tableLayoutPanel6);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1216, 533);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Trace Test";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 1;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel6.Controls.Add(panelControl_Trace, 0, 0);
            tableLayoutPanel6.Controls.Add(panelMessage_Trace, 0, 2);
            tableLayoutPanel6.Controls.Add(tableLayoutPanel9, 0, 1);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(3, 3);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 3;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel6.Size = new Size(1210, 527);
            tableLayoutPanel6.TabIndex = 0;
            // 
            // panelControl_Trace
            // 
            panelControl_Trace.BackColor = Color.FromArgb(64, 64, 64);
            panelControl_Trace.Controls.Add(tableLayoutPanel7);
            panelControl_Trace.Dock = DockStyle.Fill;
            panelControl_Trace.Location = new Point(3, 3);
            panelControl_Trace.Name = "panelControl_Trace";
            panelControl_Trace.Size = new Size(1204, 86);
            panelControl_Trace.TabIndex = 0;
            // 
            // tableLayoutPanel7
            // 
            tableLayoutPanel7.ColumnCount = 14;
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 336F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel7.Controls.Add(label6, 3, 2);
            tableLayoutPanel7.Controls.Add(button1, 3, 0);
            tableLayoutPanel7.Controls.Add(cmbTraceStyle, 5, 1);
            tableLayoutPanel7.Controls.Add(txtYMinorOffset, 8, 1);
            tableLayoutPanel7.Controls.Add(txtXMinorOffset, 8, 0);
            tableLayoutPanel7.Controls.Add(label1, 1, 2);
            tableLayoutPanel7.Controls.Add(btnTraceSetting, 1, 0);
            tableLayoutPanel7.Controls.Add(label3, 2, 2);
            tableLayoutPanel7.Controls.Add(lblClear, 0, 2);
            tableLayoutPanel7.Controls.Add(button3, 2, 0);
            tableLayoutPanel7.Controls.Add(button2, 0, 0);
            tableLayoutPanel7.Controls.Add(label12, 7, 2);
            tableLayoutPanel7.Controls.Add(label10, 6, 0);
            tableLayoutPanel7.Controls.Add(label11, 6, 1);
            tableLayoutPanel7.Controls.Add(txtXMajorOffset, 7, 0);
            tableLayoutPanel7.Controls.Add(txtYMajorOffset, 7, 1);
            tableLayoutPanel7.Controls.Add(label9, 8, 2);
            tableLayoutPanel7.Controls.Add(txtYLimit, 12, 1);
            tableLayoutPanel7.Controls.Add(txtXLimit, 12, 0);
            tableLayoutPanel7.Controls.Add(label8, 12, 2);
            tableLayoutPanel7.Controls.Add(checkBox1, 5, 0);
            tableLayoutPanel7.Dock = DockStyle.Fill;
            tableLayoutPanel7.Location = new Point(0, 0);
            tableLayoutPanel7.Name = "tableLayoutPanel7";
            tableLayoutPanel7.RowCount = 3;
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel7.Size = new Size(1204, 86);
            tableLayoutPanel7.TabIndex = 0;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(214, 66);
            label6.Name = "label6";
            label6.Size = new Size(62, 15);
            label6.TabIndex = 44;
            label6.Text = "BackDrop";
            label6.TextAlign = ContentAlignment.TopCenter;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.BackgroundImage = Properties.Resources.folder_open;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(215, 3);
            button1.Name = "button1";
            tableLayoutPanel7.SetRowSpan(button1, 2);
            button1.Size = new Size(60, 59);
            button1.TabIndex = 42;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // cmbTraceStyle
            // 
            cmbTraceStyle.FormattingEnabled = true;
            cmbTraceStyle.Items.AddRange(new object[] { "Point", "Line" });
            cmbTraceStyle.Location = new Point(303, 35);
            cmbTraceStyle.Name = "cmbTraceStyle";
            cmbTraceStyle.Size = new Size(74, 23);
            cmbTraceStyle.TabIndex = 41;
            // 
            // txtYMinorOffset
            // 
            txtYMinorOffset.Location = new Point(483, 35);
            txtYMinorOffset.Name = "txtYMinorOffset";
            txtYMinorOffset.Size = new Size(56, 23);
            txtYMinorOffset.TabIndex = 40;
            // 
            // txtXMinorOffset
            // 
            txtXMinorOffset.Location = new Point(483, 3);
            txtXMinorOffset.Name = "txtXMinorOffset";
            txtXMinorOffset.Size = new Size(56, 23);
            txtXMinorOffset.TabIndex = 39;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(79, 66);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 26;
            label1.Text = "Settings";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnTraceSetting
            // 
            btnTraceSetting.Anchor = AnchorStyles.None;
            btnTraceSetting.BackgroundImage = Properties.Resources.settings;
            btnTraceSetting.BackgroundImageLayout = ImageLayout.Stretch;
            btnTraceSetting.FlatStyle = FlatStyle.Flat;
            btnTraceSetting.Location = new Point(75, 3);
            btnTraceSetting.Name = "btnTraceSetting";
            tableLayoutPanel7.SetRowSpan(btnTraceSetting, 2);
            btnTraceSetting.Size = new Size(60, 59);
            btnTraceSetting.TabIndex = 25;
            btnTraceSetting.UseVisualStyleBackColor = false;
            btnTraceSetting.Click += btnSetting_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(143, 66);
            label3.Name = "label3";
            label3.Size = new Size(64, 15);
            label3.TabIndex = 23;
            label3.Text = "FullScreen";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblClear
            // 
            lblClear.Anchor = AnchorStyles.Top;
            lblClear.AutoSize = true;
            lblClear.ForeColor = SystemColors.ControlLightLight;
            lblClear.Location = new Point(17, 66);
            lblClear.Name = "lblClear";
            lblClear.Size = new Size(36, 15);
            lblClear.TabIndex = 22;
            lblClear.Text = "Clear";
            lblClear.TextAlign = ContentAlignment.TopCenter;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.None;
            button3.BackgroundImage = Properties.Resources.fullscreen;
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Location = new Point(145, 3);
            button3.Name = "button3";
            tableLayoutPanel7.SetRowSpan(button3, 2);
            button3.Size = new Size(60, 59);
            button3.TabIndex = 4;
            button3.UseVisualStyleBackColor = false;
            button3.Click += btnFullScreen_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.None;
            button2.BackgroundImage = Properties.Resources.cleaning;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(5, 3);
            button2.Name = "button2";
            tableLayoutPanel7.SetRowSpan(button2, 2);
            button2.Size = new Size(60, 59);
            button2.TabIndex = 3;
            button2.UseVisualStyleBackColor = false;
            button2.Click += btnClear_Click;
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.None;
            label12.AutoSize = true;
            label12.ForeColor = SystemColors.ControlLightLight;
            label12.Location = new Point(428, 68);
            label12.Name = "label12";
            label12.Size = new Size(41, 15);
            label12.TabIndex = 38;
            label12.Text = "Major";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Right;
            label10.AutoSize = true;
            label10.ForeColor = SystemColors.ControlLightLight;
            label10.Location = new Point(400, 8);
            label10.Name = "label10";
            label10.Size = new Size(15, 15);
            label10.TabIndex = 36;
            label10.Text = "X";
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Right;
            label11.AutoSize = true;
            label11.ForeColor = SystemColors.ControlLightLight;
            label11.Location = new Point(401, 41);
            label11.Name = "label11";
            label11.Size = new Size(14, 15);
            label11.TabIndex = 37;
            label11.Text = "Y";
            // 
            // txtXMajorOffset
            // 
            txtXMajorOffset.Location = new Point(421, 3);
            txtXMajorOffset.Name = "txtXMajorOffset";
            txtXMajorOffset.Size = new Size(56, 23);
            txtXMajorOffset.TabIndex = 27;
            // 
            // txtYMajorOffset
            // 
            txtYMajorOffset.Location = new Point(421, 35);
            txtYMajorOffset.Name = "txtYMajorOffset";
            txtYMajorOffset.Size = new Size(56, 23);
            txtYMajorOffset.TabIndex = 28;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.None;
            label9.AutoSize = true;
            label9.ForeColor = SystemColors.ControlLightLight;
            label9.Location = new Point(490, 68);
            label9.Name = "label9";
            label9.Size = new Size(41, 15);
            label9.TabIndex = 35;
            label9.Text = "Minor";
            // 
            // txtYLimit
            // 
            txtYLimit.Enabled = false;
            txtYLimit.Location = new Point(937, 35);
            txtYLimit.Name = "txtYLimit";
            txtYLimit.Size = new Size(56, 23);
            txtYLimit.TabIndex = 30;
            txtYLimit.Text = "1968";
            // 
            // txtXLimit
            // 
            txtXLimit.Enabled = false;
            txtXLimit.Location = new Point(937, 3);
            txtXLimit.Name = "txtXLimit";
            txtXLimit.Size = new Size(56, 23);
            txtXLimit.TabIndex = 29;
            txtXLimit.Text = "3408";
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.None;
            label8.AutoSize = true;
            label8.ForeColor = SystemColors.ControlLightLight;
            label8.Location = new Point(948, 68);
            label8.Name = "label8";
            label8.Size = new Size(34, 15);
            label8.TabIndex = 34;
            label8.Text = "Limit";
            // 
            // checkBox1
            // 
            checkBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            checkBox1.AutoSize = true;
            checkBox1.ForeColor = SystemColors.ControlLightLight;
            checkBox1.Location = new Point(303, 10);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(84, 19);
            checkBox1.TabIndex = 45;
            checkBox1.Text = "SaveFrame";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += chkSaveFrame_Click;
            // 
            // panelMessage_Trace
            // 
            panelMessage_Trace.BackColor = Color.FromArgb(64, 64, 64);
            panelMessage_Trace.Controls.Add(tableLayoutPanel8);
            panelMessage_Trace.Dock = DockStyle.Fill;
            panelMessage_Trace.Location = new Point(3, 500);
            panelMessage_Trace.Name = "panelMessage_Trace";
            panelMessage_Trace.Size = new Size(1204, 24);
            panelMessage_Trace.TabIndex = 2;
            // 
            // tableLayoutPanel8
            // 
            tableLayoutPanel8.ColumnCount = 1;
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel8.Controls.Add(lblTraceMessage, 0, 0);
            tableLayoutPanel8.Dock = DockStyle.Fill;
            tableLayoutPanel8.Location = new Point(0, 0);
            tableLayoutPanel8.Name = "tableLayoutPanel8";
            tableLayoutPanel8.RowCount = 1;
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            tableLayoutPanel8.Size = new Size(1204, 24);
            tableLayoutPanel8.TabIndex = 0;
            // 
            // lblTraceMessage
            // 
            lblTraceMessage.AutoSize = true;
            lblTraceMessage.Dock = DockStyle.Fill;
            lblTraceMessage.ForeColor = SystemColors.ControlLightLight;
            lblTraceMessage.Location = new Point(3, 0);
            lblTraceMessage.Name = "lblTraceMessage";
            lblTraceMessage.Size = new Size(1198, 24);
            lblTraceMessage.TabIndex = 0;
            lblTraceMessage.Text = "Device is disconnected";
            lblTraceMessage.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel9
            // 
            tableLayoutPanel9.ColumnCount = 2;
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel9.Controls.Add(panelTrace, 0, 0);
            tableLayoutPanel9.Controls.Add(panel4, 1, 0);
            tableLayoutPanel9.Dock = DockStyle.Fill;
            tableLayoutPanel9.Location = new Point(3, 95);
            tableLayoutPanel9.Name = "tableLayoutPanel9";
            tableLayoutPanel9.RowCount = 1;
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel9.Size = new Size(1204, 399);
            tableLayoutPanel9.TabIndex = 3;
            // 
            // panelTrace
            // 
            panelTrace.Dock = DockStyle.Fill;
            panelTrace.Location = new Point(3, 3);
            panelTrace.Name = "panelTrace";
            panelTrace.Size = new Size(998, 393);
            panelTrace.TabIndex = 0;
            panelTrace.Paint += panelTrace_Paint;
            panelTrace.Resize += panelTrace_Resize;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(64, 64, 64);
            panel4.Controls.Add(tableLayoutPanel10);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(1007, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(194, 393);
            panel4.TabIndex = 1;
            // 
            // tableLayoutPanel10
            // 
            tableLayoutPanel10.ColumnCount = 1;
            tableLayoutPanel10.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel10.Controls.Add(label4, 0, 0);
            tableLayoutPanel10.Controls.Add(listBoxCoordinates, 0, 1);
            tableLayoutPanel10.Dock = DockStyle.Fill;
            tableLayoutPanel10.Location = new Point(0, 0);
            tableLayoutPanel10.Name = "tableLayoutPanel10";
            tableLayoutPanel10.RowCount = 3;
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Absolute, 180F));
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel10.Size = new Size(194, 393);
            tableLayoutPanel10.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Microsoft JhengHei UI", 14F);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(3, 0);
            label4.Name = "label4";
            label4.Size = new Size(188, 30);
            label4.TabIndex = 24;
            label4.Text = "Coordinates";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // listBoxCoordinates
            // 
            listBoxCoordinates.Dock = DockStyle.Fill;
            listBoxCoordinates.FormattingEnabled = true;
            listBoxCoordinates.ItemHeight = 15;
            listBoxCoordinates.Location = new Point(3, 33);
            listBoxCoordinates.Name = "listBoxCoordinates";
            listBoxCoordinates.Size = new Size(188, 174);
            listBoxCoordinates.TabIndex = 1;
            // 
            // tmrPlayFrames
            // 
            tmrPlayFrames.Tick += tmrPlayFrames_Tick;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(formsPlot1);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1216, 533);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "tabPage3";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // formsPlot1
            // 
            formsPlot1.DisplayScale = 1F;
            formsPlot1.Dock = DockStyle.Fill;
            formsPlot1.Location = new Point(3, 3);
            formsPlot1.Name = "formsPlot1";
            formsPlot1.Size = new Size(1210, 527);
            formsPlot1.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1224, 561);
            Controls.Add(tabControl1);
            Name = "MainForm";
            Text = "TRPIntegriCheck";
            WindowState = FormWindowState.Maximized;
            FormClosed += MainForm_FormClosed;
            KeyDown += MainForm_KeyDown;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            panelInfo.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            panelControl.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel11.ResumeLayout(false);
            tableLayoutPanel11.PerformLayout();
            panelMessage.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            tabPage2.ResumeLayout(false);
            tableLayoutPanel6.ResumeLayout(false);
            panelControl_Trace.ResumeLayout(false);
            tableLayoutPanel7.ResumeLayout(false);
            tableLayoutPanel7.PerformLayout();
            panelMessage_Trace.ResumeLayout(false);
            tableLayoutPanel8.ResumeLayout(false);
            tableLayoutPanel8.PerformLayout();
            tableLayoutPanel9.ResumeLayout(false);
            panel4.ResumeLayout(false);
            tableLayoutPanel10.ResumeLayout(false);
            tableLayoutPanel10.PerformLayout();
            tabPage3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel3;
        private TabPage tabPage2;
        private Panel panelControl;
        private Panel panelInfo;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panelMessage;
        private TableLayoutPanel tableLayoutPanel5;
        private TableLayoutPanel tableLayoutPanel6;
        private TableLayoutPanel tableLayoutPanel4;
        private Button btnStartStop;
        private ComboBox cmbDataType;
        private CheckBox chkShowData;
        private Button btnSetting;
        private Button btnDisplay;
        private Button btnExit;
        private Button btnFullScreen;
        private Button btnZoomIn;
        private Button btnLoad;
        private Button btnSave;
        private Panel panel1;
        private Panel panel3;
        private Panel panel2;
        private Label lblMessage;
        private System.Windows.Forms.Timer tmrPlayFrames;
        private Panel panelControl_Trace;
        private TableLayoutPanel tableLayoutPanel7;
        private Panel panelMessage_Trace;
        private Button button3;
        private Button button2;
        private TableLayoutPanel tableLayoutPanel8;
        private Label lblTraceMessage;
        private Label lblExit;
        private Label lblFullScreen;
        private Label lblZoomIn;
        private Label lblLoad;
        private Label lblSave;
        private Label lblSetting;
        private Label lblDisplay;
        private Label lblStartStop;
        private Label label3;
        private Label lblClear;
        private TableLayoutPanel tableLayoutPanel9;
        private BufferedPanel panelTrace;
        private Label label1;
        private Button btnTraceSetting;
        private Panel panel4;
        private TableLayoutPanel tableLayoutPanel10;
        private Label label4;
        private ListBox listBoxCoordinates;
        private CheckBox chkSaveFrame;
        private TextBox txtXMajorOffset;
        private TextBox txtYMajorOffset;
        private TextBox txtXLimit;
        private TextBox txtYLimit;
        private Label label8;
        private Label label9;
        private Label label11;
        private Label label10;
        private Label label12;
        private TextBox txtYMinorOffset;
        private TextBox txtXMinorOffset;
        private ComboBox cmbTraceStyle;
        private ListBox listBoxInfo;
        private Button button1;
        private Label label6;
        private ComboBox cmbTouchType;
        private CheckBox checkBox1;
        private TableLayoutPanel tableLayoutPanel11;
        private Label lblSNR;
        private Label lblFrameRate;
        private Label lblFrames;
        private Button btnRewind;
        private Button btnNext;
        private Button btnPrevious;
        private Button btnPlayPause;
        private ProgressBar progressBarFrames;
        private CheckBox chkRawTest;
        private BufferedPanel panelData;
        private TabPage tabPage3;
        private ScottPlot.WinForms.FormsPlot formsPlot1;
    }
}
