namespace ValidationLab.Core.Exercise4;

public class Order
{
    public Customer Customer { get; set; } = new();
    public List<OrderLine> Lines { get; set; } = new();
}