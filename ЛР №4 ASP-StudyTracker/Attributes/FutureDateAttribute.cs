using System;
using System.ComponentModel.DataAnnotations;

namespace StudyTracker.Attributes
{
    public class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateTime date)
            {
                if (date < DateTime.Now)
                {
                    return new ValidationResult(ErrorMessage ?? "Date must be in the future");
                }
                return ValidationResult.Success;
            }
            return new ValidationResult("Invalid date");
        }
    }
}