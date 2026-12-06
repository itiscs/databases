using System;
using System.Collections.Generic;
using System.Text;

namespace AppForBD.Models
{
    public class Task2Result
    {
        public string Cname { get; set; } = null!;
        public string Pname { get; set; } = null!;
        public DateTime Orderdate { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Totalsum { get; set; }
        public long Rank { get; set; } // Функция RANK() в MS SQL Server возвращает тип BIGINT (long в C#)
    }
}
