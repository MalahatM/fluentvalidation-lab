namespace ValidationLab.Core.Exercise4;

public class Customer
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public bool IsCompany { get; set; }
    public string CompanyName { get; set; } = "";
    public string OrgNumber { get; set; } = "";
    public Address Address { get; set; } = new();
}