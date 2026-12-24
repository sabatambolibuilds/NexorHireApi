
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexorHire.Models.Candidate
{
    public class CandidateSkill
    {
        [Key]
        public int CandidateSkillId { get; set; }

        [Required]
        [StringLength(100)]
        public string SkillName { get; set; } = string.Empty;

        public int? ProficiencyLevel { get; set; }

        [ForeignKey(nameof(Candidate))]
        public int CandidateId { get; set; }

        public Candidate? Candidate { get; set; }
    }
}
