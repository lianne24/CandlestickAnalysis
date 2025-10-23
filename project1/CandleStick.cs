using System;

namespace project1
{
    public class CandleStick
    {
        private static int currentIndex = 0; // Static field to track the last index assigned

        // Properties representing the candlestick data.
        public DateTime Date { get; set; }      // Date of the candlestick
        public decimal Open { get; set; }       // Opening price
        public decimal High { get; set; }       // Highest price
        public decimal Low { get; set; }        // Lowest price
        public decimal Close { get; set; }      // Closing price
        public ulong Volume { get; set; }       // Trading volume 
        public int Index { get; set; }  // Index of the candlestick


        // Constructor to initialize a CandleStick
        public CandleStick(DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume)
        {
            Date = date;
            Open = open;
            High = high;
            Low = low;
            Close = close;
            Volume = volume;
        }
    }

}

