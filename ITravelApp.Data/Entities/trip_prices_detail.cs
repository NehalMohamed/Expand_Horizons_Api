using System;
using System.Collections.Generic;

namespace ITravelApp.Data.Entities;

public partial class trip_prices_detail
{
    public int id { get; set; }

    public decimal trip_id { get; set; }

    public string? title { get; set; }

    public decimal? price { get; set; }

    public string? currency_code { get; set; }

    public string? notes { get; set; }
}
