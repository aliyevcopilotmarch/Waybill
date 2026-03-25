namespace WayBill.Integration;

public class WayBillServiceException : Exception
{
    public WayBillServiceException(string message) : base(message) { }
    public WayBillServiceException(string message, Exception innerException) : base(message, innerException) { }
}
