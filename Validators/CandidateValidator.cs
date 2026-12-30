
using Microsoft.AspNetCore.Http;
using NexorHire.DTOs.Candidate;

namespace NexorHire.Validators
{
    public static class CandidateValidator
    {
        private const long MaximumResumeSize = 5 * 1024 * 1024;

        private static readonly HashSet<string> ResumeExtensions =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ".pdf", ".doc", ".docx"
            };

        public static void ValidateProfile(UpdateCandidateDTO update)
        {
            ArgumentNullException.ThrowIfNull(update);

            if (string.IsNullOrWhiteSpace(update.FirstName) || update.FirstName.Trim().Length > 50)
                throw new ArgumentException("First name is required and must be at most 50 characters.");

            if (string.IsNullOrWhiteSpace(update.LastName) || update.LastName.Trim().Length > 50)
                throw new ArgumentException("Last name is required and must be at most 50 characters.");

            if (update.ExperienceYears < 0 || update.ExperienceYears > 100)
                throw new ArgumentException("Experience years must be between 0 and 100.");

            if (update.GraduationYear is < 1900 or > 2200)
                throw new ArgumentException("Graduation year is outside the accepted range.");

            if (update.DateOfBirth > DateTime.UtcNow.Date)
                throw new ArgumentException("Date of birth cannot be in the future.");
        }

        public static void ValidateSkill(string skillName, string? proficiencyLevel)
        {
            if (string.IsNullOrWhiteSpace(skillName) || skillName.Trim().Length > 100)
                throw new ArgumentException("Skill name is required and must be at most 100 characters.");

            if (!string.IsNullOrWhiteSpace(proficiencyLevel))
            {
                if (!int.TryParse(proficiencyLevel, out int level) || level < 1 || level > 5)
                    throw new ArgumentException("Proficiency level must be between 1 and 5.");
            }
        }

        public static void ValidateResume(IFormFile? file)
        {
            if (file is null || file.Length == 0)
                throw new ArgumentException("A non-empty resume file is required.");

            if (file.Length > MaximumResumeSize)
                throw new ArgumentException("Resume file cannot exceed 5 MB.");

            var extension = Path.GetExtension(file.FileName);

            if (!ResumeExtensions.Contains(extension))
                throw new ArgumentException("Only PDF, DOC, or DOCX resumes are accepted.");

            if (Path.GetFileName(file.FileName) != file.FileName || file.FileName.Length > 255)
                throw new ArgumentException("Resume file name is invalid.");
        }

        public static async Task ValidateResumeContentAsync(
            IFormFile? file,
            CancellationToken cancellationToken = default)
        {
            ValidateResume(file);

            var extension = Path.GetExtension(file!.FileName).ToLowerInvariant();
            var header = new byte[8];

            await using var stream = file.OpenReadStream();

            var count = await stream.ReadAsync(header.AsMemory(), cancellationToken);

            var valid = extension switch
            {
                ".pdf" => count >= 5 &&
                    header.AsSpan(0, 5).SequenceEqual("%PDF-"u8),

                ".doc" => count >= 8 &&
                    header.AsSpan(0, 8).SequenceEqual(
                        new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 }),

                ".docx" => count >= 4 &&
                    header[0] == 0x50 &&
                    header[1] == 0x4B &&
                    header[2] == 0x03 &&
                    header[3] == 0x04,

                _ => false
            };

            if (!valid)
                throw new ArgumentException("Resume contents do not match the supported file type.");
        }

        public static string GetResumeContentType(string extension) =>
            extension.ToLowerInvariant() switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                _ => throw new ArgumentException("Unsupported resume file type.", nameof(extension))
            };
    }
}
