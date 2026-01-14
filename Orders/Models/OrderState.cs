namespace Orders.Models
{
    public enum OrderState
    {
        Acknowledged,
        InProgress,
        Completed,
        Cancelled,
        Failed
    }
}
