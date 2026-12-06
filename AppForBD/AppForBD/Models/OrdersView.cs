using System;
using System.Collections.Generic;

namespace AppForBD.Models;

public partial class OrdersView
{
    public int Id { get; set; }

    public DateTime Orderdate { get; set; }

    public int? Count { get; set; }

    public decimal? Amount { get; set; }

    public decimal? CountPrice { get; set; }

    public string Cname { get; set; } = null!;

    public string? City { get; set; }

    public string? Address { get; set; }

    public decimal? Phone { get; set; }

    public string Pname { get; set; } = null!;

    public string? EdIzm { get; set; }

    public decimal? Price { get; set; }

    public int? Pcount { get; set; }
}
