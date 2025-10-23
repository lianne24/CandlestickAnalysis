using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace project1
{
    public partial class Form_Input : Form
    {
        // Declare list of CandleStick as member variable to save stock read from CSV file
        List<SmartCandleStick> candlesticks = null;

        // Declare list of filtered candlesticks and wave candlesticks
        private List<SmartCandleStick> filteredCandlesticks = new List<SmartCandleStick>(); // List of filtered candlesticks on the date range specified
        private List<SmartCandleStick> waveCandlesticks = new List<SmartCandleStick>(); // List of wave candlesticks

        // Declare selction rectangle, starting point, end point of the dragging rectangle and flag dragging mode to track if user is in dragging mode or not
        private Rectangle selectionRectangle; // Selection rectangle after dragging
        private Point startingPoint; // Starting point of the dragging rectangle
        private Point endingPoint;  // Ending point of the dragging rectangle
        private bool draggingMode = false; // Flag to track if user is in dragging mode 

        // Declare lists of fibonacci levels and initial confirmation points to hold values of original wave 
        private List<double> fibonacciLevels = new List<double>(); // List to hold the fibonacci levels
        private int waveBeauty; // List to hold the Beauty of the wave
        private List<(decimal, decimal)> initialConfirmationPoints = new List<(decimal, decimal)>(); // List to hold the confirmation points of the original wave
        bool isDownward = false; // Flag to track if the wave is upward or downward

        // Declare list of prices for the different price percentages (5, 10, 15, 20, 25%) after the last candlestick of the wave and list of Beauty calculated for each of these prices
        private List<double> priceLevels = new List<double>(); // List to hold the prices for the different price percentages (5, 10, 15, 20, 25%) after the last candlestick of the wave
        private List<int> Beauty = new List<int>(); // List to hold the Beauty calculated for each of these prices


        // Control variables to change the Peak and Valleys annotations to be visible or not
        private bool showPeaks = false;
        private bool showValleys = false;

        /// <summary>
        /// Form_Input Constructor
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        public Form_Input(String filename, DateTime startDate, DateTime endDate)
        {
            InitializeComponent();
            chart_candlesticks.Paint += chart_candlesticks_Paint;

            // get the selected date range from the dateTimePicker objects 
            dateTimePicker_startDate.Value = startDate;
            dateTimePicker_endDate.Value = endDate;

            // load the candlestick data from the CSV file and set the form text to be the name of the stock
            Text = Path.GetFileName(filename);
            candlesticks = CandlestickLoader.LoadCandlesticksFromCsv(filename);

            // ensure that candlesticks are shown in correct order from oldest to newest  
            if (candlesticks[0].Date > candlesticks[1].Date)
            {
                // reverse the order of the candlesticks elements in the list if stock data is ordered from newest to oldest
                candlesticks.Reverse();
            }

            // get a list of filtered candlesticks according to the range selected using the dateTimePicker objects and display it
            filteredCandlesticks = filterCandlesticks(candlesticks, startDate, endDate);
            displayCandlesticks(filteredCandlesticks);
        }

        /// <summary>
        /// Form_Input Default Constructor
        /// </summary>
        public Form_Input()
        {
            InitializeComponent();

            // Attach event handlers to chart_candlesticks for mouse down, mouse move, mouse up and mouse paint
            chart_candlesticks.MouseDown += chart_candlesticks_MouseDown;
            chart_candlesticks.MouseMove += chart_candlesticks_MouseMove;
            chart_candlesticks.MouseUp += chart_candlesticks_MouseUp;
            chart_candlesticks.Paint += chart_candlesticks_Paint;
        }

        /// <summary>
        /// Event handler for when a stock is selected clicking on the Open button on the openFileDialog object
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
            // get the string containing the full file name selected and set the property Text of the form to this file name
            var path = openFileDialog_load.FileName;
            Text = Path.GetFileName(path);

            // get the selected date range from the dateTimePicker objects 
            DateTime startDate = dateTimePicker_startDate.Value;
            DateTime endDate = dateTimePicker_endDate.Value;

            // instantiate and show the forms for each filename selected 
            for (int i = 1; i < openFileDialog_load.FileNames.Length; i++)
            {
                Form_Input newForm = new Form_Input(openFileDialog_load.FileNames[i], startDate, endDate);
                newForm.Show();
            }

            // load the candlestick data from the CSV file
            candlesticks = CandlestickLoader.LoadCandlesticksFromCsv(path);

            // ensure that candlesticks are shown in correct order from oldest to newest  
            if (candlesticks[0].Date > candlesticks[1].Date)
            {
                // reverse the order of the candlesticks elements in the list if stock data is ordered from newest to oldest
                candlesticks.Reverse();
            }

            // get a list of filtered candlesticks according to the range selected using the dateTimePicker objects and display it
            filteredCandlesticks = filterCandlesticks(candlesticks, startDate, endDate);
            displayCandlesticks(filteredCandlesticks);
        }

        /// <summary>
        /// Event handler for when the Load Stock button is clicked which shows the dialog to select stock
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_load_Click(object sender, EventArgs e)
        {
            waveCandlesticks.Clear(); // empty list of wave candlesticks 
            resetSelection(); // clear chart elements of previous selection 
            showPeaks = false; // reset value of showPeaks
            showValleys = false; // reset value of showValleys
            openFileDialog_load.ShowDialog();
        }

        /// <summary>
        /// Return a list of filtered candlesticks from the list of all candlesticks of a stock for date range specified
        /// </summary>
        /// <param name="candlesticks"></param>
        /// <param name="startingDate"></param>
        /// <param name="endingDate"></param>
        /// <returns>Return a filtered list of candlesticks for the date range selected</returns>
        public static List<SmartCandleStick> filterCandlesticks(List<SmartCandleStick> candlesticks, DateTime startingDate, DateTime endingDate)
        {
            // create a list of filtered candlesticks
            var filteredCandlesticks = new List<SmartCandleStick>();
            int index = 0;

            // loop through the original list of candlesticks to add to the filtered candlesticks list if date is within the date range selected 
            foreach (var candlestick in candlesticks)
            {
                if (candlestick.Date >= startingDate && candlestick.Date <= endingDate) // confirm that date of the candlestick is within the desired range
                {
                    candlestick.Index = index++;
                    filteredCandlesticks.Add(candlestick);  // add to the filtered candlesticks list if date is in the interval selected
                }
            }
            // return the list of filtered candlesticks after checking the entire list of candlesticks
            return filteredCandlesticks;
        }

        /// <summary>
        /// Normalize the data displayed in the chart area OHLC according to the data values in the selected date range
        /// </summary>
        /// <param name="boundCandlesticks"></param>
        private void normalizeChart(BindingList<SmartCandleStick> boundCandlesticks)
        {
            // calculate the minimum Low value of list and set a slighlty lower value as the minimum of the Y-axis 
            double min = Math.Floor(0.98 * (double)boundCandlesticks.Min(cs => cs.Low));

            // calculate the maximum High value of list and set a slighlty higher value as the maximum of the Y-axis 
            double max = Math.Ceiling(1.02 * (double)boundCandlesticks.Max(cs => cs.High));

            // set min as the minimum value of the Y-Axis of the OHLC chart  
            chart_candlesticks.ChartAreas["ChartArea_OHLC"].AxisY.Minimum = min;

            // set max as the maximum value of the Y-Axis of the OHLC chart  
            chart_candlesticks.ChartAreas["ChartArea_OHLC"].AxisY.Maximum = max;

            // set the intervals size for the Y-axis of the chart as the difference of (max - min) divided by 5 
            chart_candlesticks.ChartAreas["ChartArea_OHLC"].AxisY.Interval = Math.Ceiling((max - min) / 5);

        }

        /// <summary>
        /// Event handler to update the date range desired when the Update button is clicked 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_update_Click(object sender, EventArgs e)
        {
            
            waveCandlesticks.Clear(); // empty list of wave candlesticks 
            resetSelection(); // clear chart elements of previous selection 
            showPeaks = false; // reset value of showPeaks
            showValleys = false; // reset value of showValleys

            // get the selected date range from the dateTimePicker objects on the form to filter candlestick from the selected stock data 
            DateTime startDate = dateTimePicker_startDate.Value;
            DateTime endDate = dateTimePicker_endDate.Value;

            // ensure that there has been data loaded into candlestick already
            if (candlesticks != null)
            {
                // get a list of filtered candlesticks according to the range selected using the dateTimePicker objects and display it
                filteredCandlesticks = filterCandlesticks(candlesticks, startDate, endDate);
                displayCandlesticks(filteredCandlesticks);
            }
        }

        /// <summary>
        /// Display the filtered list of candlesticks in the Charts
        /// </summary>
        /// <param name="filteredCandlestick"></param>
        private void displayCandlesticks(List<SmartCandleStick> filteredCandlestick)
        {
            // ensure the list of the filtered candlestick has data to show
            if (filteredCandlestick.Count > 0)
            {
                // create a binding list of filtered candlesticks 
                BindingList<SmartCandleStick> boundList = new BindingList<SmartCandleStick>(filteredCandlestick);

                // set the list of filtered candlesticks as source of the candlestick chart for binding
                this.chart_candlesticks.DataSource = boundList;

                // function to display data normalized with the stock values for the specific date range
                normalizeChart(boundList);

                // deleted the previous annotations
                chart_candlesticks.Annotations.Clear();

                // Identify Peaks and Valleys and Add Annotations to chart
                identifyPeaksAndValleys(filteredCandlestick);

            }
        }

        /// <summary>
        /// Identify Peaks and Valleys to add annotations
        /// </summary>
        /// <param name="candlesticks"></param>
        /// <param name="chart"></param>
        public void identifyPeaksAndValleys(List<SmartCandleStick> candlesticks)
        {

            // loop through the list of candlesticks to detect if they are a peak or a valley
            for (int i = 1; i < candlesticks.Count - 1; i++)
            {
                // loop through the list excluding the first and last values since they do not have 2 neighbors
                var previous = candlesticks[i - 1];
                var current = candlesticks[i];
                var next = candlesticks[i + 1];

                // check if the current candlestick is a peak if its high is greater than the high of its neighbors 
                if (current.High > previous.High && current.High > next.High)
                {
                    current.isPeak = true; // Update isPeak property of current candlestick to true

                    // place green text annotation and green line annotation if it is a peak
                    AddAnnotation("Peak", current.High + (decimal)chart_candlesticks.ChartAreas["ChartArea_OHLC"].AxisY.Interval / 3, i, System.Drawing.Color.Green);
                    AddLineAnnotation("Peak", current.High, i, System.Drawing.Color.Green);
                }

                // check if the current candlestick is a valley if its low is lower than the low of its neighbors 
                else if (current.Low < previous.Low && current.Low < next.Low)
                {                    
                    current.isValley = true; // Update isValley property of current candlestick to true

                    // place red text annotation and red line annotation if it is a valley 
                    AddAnnotation("Valley", current.Low, i, System.Drawing.Color.Red);
                    AddLineAnnotation("Valley", current.Low, i, System.Drawing.Color.Red);
                }

                else
                {
                    // If candlestick is not peak or valley, set up the two properties isPeak and isValley to false
                    current.isPeak = false;
                    current.isValley = false;
                }
            }
        }

        /// <summary>
        /// Add Text Annotations to the Chart
        /// </summary>
        /// <param name="chart"></param>
        /// <param name="text"></param>
        /// <param name="price"></param>
        /// <param name="index"></param>
        /// <param name="color"></param>
        public void AddAnnotation(string text, decimal price, int date, System.Drawing.Color color)
        {
            // Create the text annotation with all the properties
            var annotation = new TextAnnotation
            {
                Text = text,    // set text of the annotation to Peak or Valley
                ForeColor = color, // set the color of the annotation to Green for peaks or Red for valleys
                Alignment = ContentAlignment.TopCenter,  // set the annotation alignment to middle center
                TextStyle = TextStyle.Frame, // set the style of the annotation
                AxisX = chart_candlesticks.ChartAreas["ChartArea_OHLC"].AxisX, // set the X-axis of the annotation to be the ChartArea_OHLC X-Axis from the chart 
                AxisY = chart_candlesticks.ChartAreas["ChartArea_OHLC"].AxisY, // set the Y-axis of the annotation to be the ChartArea_OHLC Y-Axis from the chart                 
                AnchorX = date + 1, // set the X-axis value to be the date of the annotation
                Y = (double)price, // set the Y-axis value to be the High value for peaks or the Low value for the valleys
                Visible = false, // set initial visibility of the annotations to false 
                Name = text + "Annotation_" + date, // set name of the annotations as "PeakAnnotation_Date" or "ValleyAnnotation_Date"
            };

            chart_candlesticks.Annotations.Add(annotation);
        }

        /// <summary>
        /// Add Line Annotations to the Chart
        /// </summary>
        /// <param name="text"></param>
        /// <param name="price"></param>
        /// <param name="date"></param>
        /// <param name="color"></param>
        public void AddLineAnnotation(string text, decimal price, int date, System.Drawing.Color color)
        {
            // Create horizontal line annotations with all the properties
            var lineAnnotation = new HorizontalLineAnnotation
            {
                AxisX = chart_candlesticks.ChartAreas["ChartArea_OHLC"].AxisX, // set the X-axis of the annotation to be the ChartArea_OHLC X-Axis from the chart 
                AxisY = chart_candlesticks.ChartAreas["ChartArea_OHLC"].AxisY, // set the Y-axis of the annotation to be the ChartArea_OHLC Y-Axis from the chart 
                ClipToChartArea = "ChartArea_OHLC", // set the chart area to which the annotation is clipped
                LineColor = color, // set the color of the annotation to Green for peaks or Red for valleys
                LineWidth = 1, // set width of the line annotation
                IsInfinitive = true, // set the line to be drawn through the whole chart
                Y = (double)price, // set the Y-axis value to be the High value for peaks or the Low value for the valleys
                Visible = false, // // set initial visibility of the annotations to false 
                Name = text + "Line" + date,  // set name of the annotations as "PeakLineDate" or "ValleyLineDate"
            };
            chart_candlesticks.Annotations.Add(lineAnnotation);
        }

        /// <summary>
        /// Event handler for button to show peaks and peak lines
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_showPeaks_Click(object sender, EventArgs e)
        {
            // change current value of showPeaks to show or hide the
            showPeaks = !showPeaks;

            // loop through all the Peak annotations to change visibility
            foreach (var annotation in chart_candlesticks.Annotations)
            {
                // if the Name of the annotation starts with Peak (text and line) then change the visibility
                if (annotation.Name.StartsWith("Peak"))
                {
                    annotation.Visible = showPeaks;
                }
            }
        }

        /// <summary>
        /// Event handler for button to show valleys and valley lines
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_showValleys_Click(object sender, EventArgs e)
        {
            // change current value of showValleys to show or hide the 
            showValleys = !showValleys;

            // loop through all the Valley annotations to change visibility according to showPeak value
            foreach (var annotation in chart_candlesticks.Annotations)
            {
                // if the Name of the annotation starts with Valley (text and line) then change the visibility according to showValley value
                if (annotation.Name.StartsWith("Valley"))
                {
                    annotation.Visible = showValleys;
                }
            }
        }

        /// <summary>
        /// Event handler when the mouse button is pressed 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chart_candlesticks_MouseDown(object sender, MouseEventArgs e)
        {
            // Check if the left mouse button is pressed
            if (e.Button == MouseButtons.Left)
            {
                // Check if the mouse was pressed in a valid area of the chart
                if (chart_candlesticks.HitTest(e.X, e.Y).ChartArea != null && chart_candlesticks.HitTest(e.X, e.Y).ChartArea.Name == "ChartArea_OHLC")
                {
                    // Reset the list of wave candlesticks and the chart elements of the previous selection
                    if (waveCandlesticks.Count != 0)
                    {
                        waveCandlesticks.Clear();
                        resetSelection();
                    }
                   
                    startingPoint = e.Location; // Record the starting point of the selection
                    draggingMode = true; // Set up dragging mode to true since the user is still dragging
                    selectionRectangle = new Rectangle(e.Location, new Size(0, 0)); // Create an empty rectangle 
                    chart_candlesticks.Invalidate(); // Force the chart to be redrawn
                }
            }
        }

        /// <summary>
        /// Event handler for the mouse moving
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chart_candlesticks_MouseMove(object sender, MouseEventArgs e)
        {
            // If we are selecting, update the rectangle's size as we drag the mouse
            if (draggingMode)
            {
                endingPoint = e.Location;
                int width = e.X - startingPoint.X;
                int height = e.Y - startingPoint.Y;
                selectionRectangle = new Rectangle(startingPoint.X, startingPoint.Y, width, height);
                chart_candlesticks.Invalidate(); // Force a repaint to show the updated rectangle
            }
        }

        /// <summary>
        /// Event handler when the mouse button is released
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chart_candlesticks_MouseUp(object sender, MouseEventArgs e)
        {
            // End the selection when the mouse button is released and draggingMode was active
            if (draggingMode)
            {
                draggingMode = false; // Update draggingMode flag to false since user is not in dragging mode anymore

                // Translate selectionRectangle coordinates to chart coordinates
                var chartArea = chart_candlesticks.ChartAreas["ChartArea_OHLC"];
                double xMin = chartArea.AxisX.PixelPositionToValue(selectionRectangle.Left);
                double xMax = chartArea.AxisX.PixelPositionToValue(selectionRectangle.Right);

                // Find the candlesticks from the filtered candlesticks list and add to the list of wave candlesticks
                foreach (var candlestick in filteredCandlesticks)
                {
                    // Confirm that index of the candlestick is within the selected wave range to add to the wave candlesticks list
                    if (candlestick.Index >= xMin - 1 && candlestick.Index <= xMax - 1) 
                    {
                        waveCandlesticks.Add(candlestick);
                    }
                }

                // Show error message and return if user selected less than 2 candlesticks
                if (waveCandlesticks.Count < 2)
                {
                    MessageBox.Show("Select at least two candlesticks for the wave.");
                    return;
                }

                // If the wave is not valid, empty the list of wave candlesticks and show error message
                if (!isWaveValid(waveCandlesticks))
                {
                    waveCandlesticks.Clear();
                    MessageBox.Show("The wave selected is not valid. At least a candlestick is out of the wave bounds.", "Invalid Selection");
                }

                // If the wave is valid, calculate the fibonacci level for current wave and at prices 5, 10, 15, 20 and 25% below or above the last value of the wave given the wave is downward or upward
                else
                {
                    // Calculate fibonacci levels for current wave (index 0) and at prices 5, 10, 15, 20 and 25% below or above the last value of the wave
                    for (int i = 0; i <= 25; i+=5)
                    {
                        calculateFibonacciLevels(i);                       
                    }

                    // Create the list of tuples (Price, Beauty)
                    var priceBeautyTupleList = priceLevels.Zip(Beauty, (p, b) => Tuple.Create(p, b)).ToList();

                    // Create a chart to display Beauty vs. Price
                    createBeautyChart(priceBeautyTupleList);
                }

                // Clear the selection area for the next time
                selectionRectangle = Rectangle.Empty;
                chart_candlesticks.Invalidate(); // Redrawn chart of candlesticks 
            }
        }
        
        /// <summary>
        /// Check if the wave selected is valid 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private bool isWaveValid(List<SmartCandleStick> waveCandlesticks)
        {
            bool valid = true; // Flag used to confirm if wave is valid or not 
            decimal maxWave; // Variable that holds the maximum value of the wave
            decimal minWave; // Variable that holds the minimum value of the wave

            // Obtain first and last candlesticks objects of the wave
            var firstCandlestick = waveCandlesticks.First(); 
            var lastCandlestick = waveCandlesticks.Last(); 

            // Validate that first candlestick must be a peak or valley
            if (!firstCandlestick.isPeak && !firstCandlestick.isValley)
            {
                // If first candlestick is not a peak or valley show error message and return that wave is not valid
                MessageBox.Show("The first candlestick must be a peak or a valley.", "Invalid Selection");
                return !valid;
            }

            // If the first candlestick is a peak, calculate the minimum and maximum values of the wave as Low of last candlestick and high of first candlestick respectively
            else if (firstCandlestick.isPeak)
            {
                maxWave = firstCandlestick.High; // Highest value of the wave
                minWave = lastCandlestick.Low;  // Lowest value of the wave
                isDownward = true;  // If first candlestick is a peak, then set up variable isDownward to true to track the movement of the wave
            }

            // If the first candlestick is a valley, calculate the minimum and maximum values of the wave as Low of first candlestick and high of last candlestick respectively
            else
            {
                minWave = firstCandlestick.Low;  // Lowest value of the wave
                maxWave = lastCandlestick.High; // Highest value of the wave
            }


            // Loop through the candlesticks of the wave
            for (int i = 0; i < waveCandlesticks.Count; i++)
            {               
                var current = waveCandlesticks[i]; // Hold current candlestick  

                // Check if the values of High and Low of all candlesticks of the wave are between the minimum and maximum values of the wave
                if (current.High < minWave || current.High > maxWave || current.Low < minWave || current.Low > maxWave)
                {
                    // Set up valid to false and break if any candlestick low or high is out of the wave rectangle limits
                    valid = false;
                    break;
                }
            }
            // The candlestick is valid
            return valid;
        }

        /// <summary>
        /// Event handler that paints the different elements of the chart
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chart_candlesticks_Paint(object sender, PaintEventArgs e)
        {
            // Draw the selection rectangle while dragging
            if (draggingMode)
            {
                using (Pen pen = new Pen(Color.Blue, 1)) // Create a new Pen object to draw
                using (Brush brush = new SolidBrush(Color.FromArgb(50, Color.Blue))) // Semi-transparent
                {
                    pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash; // Set up line to be dashed-line   
                    e.Graphics.FillRectangle(brush, selectionRectangle); // Fill the dragging rectangle 
                    e.Graphics.DrawRectangle(pen, selectionRectangle); // Draw the dragging rectangle
                }
            }

            // Draw the rectangle for the wave
            if (waveCandlesticks.Count != 0)
            {
                var chartArea = chart_candlesticks.ChartAreas["ChartArea_OHLC"]; // Chart area variable to reference the "ChartArea_OHLC" area in the chart
                decimal highestPrice; // Hold the maximum value of the wave
                decimal lowestPrice;  // Hold the minimum value of the wave

                // If the first candlestick is a peak, calculate the minimum and maximum values of the wave as Low of last candlestick and high of first candlestick respectively
                if (waveCandlesticks.First().isPeak)
                {
                    highestPrice = waveCandlesticks.First().High; // Highest value of the wave
                    lowestPrice = waveCandlesticks.Last().Low;  // Lowest value of the wave
                    isDownward = true; // If first candlestick is a peak, then set up variable isDownward to true to track the movement of the wave
                }

                // If the first candlestick is a valley, calculate the minimum and maximum values of the wave as Low of first candlestick and high of last candlestick respectively
                else
                {
                    lowestPrice = waveCandlesticks.First().Low;  // Lowest value of the wave
                    highestPrice = waveCandlesticks.Last().High; // Highest value of the wave
                }

                // Convert wave values to pixel positions 
                double xStartPixel = chartArea.AxisX.ValueToPixelPosition(waveCandlesticks.First().Index + 1); // Position X of the first candlestick of the wave
                double xEndPixel = chartArea.AxisX.ValueToPixelPosition(waveCandlesticks.Last().Index + 1); // Position X of the last candlestick of the wave
                double yTopPixel = chartArea.AxisY.ValueToPixelPosition((double)highestPrice);  // Maximum price of the wave
                double yBottomPixel = chartArea.AxisY.ValueToPixelPosition((double)lowestPrice); // Minimum price of the wave

                // Draw the rectangle
                using (Pen pen = new Pen(Color.Blue, 2)) // Create a new Pen object to draw
                using (Brush brush = new SolidBrush(Color.FromArgb(50, Color.Blue))) // Semi-transparent
                {
                    // Create a new rectangle with the calculated pixel values 
                    var rect = new Rectangle(
                        (int)xStartPixel,   // Starting X coordinate of rectangle
                        (int)Math.Min(yTopPixel, yBottomPixel), // Starting Y coordinate of rectangle (bottom)
                        (int)(xEndPixel - xStartPixel), // Width of rectangle
                        (int)Math.Abs(yTopPixel - yBottomPixel) // Height of rectangle
                    );

                    e.Graphics.FillRectangle(brush, rect); // Fill rectangle
                    e.Graphics.DrawRectangle(pen, rect); // Draw rectangle
                }

                using (Pen pen = new Pen(Color.Blue, 2)) // Create a new pen object to draw the Fibonacci level lines 
                {
                    pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash; // Set up line style to dashed line

                    // List of tags for fibonacci levels
                    List<string> fibLevels = new List<String> { "0%", "23.6%", "38.2%", "50%", "62.8%", "76.4%", "100%" };

                    // Loop through fibonacci levels of original wave
                    for (int i = 0; i < fibonacciLevels.Count; i++)
                    {
                        // Convert the fibonacci level to a Y-coordinate
                        int yPos = (int)chartArea.AxisY.ValueToPixelPosition(fibonacciLevels[i]);

                        // Draw the line at the fibonacci level
                        e.Graphics.DrawLine(pen, (float)xStartPixel, yPos, (float)xEndPixel, yPos + 1);

                        // If downward wave, draw fibonacci levels in order 
                        if (waveCandlesticks.First().isPeak)
                            e.Graphics.DrawString($"{fibonacciLevels[i]:F2} ({fibLevels[i]})", this.Font, Brushes.Blue, (float)xEndPixel, yPos + 1);
                        // If upward wave, draw the fibonacci levels in reverse
                        else
                            e.Graphics.DrawString($"{fibonacciLevels[i]:F2} ({fibLevels[6 - i]})", this.Font, Brushes.Blue, (float)xEndPixel, yPos + 1);
                    }
                }

                // Draw the confirmation points of the original wave
                // Loop through the list of confirmation points of the original wave
                foreach (var (index, price) in initialConfirmationPoints)
                {
                    double xPixel = chartArea.AxisX.ValueToPixelPosition((double)index + 1); // Convert the candlestick index to X-coordinate
                    double yPixel = chartArea.AxisY.ValueToPixelPosition((double)price); // Convert the candlestick price to Y-coordinate

                    // Draw the circle for each confirmation point
                    using (Brush brush = new SolidBrush(Color.Black))
                    {
                        e.Graphics.FillEllipse(brush, (float)xPixel - 4, (float)yPixel - 4, 8, 8);
                    }
                }
            }
        }

        /// <summary>
        /// Calculate Fibonacci levels for a wave
        /// </summary>
        /// <param name="percentage"></param>
        private void calculateFibonacciLevels(int percentage)
        {     
            // Create list of fibonacci levels to use for each percentage (0, 5, 10, 15, 20, 25%)
            List<double> fiboLevels = new List<double>();
                    
            double highestHigh; // Hold the maximum value of wave
            double lowestLow; // Hold the minimum value of wave
            double price; // Hold the value of the price for the specified percentage which will be used for the Beauty versus price chart 

            // Find the highest and lowest price in the selected range if the wave is downward or upward 
            if (isDownward)
            {
                // If downward wave, the highest price is the High of the first candlestick (peak)
                highestHigh = (double)waveCandlesticks.First().High;

                // If downward wave, the lowest price is the Low of the last candlestick (valley)
                lowestLow = (double)waveCandlesticks.Last().Low - ((highestHigh - (double)waveCandlesticks.Last().Low) * percentage * 0.01);
                price = lowestLow; // Price is equal to the last value of the wave
            }
            else
            {
                // If upward wave, the lowest price is the Low of the first candlestick (valley)
                lowestLow = (double)waveCandlesticks.First().Low;

                // If upward wave, the highest price is the High of the last candlestick (peak)
                highestHigh = (double)waveCandlesticks.Last().High + (((double)waveCandlesticks.Last().High - lowestLow) * percentage * 0.01);               
                price = highestHigh; // Price is equal to the last value of the wave
            }

            // Calculate the Fibonacci levels
            fiboLevels.Add(lowestLow + (highestHigh - lowestLow) * 0); // 0%
            fiboLevels.Add(lowestLow + (highestHigh - lowestLow) * 0.236); // 23.6%
            fiboLevels.Add(lowestLow + (highestHigh - lowestLow) * 0.382); // 38.2%
            fiboLevels.Add(lowestLow + (highestHigh - lowestLow) * 0.5);   // 50.0%
            fiboLevels.Add(lowestLow + (highestHigh - lowestLow) * 0.628); // 62.8%
            fiboLevels.Add(lowestLow + (highestHigh - lowestLow) * 0.764); // 76.4%
            fiboLevels.Add(lowestLow + (highestHigh - lowestLow) * 1.0); // 100%

            // Save fibonacci levels of the original wave to display in the chart
            if (percentage == 0)
            {
                foreach (var fiboLevel in fiboLevels)
                    fibonacciLevels.Add(fiboLevel);      
            }
            priceLevels.Add(price); // Add price to the list of prices to display in the Beauty versus price chart

            // Calculate confirmations number given the calculated fibonacci levels for the wave and the percentage (0, 5, 10, 15, 20, 25%) below or over the minimum or maximum wave price respectively
            calculateConfirmationsNumber(fiboLevels, percentage);       
        }
       

        /// <summary>
        /// Calculate number of confirmations per wave given a threshold set up by user
        /// </summary>
        /// <param name="fiboLevels"></param>
        /// <param name="percentage"></param>
        private void calculateConfirmationsNumber(List<double> fiboLevels, int percentage)
        {
            // reset variable waveBeauty to 0 to calculate confirmations number
            waveBeauty = 0;

            // Calculate the highest and lowest price of the wave
            double highestHigh = (double)waveCandlesticks.Max(candlestick => candlestick.High);
            double lowestLow = (double)waveCandlesticks.Min(candlestick => candlestick.Low);

            // Calculate the price threshold for confirmations given the threshold % provided by user
            double threshold = ((highestHigh - lowestLow) * ((double)numericUpDown_Threshold.Value / 100));

            // Create a new list of confirmations to hold confirmations of each wave
            List<(decimal, decimal)> confirmation_points = new List<(decimal, decimal)>();

            // Loop through all the wave candlesticks to count number of confirmations for the wave 
            for (int i = 0; i < waveCandlesticks.Count(); i++)
            {
                // Initialize the beauty for the current candlestick
                int candlestickBeauty = 0;     

                // Create list of High, Open, Low and Close of the candlestick 
                var ochlPoints = new List<decimal> { waveCandlesticks[i].High, waveCandlesticks[i].Open, waveCandlesticks[i].Low, waveCandlesticks[i].Close };

                // Check each Open, Close, High, Low point of the candlesticks against the Fibonacci Levels
                foreach (var point in ochlPoints)
                {
                    //Loop through Fibonacci levels
                    foreach (var fibonacciLevel in fiboLevels)
                    {
                        // Calculate the minimum and maximum price values of the confirmation interval given the threshold for the specified fibonacci level
                        decimal lowerPrice = (decimal)(fibonacciLevel - threshold);
                        decimal upperPrice = (decimal)(fibonacciLevel + threshold);

                        // Find confirmation if the values of any O, H, L, C are in the acceptance interval
                        if (point >= lowerPrice && point <= upperPrice)
                        {
                            candlestickBeauty++; // Increase the beauty b of the specified candlestick 
                            confirmation_points.Add((waveCandlesticks[i].Index, point)); // Add point to list of confirmation points
                            break;  // Break to avoid multiple confirmations for the same point
                        }
                    }
                }
                // Update the Beauty of the wave
                waveBeauty += candlestickBeauty;
            }

            Beauty.Add(waveBeauty); // Add Beauty to the list of Beauties which will be used for the Beauty chart 

            // Save the confirmation points of the original wave (percentage 0%) and the Beauty of this wave to display
            if (percentage == 0)
            {
                label_waveBeauty.Text = $"Wave Beauty: {waveBeauty}";
                foreach (var point in confirmation_points)
                    initialConfirmationPoints.Add(point);
            }
        }

        /// <summary>
        /// Create and populate beauty vs price chart
        /// </summary>
        /// <param name="priceBeautyTupleList"></param>
        private void createBeautyChart(List<Tuple<double, int>> priceBeautyTupleList)
        {
            // Create a list of objects of BeautyPerPrice type
            List<BeautyPerPrice> beautyPerPrice = new List<BeautyPerPrice>();

            // Add each tuple price-Beauty from the list to the list of objects BeautyPerPrice 
            foreach (Tuple<double, int> priceBeautyTuple in priceBeautyTupleList)
            {
                beautyPerPrice.Add(new BeautyPerPrice(priceBeautyTuple.Item1, priceBeautyTuple.Item2));
            }

            // Creating the Binding List of BeautyPerPrice objects which will be the Data Source of Beauty Chart
            BindingList<BeautyPerPrice> beautyPerPriceBindingList = new BindingList<BeautyPerPrice>(beautyPerPrice); 
            chart_Beauty.DataSource = beautyPerPriceBindingList; // Set DataSource of the chart 
            chart_Beauty.DataBind();    // Bind data to chart
        }

        /// <summary>
        /// Clear the contents of the previous selection when a new selection is done or after updating the candlesticks chart or loading new candlestick
        /// </summary>
        private void resetSelection()
        {
            fibonacciLevels.Clear(); // Delete the list of fibonacci levels 
            priceLevels.Clear(); // Delete the list of price Levels 
            Beauty.Clear(); // Delete the list of Beauties 
            initialConfirmationPoints.Clear(); // Delete the list of confirmation points of the original wave
            isDownward = false; // Reset value of isDownward variable
        }

        private void Form1_Load(object sender, EventArgs e) { }

        private void Form_Input_Load(object sender, EventArgs e) { }

        private void dateTimePicker_endDate_ValueChanged(object sender, EventArgs e) { }

        private void chart_candlesticks_Click(object sender, EventArgs e) { }

        private void label_startDate_Click(object sender, EventArgs e) { }

        private void chart_candlesticks_MouseClick_1(object sender, MouseEventArgs e) { }

        private void Form_Input_MouseDown(object sender, MouseEventArgs e) { }

        private void Form_Input_MouseMove(object sender, MouseEventArgs e) { }

        private void Form_Input_MouseUp(object sender, MouseEventArgs e) { }
    }

}

