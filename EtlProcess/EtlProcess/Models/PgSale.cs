using System;
using System.Collections.Generic;
using System.Text;

namespace EtlProcess.Models
{
    // Models/PgSale.cs — сущность PostgreSQL
    
    public class PgSale
    {
        public int Id { get; set; }
        public string Product { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string City { get; set; } = string.Empty;
        public DateTime SaleDate { get; set; }

        // Навигационные свойства (если есть связи)
        // public int UserId { get; set; }
        // public User User { get; set; } = null!;
    }
}
