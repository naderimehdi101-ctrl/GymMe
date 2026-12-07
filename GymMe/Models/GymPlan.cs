
using System.ComponentModel.DataAnnotations;

namespace GymMe.Models;

public class GymPlan
{
    public int Id { get; set; }

    public required string Name { get; set; } = string.Empty;

    public required decimal Price { get; set; }
    
    [ConcurrencyCheck]
    public Guid Version { get; set; } = Guid.NewGuid();
}