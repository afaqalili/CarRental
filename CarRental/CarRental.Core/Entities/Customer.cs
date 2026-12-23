namespace CarRental.Core.Entities;

public class Customer : BaseEntity
{
    private static int _count = 1;
    public Customer()
    {
        Id = _count++;
    }
    public string FullName { get; set; } = null!;
    public DateTime BirthDate { get; set; }
}
