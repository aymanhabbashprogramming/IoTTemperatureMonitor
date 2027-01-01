namespace TemperatureDashboard
{
    partial class Form2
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlControls = new System.Windows.Forms.Panel();
            this.lblSensorStatus = new System.Windows.Forms.Label();
            this.btnCloseAll = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.lblIntervalTitle = new System.Windows.Forms.Label();
            this.btnResume = new System.Windows.Forms.Button();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.btnPause = new System.Windows.Forms.Button();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblScaleMin = new System.Windows.Forms.Label();
            this.lblBarValue = new System.Windows.Forms.Label();
            this.lblScaleMax = new System.Windows.Forms.Label();
            this.pnlTrack = new System.Windows.Forms.Panel();
            this.pnlFill = new System.Windows.Forms.Panel();
            this.chartTemperature = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.lblConnectionTitle = new System.Windows.Forms.Label();
            this.lblConnection = new System.Windows.Forms.Label();
            this.lblMinTitle = new System.Windows.Forms.Label();
            this.lblMin = new System.Windows.Forms.Label();
            this.lblMaxTitle = new System.Windows.Forms.Label();
            this.lblMax = new System.Windows.Forms.Label();
            this.lblAvgTitle = new System.Windows.Forms.Label();
            this.lblAvg = new System.Windows.Forms.Label();
            this.lblCountTitle = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.pnlTrack.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTemperature)).BeginInit();
            this.pnlStats.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlControls
            // 
            this.pnlControls.BackColor = System.Drawing.Color.White;
            this.pnlControls.Controls.Add(this.lblSensorStatus);
            this.pnlControls.Controls.Add(this.btnCloseAll);
            this.pnlControls.Controls.Add(this.btnApply);
            this.pnlControls.Controls.Add(this.lblIntervalTitle);
            this.pnlControls.Controls.Add(this.btnResume);
            this.pnlControls.Controls.Add(this.numInterval);
            this.pnlControls.Controls.Add(this.btnPause);
            this.pnlControls.Location = new System.Drawing.Point(867, 12);
            this.pnlControls.Name = "pnlControls";
            this.pnlControls.Size = new System.Drawing.Size(222, 483);
            this.pnlControls.TabIndex = 5;
            // 
            // lblSensorStatus
            // 
            this.lblSensorStatus.AutoSize = true;
            this.lblSensorStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSensorStatus.Location = new System.Drawing.Point(13, 245);
            this.lblSensorStatus.Name = "lblSensorStatus";
            this.lblSensorStatus.Size = new System.Drawing.Size(136, 56);
            this.lblSensorStatus.TabIndex = 6;
            this.lblSensorStatus.Text = "Sensor status: \r\n--";
            // 
            // btnCloseAll
            // 
            this.btnCloseAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCloseAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(75)))), ((int)(((byte)(74)))));
            this.btnCloseAll.Location = new System.Drawing.Point(15, 426);
            this.btnCloseAll.Name = "btnCloseAll";
            this.btnCloseAll.Size = new System.Drawing.Size(194, 42);
            this.btnCloseAll.TabIndex = 5;
            this.btnCloseAll.Text = "Close all";
            this.btnCloseAll.UseVisualStyleBackColor = true;
            // 
            // btnApply
            // 
            this.btnApply.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApply.Location = new System.Drawing.Point(108, 56);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(94, 42);
            this.btnApply.TabIndex = 2;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = true;
            // 
            // lblIntervalTitle
            // 
            this.lblIntervalTitle.AutoSize = true;
            this.lblIntervalTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIntervalTitle.Location = new System.Drawing.Point(3, 11);
            this.lblIntervalTitle.Name = "lblIntervalTitle";
            this.lblIntervalTitle.Size = new System.Drawing.Size(174, 28);
            this.lblIntervalTitle.TabIndex = 0;
            this.lblIntervalTitle.Text = "Send interval (sec):";
            // 
            // btnResume
            // 
            this.btnResume.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResume.Location = new System.Drawing.Point(15, 169);
            this.btnResume.Name = "btnResume";
            this.btnResume.Size = new System.Drawing.Size(194, 42);
            this.btnResume.TabIndex = 4;
            this.btnResume.Text = "Resume";
            this.btnResume.UseVisualStyleBackColor = true;
            // 
            // numInterval
            // 
            this.numInterval.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numInterval.Location = new System.Drawing.Point(18, 64);
            this.numInterval.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.numInterval.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(70, 28);
            this.numInterval.TabIndex = 1;
            this.numInterval.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // btnPause
            // 
            this.btnPause.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPause.Location = new System.Drawing.Point(15, 121);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(194, 42);
            this.btnPause.TabIndex = 3;
            this.btnPause.Text = "Pause";
            this.btnPause.UseVisualStyleBackColor = true;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblScaleMin);
            this.pnlTop.Controls.Add(this.lblBarValue);
            this.pnlTop.Controls.Add(this.lblScaleMax);
            this.pnlTop.Controls.Add(this.pnlTrack);
            this.pnlTop.Location = new System.Drawing.Point(12, 12);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(836, 69);
            this.pnlTop.TabIndex = 2;
            // 
            // lblScaleMin
            // 
            this.lblScaleMin.AutoSize = true;
            this.lblScaleMin.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScaleMin.Location = new System.Drawing.Point(10, 43);
            this.lblScaleMin.Name = "lblScaleMin";
            this.lblScaleMin.Size = new System.Drawing.Size(17, 19);
            this.lblScaleMin.TabIndex = 1;
            this.lblScaleMin.Text = "0";
            // 
            // lblBarValue
            // 
            this.lblBarValue.AutoSize = true;
            this.lblBarValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBarValue.Location = new System.Drawing.Point(274, 43);
            this.lblBarValue.Name = "lblBarValue";
            this.lblBarValue.Size = new System.Drawing.Size(37, 20);
            this.lblBarValue.TabIndex = 2;
            this.lblBarValue.Text = "--.-°";
            // 
            // lblScaleMax
            // 
            this.lblScaleMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblScaleMax.AutoSize = true;
            this.lblScaleMax.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScaleMax.Location = new System.Drawing.Point(792, 43);
            this.lblScaleMax.Name = "lblScaleMax";
            this.lblScaleMax.Size = new System.Drawing.Size(25, 19);
            this.lblScaleMax.TabIndex = 3;
            this.lblScaleMax.Text = "40";
            // 
            // pnlTrack
            // 
            this.pnlTrack.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTrack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.pnlTrack.Controls.Add(this.pnlFill);
            this.pnlTrack.Location = new System.Drawing.Point(10, 16);
            this.pnlTrack.Name = "pnlTrack";
            this.pnlTrack.Size = new System.Drawing.Size(807, 23);
            this.pnlTrack.TabIndex = 0;
            // 
            // pnlFill
            // 
            this.pnlFill.BackColor = System.Drawing.Color.LimeGreen;
            this.pnlFill.Location = new System.Drawing.Point(0, 0);
            this.pnlFill.Name = "pnlFill";
            this.pnlFill.Size = new System.Drawing.Size(282, 23);
            this.pnlFill.TabIndex = 0;
            // 
            // chartTemperature
            // 
            chartArea1.Name = "ChartArea1";
            this.chartTemperature.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartTemperature.Legends.Add(legend1);
            this.chartTemperature.Location = new System.Drawing.Point(12, 104);
            this.chartTemperature.Name = "chartTemperature";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Temperature";
            this.chartTemperature.Series.Add(series1);
            this.chartTemperature.Size = new System.Drawing.Size(836, 300);
            this.chartTemperature.TabIndex = 3;
            this.chartTemperature.Text = "chart1";
            // 
            // pnlStats
            // 
            this.pnlStats.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pnlStats.Controls.Add(this.lblConnectionTitle);
            this.pnlStats.Controls.Add(this.lblConnection);
            this.pnlStats.Controls.Add(this.lblMinTitle);
            this.pnlStats.Controls.Add(this.lblMin);
            this.pnlStats.Controls.Add(this.lblMaxTitle);
            this.pnlStats.Controls.Add(this.lblMax);
            this.pnlStats.Controls.Add(this.lblAvgTitle);
            this.pnlStats.Controls.Add(this.lblAvg);
            this.pnlStats.Controls.Add(this.lblCountTitle);
            this.pnlStats.Controls.Add(this.lblCount);
            this.pnlStats.Location = new System.Drawing.Point(12, 414);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new System.Drawing.Size(836, 81);
            this.pnlStats.TabIndex = 4;
            // 
            // lblConnectionTitle
            // 
            this.lblConnectionTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConnectionTitle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblConnectionTitle.Location = new System.Drawing.Point(25, 6);
            this.lblConnectionTitle.Name = "lblConnectionTitle";
            this.lblConnectionTitle.Size = new System.Drawing.Size(136, 22);
            this.lblConnectionTitle.TabIndex = 0;
            this.lblConnectionTitle.Text = "Connection";
            this.lblConnectionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblConnection
            // 
            this.lblConnection.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConnection.Location = new System.Drawing.Point(9, 43);
            this.lblConnection.Name = "lblConnection";
            this.lblConnection.Size = new System.Drawing.Size(167, 28);
            this.lblConnection.TabIndex = 1;
            this.lblConnection.Text = "Connecting...";
            this.lblConnection.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMinTitle
            // 
            this.lblMinTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinTitle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblMinTitle.Location = new System.Drawing.Point(167, 6);
            this.lblMinTitle.Name = "lblMinTitle";
            this.lblMinTitle.Size = new System.Drawing.Size(167, 22);
            this.lblMinTitle.TabIndex = 2;
            this.lblMinTitle.Text = "Minimum";
            this.lblMinTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMin
            // 
            this.lblMin.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMin.Location = new System.Drawing.Point(167, 43);
            this.lblMin.Name = "lblMin";
            this.lblMin.Size = new System.Drawing.Size(167, 28);
            this.lblMin.TabIndex = 3;
            this.lblMin.Text = "--";
            this.lblMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMaxTitle
            // 
            this.lblMaxTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaxTitle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblMaxTitle.Location = new System.Drawing.Point(334, 6);
            this.lblMaxTitle.Name = "lblMaxTitle";
            this.lblMaxTitle.Size = new System.Drawing.Size(167, 22);
            this.lblMaxTitle.TabIndex = 4;
            this.lblMaxTitle.Text = "Maximum";
            this.lblMaxTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMax
            // 
            this.lblMax.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMax.Location = new System.Drawing.Point(334, 43);
            this.lblMax.Name = "lblMax";
            this.lblMax.Size = new System.Drawing.Size(167, 28);
            this.lblMax.TabIndex = 5;
            this.lblMax.Text = "--";
            this.lblMax.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAvgTitle
            // 
            this.lblAvgTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvgTitle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblAvgTitle.Location = new System.Drawing.Point(501, 6);
            this.lblAvgTitle.Name = "lblAvgTitle";
            this.lblAvgTitle.Size = new System.Drawing.Size(167, 22);
            this.lblAvgTitle.TabIndex = 6;
            this.lblAvgTitle.Text = "Average";
            this.lblAvgTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAvg
            // 
            this.lblAvg.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvg.Location = new System.Drawing.Point(501, 43);
            this.lblAvg.Name = "lblAvg";
            this.lblAvg.Size = new System.Drawing.Size(167, 28);
            this.lblAvg.TabIndex = 7;
            this.lblAvg.Text = "--";
            this.lblAvg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCountTitle
            // 
            this.lblCountTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountTitle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCountTitle.Location = new System.Drawing.Point(665, 6);
            this.lblCountTitle.Name = "lblCountTitle";
            this.lblCountTitle.Size = new System.Drawing.Size(168, 22);
            this.lblCountTitle.TabIndex = 8;
            this.lblCountTitle.Text = "Messages received";
            this.lblCountTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCount
            // 
            this.lblCount.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.Location = new System.Drawing.Point(686, 43);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(131, 28);
            this.lblCount.TabIndex = 9;
            this.lblCount.Text = "0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(1101, 511);
            this.Controls.Add(this.pnlControls);
            this.Controls.Add(this.pnlStats);
            this.Controls.Add(this.chartTemperature);
            this.Controls.Add(this.pnlTop);
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IoT Temperature Monitor – TemperatureSensor01";
            this.pnlControls.ResumeLayout(false);
            this.pnlControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlTrack.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartTemperature)).EndInit();
            this.pnlStats.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlControls;
        private System.Windows.Forms.Label lblIntervalTitle;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnResume;
        private System.Windows.Forms.Button btnCloseAll;
        private System.Windows.Forms.Label lblSensorStatus;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlTrack;
        private System.Windows.Forms.Panel pnlFill;
        private System.Windows.Forms.Label lblScaleMin;
        private System.Windows.Forms.Label lblBarValue;
        private System.Windows.Forms.Label lblScaleMax;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTemperature;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Label lblConnectionTitle;
        private System.Windows.Forms.Label lblConnection;
        private System.Windows.Forms.Label lblMinTitle;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.Label lblMaxTitle;
        private System.Windows.Forms.Label lblMax;
        private System.Windows.Forms.Label lblAvgTitle;
        private System.Windows.Forms.Label lblAvg;
        private System.Windows.Forms.Label lblCountTitle;
        private System.Windows.Forms.Label lblCount;
    }
}
