namespace WayBill.Integration.Models;

public class WaybillType
{
    public int ID { get; set; }
    public string NAME { get; set; } = string.Empty;
}

public class WaybillUnit
{
    public int ID { get; set; }
    public string NAME { get; set; } = string.Empty;
}

public class TransportType
{
    public int ID { get; set; }
    public string NAME { get; set; } = string.Empty;
}

public class WoodType
{
    public int ID { get; set; }
    public string NAME { get; set; } = string.Empty;
    public string? DESCRIPTION { get; set; }
}

public class ErrorCode
{
    public int ID { get; set; }
    public string TEXT { get; set; } = string.Empty;
    public int TYPE { get; set; }
}
