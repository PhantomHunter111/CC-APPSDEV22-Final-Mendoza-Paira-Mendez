using System.ComponentModel.DataAnnotations;

namespace SupportFlowUI.Services;

/// <summary>Form models validated by EditForm + DataAnnotationsValidator (mirrors the API DTO rules).</summary>
public class TicketForm
{
    [Required(ErrorMessage = "Subject is required.")]
    [StringLength(150, ErrorMessage = "Subject must be 150 characters or fewer.")]
    public string Subject { get; set; } = "";

    [Required(ErrorMessage = "Description is required.")]
    [MinLength(10, ErrorMessage = "Description must be at least 10 characters.")]
    public string Description { get; set; } = "";

    public int DepartmentId { get; set; }
}

public class AgentForm
{
    [Required(ErrorMessage = "Full name is required.")] public string FullName { get; set; } = "";
    [Required(ErrorMessage = "Email is required.")][EmailAddress(ErrorMessage = "Enter a valid email.")] public string Email { get; set; } = "";
    [Required(ErrorMessage = "Password is required.")][MinLength(8, ErrorMessage = "Password must be at least 8 characters.")] public string Password { get; set; } = "";
}

public class DepartmentForm
{
    [Required(ErrorMessage = "Department name is required.")] public string DepartmentName { get; set; } = "";
    public string Description { get; set; } = "";
}
