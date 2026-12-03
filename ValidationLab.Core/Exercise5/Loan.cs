using ValidationLab.Core.Exercise1;

namespace ValidationLab.Core.Exercise5;

public class Loan
{
    public Member Member { get; set; } = new();
    public Book Book { get; set; } = new();
    public DateTime LoanDate { get; set; } = DateTime.Today;
}