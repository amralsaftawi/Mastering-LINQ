namespace LinqMasterProject.Models;

public class Review
{
    public Review()
    {
    }

    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
