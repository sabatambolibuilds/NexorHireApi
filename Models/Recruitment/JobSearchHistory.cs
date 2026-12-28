namespace NexorHire.Models.Recruitment;

public sealed class JobSearchListing
{
    public int JobSearchListingId { get; set; }
    public int EmployerUserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Skills { get; set; } = string.Empty;
    public string JobType { get; set; } = string.Empty;
    public string Experience { get; set; } = string.Empty;
    public string Status { get; set; } = "Open";
    public DateTime PostedAtUtc { get; set; } = DateTime.UtcNow;
}
