using System;
using System.Collections.Generic;
using System.Text;

namespace AppForBD.Models
{
    public class Task1Result
    {
        public string Name { get; set; } = null!;
        public DateTime Orderdate { get; set; }
        public int? Count { get; set; }
        public decimal? Price { get; set; }
        public decimal? Amount { get; set; }
    }
}
