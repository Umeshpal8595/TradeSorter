using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradeSorter.Model
{
    public class TradeRow
    {
        public string LoginId { get; set; }
        public string Symbol { get; set; }

        public DateTime EntryTime { get; set; }
        public DateTime ExitTime { get; set; }

        public string EntryType { get; set; }
        public string ExitType { get; set; }

        public decimal EntryPrice { get; set; }
        public decimal ExitPrice { get; set; }

        public decimal EntryVolume { get; set; }
        public decimal ExitVolume { get; set; }

        public string EntryId { get; set; }
        public string ExitId { get; set; }

        public decimal Pnl { get; set; }

        public TimeSpan TimeGap { get; set; } 
    }


}
