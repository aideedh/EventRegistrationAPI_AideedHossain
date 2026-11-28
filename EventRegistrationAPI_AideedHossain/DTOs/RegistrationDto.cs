namespace EventRegistrationAPI_AideedHossain.DTOs
{
    public class RegistrationDto
    {
        public int RegistrationId { get; set; }

        public string EventTitle { get; set; } = null!;

        public string StudentName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public DateTime RegisteredOn { get; set; }
    }
}