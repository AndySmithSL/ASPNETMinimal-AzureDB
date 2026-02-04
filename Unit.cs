using System;
using System.Collections.Generic;

namespace ASPNETMinimal_AzureDB;

public partial class Unit
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Type { get; set; } = null!;
}
