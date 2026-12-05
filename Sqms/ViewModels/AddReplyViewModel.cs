using System.ComponentModel.DataAnnotations;

namespace Sqms.ViewModels;

public class AddReplyViewModel
{
    public int QueryId { get; set; }

    [Required(ErrorMessage = "Message is required")]
    [StringLength(2000, MinimumLength = 2, ErrorMessage = "Message must be between 2 and 2000 characters")]
    public string Message { get; set; } = string.Empty;
}