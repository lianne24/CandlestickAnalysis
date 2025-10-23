using System;

namespace project1
{
    public class SmartCandleStick : CandleStick
    {
        public SmartCandleStick(DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume)
        : base(date, open, high, low, close, volume){}

        // Properties Range, BodyRange, TopPrice, BottomPrice, UpperTail, LowerTail

        // Total Range of the candlestick (High - Low)
        public decimal Range { get { return High - Low; }}

        // Body Range is the absolute value from open to close
        public decimal BodyRange { get { return Math.Abs(Open - Close); }}

        // Top Price is maximum of the open and close prices
        public decimal TopPrice { get { return Math.Max(Open, Close); }}

        // Bottom Price is minimum of the open and close prices
        public decimal BottomPrice { get { return Math.Min(Open, Close); }}

        // Height of the upper tail
        public decimal UpperTail { get { return High - TopPrice; }}

        // Height of the lower tail
        public decimal LowerTail { get { return BottomPrice - Low; }}

        // Properties to Identify Candlesticks Patterns

        // Determines if the candlestick is bullish (Close > Open)
        public bool isBullish { get { return Close > Open; }}

        // Determines if the candlestick is bearish (Close < Open)
        public bool isBearish { get { return Close < Open; }}

        // Determines if the candlestick is neutral (Close == Open)
        public bool isNeutral { get { return Close == Open; }}

        // Determines if the candlestick is a Marubozu (no upper and lower tails)
        public bool isMarubozu { get { return Range == BodyRange; }}

        // Determines if the candlestick is a Hammer (small body, long lower tail, and small or no upper tail)
        public bool isHammer 
        {
            get
            {
                return BodyRange < Range * 0.3m && // BodyRange is small
                       LowerTail > BodyRange * 2 && // Long lower tail
                       UpperTail < BodyRange * 0.1m; // Small or no upper tail
            }
        }

        // Determines if the candlestick is a Doji (Close is very close to Open)
        public bool isDoji { get { return BodyRange <= Range * 0.1m; }}

        // Determines if the candlestick is a Dragonfly Doji (Open and Close are at or near the high with a long lower tail)
        public bool isDragonflyDoji
        {
            get
            {
                return isDoji &&
                       LowerTail > BodyRange * 2 && // Long lower tail
                       UpperTail < Range * 0.1m; // Minimal or no upper tail
            }
        }

        // Determines if the candlestick is a Gravestone Doji (Open and Close are at or near the low with a long upper tail)
        public bool isGravestoneDoji
        {
            get
            {
                return isDoji &&
                       UpperTail > BodyRange * 2 && // Long upper tail
                       LowerTail < Range * 0.1m; // Minimal or no lower tail
            }
        }

        // Specifies if the candlestick is a Peak
        public bool isPeak { get; set; }

        // Specifies if the candlestick is a Valley
        public bool isValley { get; set; }
    }
}
