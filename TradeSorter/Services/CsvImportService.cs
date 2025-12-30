using Serilog;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TradeSorter.Model;

namespace TradeSorter.Services
{
    public class CsvImportService
    {
        private static readonly string[] DateFormats =
        {
            "MM/dd/yyyy HH:mm:ss",
            "M/d/yyyy HH:mm:ss"
        };

        public List<TradeRow> ReadTrades(string filePath)
        {
            var trades = new List<TradeRow>(); 

            try
            {
                var lines = File.ReadAllLines(filePath);

                for (int i = 1; i < lines.Length; i++)
                {
                    var c = lines[i].Split(',');

                    if (c.Length < 14)
                        continue;

                    if (!DateTime.TryParseExact(c[2], DateFormats,
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out var entryTime))
                        continue;

                    if (!DateTime.TryParseExact(c[3], DateFormats,
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out var exitTime))
                        continue;

                    if (!TimeSpan.TryParse(c[13], CultureInfo.InvariantCulture, out var timeGap))
                        continue;

                    trades.Add(new TradeRow
                    {
                        LoginId = c[0].Trim(),
                        Symbol = c[1].Trim(),

                        EntryTime = entryTime,
                        ExitTime = exitTime,

                        EntryType = c[4].Trim(),
                        ExitType = c[5].Trim(),

                        EntryPrice = decimal.Parse(c[6], CultureInfo.InvariantCulture),
                        ExitPrice = decimal.Parse(c[7], CultureInfo.InvariantCulture),

                        EntryVolume = decimal.Parse(c[8], CultureInfo.InvariantCulture),
                        ExitVolume = decimal.Parse(c[9], CultureInfo.InvariantCulture),

                        EntryId = c[10].Trim(),
                        ExitId = c[11].Trim(),

                        Pnl = decimal.Parse(c[12], CultureInfo.InvariantCulture),
                        TimeGap = timeGap
                    });
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, "Error occurred while reading CSV file: {FilePath}", filePath);
                throw new ApplicationException("Error reading CSV file.", ex);
            }

            return trades; 
        }

    }
}
