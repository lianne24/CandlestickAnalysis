using project1;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace project1
{
    public static class CandlestickLoader
    {
        /// <summary>
        /// This method read s the CSV file with the specified filePath and returns a list of CandleStick objects.
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns>A list of CandleStick objects</returns>
        /// <exception cref="FormatException"></exception>
        public static List<SmartCandleStick> LoadCandlesticksFromCsv(string filePath)
        {
            // create a list of CandleStick objects
            var candlesticks = new List<SmartCandleStick>();

            // open the CSV file with the specified filePath to read
            using (var reader = new StreamReader(filePath))
            {
                // delimiters used to split the line of chars into the fields date, open, high, low, close and volume
                char[] delimiters = {'\\', ',', '"'};

                // store each line read from the CSV
                string line = reader.ReadLine();            

                // read each line from the CSV file
                while ((line = reader.ReadLine()) != null)  
                {
                    // store each field separated by the delimiters into the array values without any empty string
                    var values = line.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

                    // ensure that CSV file is in the correct format with 6 fields per candlestick
                    if (values.Length != 6)
                        throw new FormatException("CSV file is not in the expected format.");   // throw exception if the number of fields read from the line is different from 6

                    // parse the CSV fields from string to decimal or ulong to save in stock variables date, open, high, low, close and volume
                    var date = DateTime.ParseExact(values[0], "yyyy-MM-dd", CultureInfo.InvariantCulture);      
                    var open = Math.Round(100*decimal.Parse(values[1], CultureInfo.InvariantCulture))/100;        
                    var high = Math.Round(100 * decimal.Parse(values[2], CultureInfo.InvariantCulture))/100;    
                    var low = Math.Round(100 * decimal.Parse(values[3], CultureInfo.InvariantCulture))/100;     
                    var close = Math.Round(100 * decimal.Parse(values[4], CultureInfo.InvariantCulture))/100;  
                    var volume = ulong.Parse(values[5], CultureInfo.InvariantCulture);                          

                    // create a CandleStick object
                    var candlestick = new SmartCandleStick(date, open, high, low, close, volume);

                    // add the CandleStick object to the list of candlesticks
                    candlesticks.Add(candlestick);  

                }
            }

            // return the list of candlesticks
            return candlesticks;
        }
    }

}


