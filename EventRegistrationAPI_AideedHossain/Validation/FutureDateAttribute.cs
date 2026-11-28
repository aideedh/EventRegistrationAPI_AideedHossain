using System.ComponentModel.DataAnnotations;

namespace EventRegistrationAPI_AideedHossain.Validation
{
    public class FutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateTime eventDate)
            {
                return eventDate > DateTime.Now;
            }

            return false;
        }
    }
}