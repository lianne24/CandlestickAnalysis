namespace project1
{
    partial class Form_Input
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.button_load = new System.Windows.Forms.Button();
            this.openFileDialog_load = new System.Windows.Forms.OpenFileDialog();
            this.chart_candlesticks = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.button_update = new System.Windows.Forms.Button();
            this.dateTimePicker_startDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_endDate = new System.Windows.Forms.DateTimePicker();
            this.label_startDate = new System.Windows.Forms.Label();
            this.label_endDate = new System.Windows.Forms.Label();
            this.button_showPeaks = new System.Windows.Forms.Button();
            this.button_showValleys = new System.Windows.Forms.Button();
            this.chart_Beauty = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label_waveBeauty = new System.Windows.Forms.Label();
            this.numericUpDown_Threshold = new System.Windows.Forms.NumericUpDown();
            this.label_AdjustThreshold = new System.Windows.Forms.Label();
            this.candleStickBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.chart_candlesticks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Beauty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Threshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.candleStickBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // button_load
            // 
            this.button_load.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_load.Location = new System.Drawing.Point(401, 390);
            this.button_load.Margin = new System.Windows.Forms.Padding(2);
            this.button_load.Name = "button_load";
            this.button_load.Size = new System.Drawing.Size(95, 40);
            this.button_load.TabIndex = 0;
            this.button_load.Text = "Select Stock";
            this.button_load.UseVisualStyleBackColor = true;
            this.button_load.Click += new System.EventHandler(this.button_load_Click);
            // 
            // openFileDialog_load
            // 
            this.openFileDialog_load.FileName = "IBM-Month.csv";
            this.openFileDialog_load.Filter = "All Files|*.csv|Monthly|*-Month.csv|Weekly|*-Week.csv|Daily|*-Day.csv";
            this.openFileDialog_load.Multiselect = true;
            this.openFileDialog_load.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
            // 
            // chart_candlesticks
            // 
            chartArea1.Name = "ChartArea_OHLC";
            this.chart_candlesticks.ChartAreas.Add(chartArea1);
            this.chart_candlesticks.Dock = System.Windows.Forms.DockStyle.Top;
            this.chart_candlesticks.Location = new System.Drawing.Point(0, 0);
            this.chart_candlesticks.Margin = new System.Windows.Forms.Padding(2);
            this.chart_candlesticks.Name = "chart_candlesticks";
            series1.ChartArea = "ChartArea_OHLC";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Candlestick;
            series1.CustomProperties = "PriceDownColor=Red, PriceUpColor=0\\, 192\\, 0";
            series1.IsXValueIndexed = true;
            series1.Name = "Series_OHLC";
            series1.XValueMember = "Date";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.DateTime;
            series1.YValueMembers = "High,Low,Open,Close";
            series1.YValuesPerPoint = 6;
            this.chart_candlesticks.Series.Add(series1);
            this.chart_candlesticks.Size = new System.Drawing.Size(972, 332);
            this.chart_candlesticks.TabIndex = 2;
            this.chart_candlesticks.Text = "chart1";
            this.chart_candlesticks.Click += new System.EventHandler(this.chart_candlesticks_Click);
            this.chart_candlesticks.Paint += new System.Windows.Forms.PaintEventHandler(this.chart_candlesticks_Paint);
            this.chart_candlesticks.MouseClick += new System.Windows.Forms.MouseEventHandler(this.chart_candlesticks_MouseClick_1);
            this.chart_candlesticks.MouseDown += new System.Windows.Forms.MouseEventHandler(this.chart_candlesticks_MouseDown);
            this.chart_candlesticks.MouseMove += new System.Windows.Forms.MouseEventHandler(this.chart_candlesticks_MouseMove);
            this.chart_candlesticks.MouseUp += new System.Windows.Forms.MouseEventHandler(this.chart_candlesticks_MouseUp);
            // 
            // button_update
            // 
            this.button_update.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_update.Location = new System.Drawing.Point(281, 390);
            this.button_update.Margin = new System.Windows.Forms.Padding(2);
            this.button_update.Name = "button_update";
            this.button_update.Size = new System.Drawing.Size(103, 40);
            this.button_update.TabIndex = 3;
            this.button_update.Text = "Update";
            this.button_update.UseVisualStyleBackColor = true;
            this.button_update.Click += new System.EventHandler(this.button_update_Click);
            // 
            // dateTimePicker_startDate
            // 
            this.dateTimePicker_startDate.Location = new System.Drawing.Point(42, 398);
            this.dateTimePicker_startDate.Margin = new System.Windows.Forms.Padding(2);
            this.dateTimePicker_startDate.Name = "dateTimePicker_startDate";
            this.dateTimePicker_startDate.Size = new System.Drawing.Size(205, 20);
            this.dateTimePicker_startDate.TabIndex = 4;
            this.dateTimePicker_startDate.Value = new System.DateTime(2024, 1, 1, 0, 0, 0, 0);
            // 
            // dateTimePicker_endDate
            // 
            this.dateTimePicker_endDate.Location = new System.Drawing.Point(535, 398);
            this.dateTimePicker_endDate.Margin = new System.Windows.Forms.Padding(2);
            this.dateTimePicker_endDate.Name = "dateTimePicker_endDate";
            this.dateTimePicker_endDate.Size = new System.Drawing.Size(206, 20);
            this.dateTimePicker_endDate.TabIndex = 5;
            this.dateTimePicker_endDate.ValueChanged += new System.EventHandler(this.dateTimePicker_endDate_ValueChanged);
            // 
            // label_startDate
            // 
            this.label_startDate.AutoSize = true;
            this.label_startDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_startDate.Location = new System.Drawing.Point(101, 372);
            this.label_startDate.Name = "label_startDate";
            this.label_startDate.Size = new System.Drawing.Size(105, 13);
            this.label_startDate.TabIndex = 6;
            this.label_startDate.Text = "Select Start Date";
            this.label_startDate.Click += new System.EventHandler(this.label_startDate_Click);
            // 
            // label_endDate
            // 
            this.label_endDate.AutoSize = true;
            this.label_endDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_endDate.Location = new System.Drawing.Point(593, 372);
            this.label_endDate.Name = "label_endDate";
            this.label_endDate.Size = new System.Drawing.Size(100, 13);
            this.label_endDate.TabIndex = 7;
            this.label_endDate.Text = "Select End Date";
            // 
            // button_showPeaks
            // 
            this.button_showPeaks.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_showPeaks.ForeColor = System.Drawing.Color.Lime;
            this.button_showPeaks.Location = new System.Drawing.Point(281, 349);
            this.button_showPeaks.Name = "button_showPeaks";
            this.button_showPeaks.Size = new System.Drawing.Size(103, 36);
            this.button_showPeaks.TabIndex = 9;
            this.button_showPeaks.Text = "Show Peaks";
            this.button_showPeaks.UseVisualStyleBackColor = true;
            this.button_showPeaks.Click += new System.EventHandler(this.button_showPeaks_Click);
            // 
            // button_showValleys
            // 
            this.button_showValleys.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_showValleys.ForeColor = System.Drawing.Color.Red;
            this.button_showValleys.Location = new System.Drawing.Point(401, 349);
            this.button_showValleys.Name = "button_showValleys";
            this.button_showValleys.Size = new System.Drawing.Size(95, 36);
            this.button_showValleys.TabIndex = 10;
            this.button_showValleys.Text = "Show Valleys";
            this.button_showValleys.UseVisualStyleBackColor = true;
            this.button_showValleys.Click += new System.EventHandler(this.button_showValleys_Click);
            // 
            // chart_Beauty
            // 
            chartArea2.AxisX.LineColor = System.Drawing.Color.Transparent;
            chartArea2.AxisX.Title = "Price";
            chartArea2.AxisX2.LineColor = System.Drawing.Color.Transparent;
            chartArea2.AxisY.Title = "Beauty";
            chartArea2.Name = "ChartArea_Beauty";
            this.chart_Beauty.ChartAreas.Add(chartArea2);
            this.chart_Beauty.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.chart_Beauty.Location = new System.Drawing.Point(0, 444);
            this.chart_Beauty.Name = "chart_Beauty";
            series2.ChartArea = "ChartArea_Beauty";
            series2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series2.IsValueShownAsLabel = true;
            series2.IsXValueIndexed = true;
            series2.LabelBorderColor = System.Drawing.Color.Black;
            series2.Name = "Series_Beauty";
            series2.XValueMember = "Price";
            series2.YValueMembers = "Beauty";
            this.chart_Beauty.Series.Add(series2);
            this.chart_Beauty.Size = new System.Drawing.Size(972, 221);
            this.chart_Beauty.TabIndex = 11;
            this.chart_Beauty.Text = "chart_Beauty";
            // 
            // label_waveBeauty
            // 
            this.label_waveBeauty.AutoSize = true;
            this.label_waveBeauty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_waveBeauty.Location = new System.Drawing.Point(841, 640);
            this.label_waveBeauty.Name = "label_waveBeauty";
            this.label_waveBeauty.Size = new System.Drawing.Size(107, 16);
            this.label_waveBeauty.TabIndex = 12;
            this.label_waveBeauty.Text = "Wave Beauty: ";
            // 
            // numericUpDown_Threshold
            // 
            this.numericUpDown_Threshold.AutoSize = true;
            this.numericUpDown_Threshold.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.numericUpDown_Threshold.DecimalPlaces = 1;
            this.numericUpDown_Threshold.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_Threshold.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numericUpDown_Threshold.Location = new System.Drawing.Point(844, 400);
            this.numericUpDown_Threshold.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDown_Threshold.Name = "numericUpDown_Threshold";
            this.numericUpDown_Threshold.Size = new System.Drawing.Size(58, 21);
            this.numericUpDown_Threshold.TabIndex = 13;
            this.numericUpDown_Threshold.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numericUpDown_Threshold.Value = new decimal(new int[] {
            15,
            0,
            0,
            65536});
            // 
            // label_AdjustThreshold
            // 
            this.label_AdjustThreshold.AutoSize = true;
            this.label_AdjustThreshold.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_AdjustThreshold.Location = new System.Drawing.Point(804, 381);
            this.label_AdjustThreshold.Name = "label_AdjustThreshold";
            this.label_AdjustThreshold.Size = new System.Drawing.Size(143, 13);
            this.label_AdjustThreshold.TabIndex = 14;
            this.label_AdjustThreshold.Text = "Fibonacci Threshold (%)";
            // 
            // candleStickBindingSource
            // 
            this.candleStickBindingSource.DataSource = typeof(project1.CandleStick);
            // 
            // Form_Input
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(972, 665);
            this.Controls.Add(this.label_AdjustThreshold);
            this.Controls.Add(this.numericUpDown_Threshold);
            this.Controls.Add(this.label_waveBeauty);
            this.Controls.Add(this.chart_Beauty);
            this.Controls.Add(this.button_showValleys);
            this.Controls.Add(this.button_showPeaks);
            this.Controls.Add(this.label_endDate);
            this.Controls.Add(this.label_startDate);
            this.Controls.Add(this.dateTimePicker_endDate);
            this.Controls.Add(this.dateTimePicker_startDate);
            this.Controls.Add(this.button_update);
            this.Controls.Add(this.chart_candlesticks);
            this.Controls.Add(this.button_load);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form_Input";
            this.Text = "Select Stock";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form_Input_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Form_Input_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Form_Input_MouseUp);
            ((System.ComponentModel.ISupportInitialize)(this.chart_candlesticks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Beauty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Threshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.candleStickBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void Chart_candlesticks_MouseClick(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            throw new System.NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Button button_load;
        private System.Windows.Forms.OpenFileDialog openFileDialog_load;
        private System.Windows.Forms.BindingSource candleStickBindingSource;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_candlesticks;
        private System.Windows.Forms.Button button_update;
        private System.Windows.Forms.DateTimePicker dateTimePicker_startDate;
        private System.Windows.Forms.DateTimePicker dateTimePicker_endDate;
        private System.Windows.Forms.Label label_startDate;
        private System.Windows.Forms.Label label_endDate;
        private System.Windows.Forms.Button button_showPeaks;
        private System.Windows.Forms.Button button_showValleys;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_Beauty;
        private System.Windows.Forms.Label label_waveBeauty;
        private System.Windows.Forms.NumericUpDown numericUpDown_Threshold;
        private System.Windows.Forms.Label label_AdjustThreshold;
    }
}

