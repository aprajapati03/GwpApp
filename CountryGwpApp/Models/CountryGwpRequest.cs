using System.ComponentModel.DataAnnotations;

namespace CountryGwpService.Models
{
    public class CountryGwpRequest : IValidatableObject
    {
        [Required]
        public string Country { get; set; }

        [Required]
        [MinLength(1)]
        public IEnumerable<string> Lob { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(Country))
            {
                yield return new ValidationResult("Country is required.", new[] { nameof(Country) });
            }

            if (Lob == null || !Lob.Any())
            {
                yield return new ValidationResult("At least one lob is required.", new[] { nameof(Lob) });
                yield break;
            }

            var index = 0;
            foreach (var l in Lob)
            {
                if (string.IsNullOrWhiteSpace(l))
                {
                    yield return new ValidationResult($"lob[{index}] must be a non-empty string.", new[] { nameof(Lob) });
                }
                index++;
            }
        }
    }
}
