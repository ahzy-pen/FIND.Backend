using System.ComponentModel.DataAnnotations;

namespace FIND.Backend.Models;

public class ClaimRecord
{
    [Key]
    public int ClaimId { get; set; }

    public int ReportId { get; set; }

    public int? ClaimedBy { get; set; }

    public DateTime ClaimDate { get; set; }

    public string VerificationNotes { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending";
}