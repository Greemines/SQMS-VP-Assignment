using System.ComponentModel.DataAnnotations;

namespace Sqms.Models;

public class QueryCategory
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Query> Queries { get; set; } = new List<Query>();
}