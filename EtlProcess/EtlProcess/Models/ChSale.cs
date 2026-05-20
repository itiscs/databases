using System;
using System.Collections.Generic;
using System.Text;

namespace EtlProcess.Models
{
    // Models/ChSale.cs — модель для ClickHouse
    
    public class ChSale
    {
        public int Id { get; set; }
        public string Product { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string City { get; set; } = string.Empty;
        public DateTime SaleDate { get; set; }

        // НЕ вычисляемое свойство — обычное, заполняем вручную
        public string AmountCategory { get; set; } = string.Empty;
    }
}
