using Ambev.DeveloperEvaluation.Domain.Common;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class Rating : BaseEntity
{
    public decimal Rate { get; set; }
    public int Count { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
}