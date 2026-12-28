
using System.ComponentModel.DataAnnotations;

namespace NexorHire.Models.Candidate
{
    public class CandidateSkill
    {
        [Key]
        public int CandidateSkillId { get; set; }

        [Required]
        public int CandidateId { get; set; }

        [Required]
        [StringLength(100)]
        public string SkillName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? ProficiencyLevel { get; set; }

        public int? ExperienceYears { get; set; }
    }
}

