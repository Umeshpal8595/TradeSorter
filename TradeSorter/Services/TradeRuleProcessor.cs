using Serilog;
using System.Collections.Generic;
using System.Linq;
using TradeSorter.Model;

public static class TradeRuleProcessor
{
    public static List<TradeRow> ApplyRuleB(List<TradeRow> trades, RuleBMode mode)
    {
        try
        {
            Dictionary<int, TradeRow> dctProfit = new Dictionary<int, TradeRow>();
            IEnumerable<TradeRow> filtered;
            if (mode == RuleBMode.ProfitOnly)
            {
                filtered = trades
               .Where(t => t.Pnl > 0 &&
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
            else
            {
                filtered = trades
                    .Where(t =>
                        !string.IsNullOrWhiteSpace(t.LoginId) &&
                        t.TimeGap <= (
                            ((t.LoginId.Trim().Length == 4 && t.Pnl > 0) ||
                             (t.LoginId.Trim().Length == 5 && t.Pnl < 0))
                                ? TimeSpan.FromMinutes(5)
                                : TimeSpan.FromMinutes(5)
                        )
                    )
                    .Select(t =>
                    {
                        t.LoginId = t.LoginId?.Trim();
                        t.EntryId = t.EntryId?.Trim();
                        t.ExitId = t.ExitId?.Trim();
                        return t;
                    });

                var bestByEntry = filtered
                    .Where(t => !string.IsNullOrWhiteSpace(t.EntryId))
                    .GroupBy(t => t.EntryId)
                    .Select(g => g
                        .OrderByDescending(t => t.Pnl)

                        .First()
                    )
                    .ToList();

                var bestByExit = filtered
                    .Where(t => !string.IsNullOrWhiteSpace(t.ExitId))
                    .GroupBy(t => t.ExitId)
                    .Select(g => g
                        .OrderByDescending(t => t.Pnl)

                        .First()
                    )
                    .ToList();
                var finalMap = new Dictionary<string, TradeRow>();

                foreach (var entryTrade in bestByEntry)
                {
                    var exitTrade = bestByExit
                        .FirstOrDefault(x => x.ExitId == entryTrade.EntryId);

                    TradeRow candidate = entryTrade;

                    if (exitTrade != null && exitTrade.Pnl > entryTrade.Pnl)
                    {
                        candidate = exitTrade;
                    }

                    var key = entryTrade.EntryId;

                    if (!finalMap.ContainsKey(key) || candidate.Pnl > finalMap[key].Pnl)
                    {
                        finalMap[key] = candidate;
                    }
                }

                foreach (var exitTrade in bestByExit)
                {
                    var key = exitTrade.ExitId;

                    if (finalMap.TryGetValue(key, out var existingTrade))
                    {
                        if (existingTrade.EntryId == exitTrade.ExitId)
                        {
                            if (exitTrade.Pnl > existingTrade.Pnl)
                            {
                                finalMap[key] = exitTrade;
                            }
                        }
                        else
                        {
                            var newKey = exitTrade.ExitId;
                            finalMap[newKey] = exitTrade;
                        }
                    }
                    else
                    {
                        finalMap[key] = exitTrade;
                    }
                }

                var step1 = finalMap.Values
                    .GroupBy(t => t.EntryId)
                    .Select(g => g
                        .OrderByDescending(t => t.Pnl)
                        .First())
                    .ToList();

                var finalList = step1
                    .GroupBy(t => t.ExitId)
                    .Select(g => g
                        .OrderByDescending(t => t.Pnl)
                        .First())
                    .ToList();

                return finalList;




            }
        
            }
        catch (Exception ex)
        {
            Log.Error(ex, "Error while applying Rule-B");
            throw;
        }
    }



}
