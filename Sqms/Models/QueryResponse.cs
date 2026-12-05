using System.ComponentModel.DataAnnotations;

namespace Sqms.Models;

public class QueryResponse
{
    public int Id { get; set; }

    public int QueryId { get; set; }

    public Query? Query { get; set; }

    [Required]
    public string ResponderId { get; set; } = string.Empty;

    public ApplicationUser? Responder { get; set; }

    [Required]
    [StringLength(2000)]
    public string Message { get; set; } = string.Empty;

    public bool IsInternalNote { get; set; }

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}