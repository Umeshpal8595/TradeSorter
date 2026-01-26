using Microsoft.Win32;
using Serilog;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using TradeSorter.Commands;
using TradeSorter.Model;
using TradeSorter.Services;
using TradeSorter.ViewModel;

public class TradeViewModel : ViewModelBase
{
    public ObservableCollection<TradeRow> Trades { get; } = new ObservableCollection<TradeRow>();
    public ObservableCollection<TradeRow> TradesPL { get; }
        = new ObservableCollection<TradeRow>();

    public ICommand UploadCommand { get; }
    public ICommand ExportExcelCommand { get; }
    public ICommand ExportPnLExcelCommand { get; }

    private readonly CsvImportService _importService = new();


    public TradeViewModel()
    {
        UploadCommand = new RelayCommand(UploadCsv);
        ExportExcelCommand = new RelayCommand(ExportExcel, () => Trades.Any());
        ExportPnLExcelCommand = new RelayCommand(ExportPnLExcel, () => TradesPL.Any());
    }

    private void UploadCsv()
    {
        try
        {
            var dlg = new OpenFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv"
            };

            if (dlg.ShowDialog() != true)
                return;
            if (IsFileLocked(dlg.FileName))
            {
                MessageBox.Show(
                    "The selected CSV file is currently open in another application.\n\n" +
                    "Please close the file (Excel, editor, etc.) and try again.",
                    "File In Use",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                Log.Warning("CSV file locked: {File}", dlg.FileName);
                return;
            }

            var raw = _importService.ReadTrades(dlg.FileName);
            var processed = TradeRuleProcessor.ApplyRuleB(raw, RuleBMode.ProfitOnly);
            var processedPL = TradeRuleProcessor.ApplyRuleB(raw, RuleBMode.ProfitLoss);

            Trades.Clear();
            foreach (var t in processed)
                Trades.Add(t);
            TradesPL.Clear();
            foreach (var t in processedPL)
                TradesPL.Add(t);

            ((RelayCommand)ExportExcelCommand).RaiseCanExecuteChanged();
            ((RelayCommand)ExportPnLExcelCommand).RaiseCanExecuteChanged();
        }
        catch (Exception ex)
        {

            Log.Error(ex.Message, "CSV upload failed");
        }
    }
    private bool IsFileLocked(string filePath)
    {
        try
        {
            using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.None);  

            return false;
        }
        catch (IOException)
        {
            return true;
        }
    }
    private void ExportPnLExcel()
    {
        try
        {
            var dlg = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = "ProcessedTrades_PnL_RULEB.xlsx"
            };

            if (dlg.ShowDialog() != true)
                return;
         
            ExcelExportService.Export(dlg.FileName, TradesPL);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "P/L Excel export failed");
        }
    }

    private void ExportExcel()
    {
        try
        {
            var dlg = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = "ProcessedTrades_RULEB.xlsx"
            };

            if (dlg.ShowDialog() != true)
                return;

            ExcelExportService.Export(dlg.FileName, Trades);
        }
        catch (Exception ex)
        {

            Log.Error(ex.Message, "Excel export failed");
        }
    }
}
