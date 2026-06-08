using System.ComponentModel.DataAnnotations;

namespace FIND.Backend.Models;

public class LostFoundReport
{
    [Key]
    public int ReportId { get; set; }

    public int? UserId { get; set; }

    public string ItemName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public DateTime DateLostFound { get; set; }

    public string ReportType { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}