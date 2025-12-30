using ClosedXML.Excel;
using Serilog;
using System.Collections.Generic;
using System.IO;
using TradeSorter.Model;

namespace TradeSorter.Services
{
    public static class ExcelExportService
    {
        public static void Export(string filePath, IEnumerable<TradeRow> trades)
        {
            try
            {
                using var workbook = new XLWorkbook();
                var ws = workbook.Worksheets.Add("RULE-B Trades");

                string[] headers =
                {
                "LoginId","Symbol","EntryTime","ExitTime","EntryType","ExitType",
                "EntryPrice","ExitPrice","EntryVolume","ExitVolume",
                "EntryId","ExitId","Pnl","TimeGap"
            };

                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cell(1, i + 1).Value = headers[i];
                    ws.Cell(1, i + 1).Style.Font.Bold = true;
                    ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                }

                int row = 2;
                foreach (var t in trades)
                {
                    ws.Cell(row, 1).Value = t.LoginId;
                    ws.Cell(row, 2).Value = t.Symbol;
                    ws.Cell(row, 3).Value = t.EntryTime;
                    ws.Cell(row, 4).Value = t.ExitTime;
                    ws.Cell(row, 5).Value = t.EntryType;
                    ws.Cell(row, 6).Value = t.ExitType;
                    ws.Cell(row, 7).Value = t.EntryPrice;
                    ws.Cell(row, 8).Value = t.ExitPrice;
                    ws.Cell(row, 9).Value = t.EntryVolume;
                    ws.Cell(row, 10).Value = t.ExitVolume;
                    ws.Cell(row, 11).Value = t.EntryId;
                    ws.Cell(row, 12).Value = t.ExitId;
                    ws.Cell(row, 13).Value = t.Pnl;
                    ws.Cell(row, 14).Value = t.TimeGap;

                    row++;
                }

                ws.Columns().AdjustToContents();
                workbook.SaveAs(filePath);
            }
            catch (Exception ex)
            {

                Log.Error(ex.Message, "Excel export failed. File: {FilePath}", filePath);
                throw;
            }
        }
    }
}
