namespace AK400_Digital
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
            statusBar = new Label();
            label_cpuUsage = new Label();
            label_cpuTemp = new Label();
            label_cpuPower = new Label();
            groupBox1 = new GroupBox();
            displayCpuTemp = new CheckBox();
            displayCpuUsage = new CheckBox();
            displayCpuPower = new CheckBox();
            groupBox2 = new GroupBox();
            label_deviceStatus = new Label();
            chkAuto = new CheckBox();
            label_deviceInfo = new Label();
            label2 = new Label();
            groupBox3 = new GroupBox();
            notifyIcon1 = new NotifyIcon(components);
            contextMenuStrip1 = new ContextMenuStrip(components);
            toolStripMenuAutoStart = new ToolStripMenuItem();
            toolStripMenuIShow = new ToolStripMenuItem();
            toolStripMenuIExit = new ToolStripMenuItem();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // statusBar
            // 
            statusBar.AutoSize = true;
            statusBar.Location = new Point(27, 943);
            statusBar.Margin = new Padding(7, 0, 7, 0);
            statusBar.Name = "statusBar";
            statusBar.Size = new Size(311, 41);
            statusBar.TabIndex = 0;
            statusBar.Text = "Status: Not connected";
            // 
            // label_cpuUsage
            // 
            label_cpuUsage.AutoSize = true;
            label_cpuUsage.Location = new Point(15, 87);
            label_cpuUsage.Margin = new Padding(7, 0, 7, 0);
            label_cpuUsage.Name = "label_cpuUsage";
            label_cpuUsage.Size = new Size(253, 41);
            label_cpuUsage.TabIndex = 2;
            label_cpuUsage.Text = "CPU Usage: ??? %";
            // 
            // label_cpuTemp
            // 
            label_cpuTemp.AutoSize = true;
            label_cpuTemp.Location = new Point(15, 159);
            label_cpuTemp.Margin = new Padding(7, 0, 7, 0);
            label_cpuTemp.Name = "label_cpuTemp";
            label_cpuTemp.Size = new Size(248, 41);
            label_cpuTemp.TabIndex = 3;
            label_cpuTemp.Text = "CPU Temp: ??? °C";
            // 
            // label_cpuPower
            // 
            label_cpuPower.AutoSize = true;
            label_cpuPower.Location = new Point(337, 159);
            label_cpuPower.Name = "label_cpuPower";
            label_cpuPower.Size = new Size(255, 41);
            label_cpuPower.TabIndex = 3;
            label_cpuPower.Text = "CPU Power: ??? W";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ControlLightLight;
            groupBox1.Controls.Add(label_cpuTemp);
            groupBox1.Controls.Add(label_cpuUsage);
            groupBox1.Controls.Add(label_cpuPower);
            groupBox1.Location = new Point(29, 33);
            groupBox1.Margin = new Padding(7, 8, 7, 8);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(7, 8, 7, 8);
            groupBox1.Size = new Size(830, 246);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "System Info";
            // 
            // displayCpuTemp
            // 
            displayCpuTemp.Location = new Point(374, 191);
            displayCpuTemp.Margin = new Padding(7, 8, 7, 8);
            displayCpuTemp.Name = "displayCpuTemp";
            displayCpuTemp.Size = new Size(325, 82);
            displayCpuTemp.TabIndex = 6;
            displayCpuTemp.Text = "Display CPU Temp";
            displayCpuTemp.UseVisualStyleBackColor = true;
            displayCpuTemp.Click += displayCpuTemp_CheckedChanged;
            // 
            // displayCpuUsage
            // 
            displayCpuUsage.Location = new Point(14, 191);
            displayCpuUsage.Margin = new Padding(7, 8, 7, 8);
            displayCpuUsage.Name = "displayCpuUsage";
            displayCpuUsage.Size = new Size(309, 82);
            displayCpuUsage.TabIndex = 5;
            displayCpuUsage.Text = "Display CPU Usage";
            displayCpuUsage.UseVisualStyleBackColor = true;
            displayCpuUsage.Click += displayCpuUsage_CheckedChanged;
            // 
            // displayCpuPower
            // 
            displayCpuPower.AutoSize = true;
            displayCpuPower.Location = new Point(374, 138);
            displayCpuPower.Name = "displayCpuPower";
            displayCpuPower.Size = new Size(307, 45);
            displayCpuPower.TabIndex = 7;
            displayCpuPower.Text = "Display CPU Power";
            displayCpuPower.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.ControlLightLight;
            groupBox2.Controls.Add(label_deviceStatus);
            groupBox2.Controls.Add(displayCpuTemp);
            groupBox2.Controls.Add(chkAuto);
            groupBox2.Controls.Add(displayCpuUsage);
            groupBox2.Controls.Add(displayCpuPower);
            groupBox2.Location = new Point(29, 295);
            groupBox2.Margin = new Padding(7, 8, 7, 8);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(7, 8, 7, 8);
            groupBox2.Size = new Size(830, 303);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Settings";
            // 
            // label_deviceStatus
            // 
            label_deviceStatus.AutoSize = true;
            label_deviceStatus.Location = new Point(14, 70);
            label_deviceStatus.Margin = new Padding(7, 0, 7, 0);
            label_deviceStatus.Name = "label_deviceStatus";
            label_deviceStatus.Size = new Size(295, 41);
            label_deviceStatus.TabIndex = 7;
            label_deviceStatus.Text = "Showing on Display: ";
            // 
            // chkAuto
            // 
            chkAuto.Checked = true;
            chkAuto.CheckState = CheckState.Checked;
            chkAuto.Location = new Point(15, 119);
            chkAuto.Margin = new Padding(7, 8, 7, 8);
            chkAuto.Name = "chkAuto";
            chkAuto.Size = new Size(325, 82);
            chkAuto.TabIndex = 5;
            chkAuto.Text = "Auto Display ";
            chkAuto.UseVisualStyleBackColor = true;
            chkAuto.Click += chkAuto_Click;
            // 
            // label_deviceInfo
            // 
            label_deviceInfo.AutoSize = true;
            label_deviceInfo.Location = new Point(15, 79);
            label_deviceInfo.Margin = new Padding(7, 0, 7, 0);
            label_deviceInfo.Name = "label_deviceInfo";
            label_deviceInfo.Size = new Size(392, 41);
            label_deviceInfo.TabIndex = 9;
            label_deviceInfo.Text = "AK400 Digital isn't detected!";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(462, 943);
            label2.Margin = new Padding(7, 0, 7, 0);
            label2.Name = "label2";
            label2.Size = new Size(397, 41);
            label2.TabIndex = 6;
            label2.Text = "Developed by @bishalqx980";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.ControlLightLight;
            groupBox3.Controls.Add(pictureBox1);
            groupBox3.Controls.Add(label_deviceInfo);
            groupBox3.Location = new Point(29, 615);
            groupBox3.Margin = new Padding(7, 8, 7, 8);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(7, 8, 7, 8);
            groupBox3.Size = new Size(830, 320);
            groupBox3.TabIndex = 10;
            groupBox3.TabStop = false;
            groupBox3.Text = "Device Info";
            // 
            // notifyIcon1
            // 
            notifyIcon1.ContextMenuStrip = contextMenuStrip1;
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "! AK400 Digital ";
            notifyIcon1.Visible = true;
            notifyIcon1.MouseDoubleClick += notifyIcon1_MouseDoubleClick;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(40, 40);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuAutoStart, toolStripMenuIShow, toolStripMenuIExit });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(329, 148);
            // 
            // toolStripMenuAutoStart
            // 
            toolStripMenuAutoStart.Name = "toolStripMenuAutoStart";
            toolStripMenuAutoStart.Size = new Size(328, 48);
            toolStripMenuAutoStart.Text = "Enable Auto-Start";
            toolStripMenuAutoStart.Click += toolStripMenuAutoStart_Click;
            // 
            // toolStripMenuIShow
            // 
            toolStripMenuIShow.Name = "toolStripMenuIShow";
            toolStripMenuIShow.Size = new Size(328, 48);
            toolStripMenuIShow.Text = "Show";
            toolStripMenuIShow.Click += toolStripMenuShow_Click;
            // 
            // toolStripMenuIExit
            // 
            toolStripMenuIExit.Name = "toolStripMenuIExit";
            toolStripMenuIExit.Size = new Size(328, 48);
            toolStripMenuIExit.Text = "Exit";
            toolStripMenuIExit.Click += toolStripMenuExit_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.deepcool;
            pictureBox1.Location = new Point(523, 63);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(255, 223);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(892, 1009);
            Controls.Add(groupBox3);
            Controls.Add(label2);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(statusBar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(7, 8, 7, 8);
            MaximizeBox = false;
            Name = "Form1";
            Text = "AK400 Digital";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion

        private Label statusBar;
        private Label label_cpuUsage;
        private Label label_cpuTemp;
        private Label label_cpuPower;
        private GroupBox groupBox1;
        private CheckBox displayCpuTemp;
        private CheckBox displayCpuUsage;
        private CheckBox displayCpuPower;
        private GroupBox groupBox2;
        private Label label_deviceStatus;
        private Label label2;
        private Label label_deviceInfo;
        private GroupBox groupBox3;
        private NotifyIcon notifyIcon1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem toolStripMenuIShow;
        private ToolStripMenuItem toolStripMenuIExit;
        private ToolStripMenuItem toolStripMenuAutoStart;
        private CheckBox chkAuto;
        private PictureBox pictureBox1;
    }
}