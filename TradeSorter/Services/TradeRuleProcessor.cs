using Serilog;
using System.Collections.Generic;
using System.Linq;
using TradeSorter.Model;

public static class TradeRuleProcessor
{
    public static List<TradeRow> ApplyRuleB(List<TradeRow> trades)
    {
        try
        {
            var filtered = trades
                .Where(t =>t.Pnl > 0 &&
                        ((!string.IsNullOrWhiteSpace(t.LoginId) && t.LoginId.Trim().Length == 4
                            ? t.TimeGap <= TimeSpan.FromMinutes(5)
                            : t.TimeGap <= TimeSpan.FromMinutes(2)
                        )
                    )
                )
                .Select(t =>
                {
                    t.LoginId = t.LoginId?.Trim();
                    t.EntryId = t.EntryId?.Trim();
                    t.ExitId = t.ExitId?.Trim();
                    return t;
                });

            var sorted = filtered
                .OrderByDescending(t => t.Pnl)
                .ThenBy(t => t.TimeGap);

            var uniquePairs = sorted
                .GroupBy(t => new { t.EntryId, t.ExitId })
                .Select(g => g.First())
                .ToList();

            var usedEntry = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var result = new List<TradeRow>();

            foreach (var t in uniquePairs)
            {
                if (usedEntry.Contains(t.EntryId) || usedEntry.Contains(t.ExitId))
                    continue;

                usedEntry.Add(t.EntryId);
                usedEntry.Add(t.ExitId);
                result.Add(t);
            }

            return result;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error while applying Rule-B");
            throw;
        }
    }


    
}
