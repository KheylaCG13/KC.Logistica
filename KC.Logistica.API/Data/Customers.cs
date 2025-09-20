using System;
using System.Collections.Generic;

namespace KC.Logistica.API.Data;

public partial class Customers
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Direction { get; set; }
}
