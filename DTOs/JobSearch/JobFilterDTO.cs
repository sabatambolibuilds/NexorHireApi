using System.ComponentModel.DataAnnotations;

namespace NexorHire.DTOs.JobSearch;

public sealed class JobFilterDTO
{
    [Range(1, 100)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 20;
    [StringLength(100)] public string? Keyword { get; set; }
    [StringLength(100)] public string? Location { get; set; }
    [StringLength(250)] public string? Skills { get; set; }
    [StringLength(50)] public string? JobType { get; set; }
    [StringLength(50)] public string? Experience { get; set; }
    [StringLength(20)] public string SortBy { get; set; } = "recent";
}
