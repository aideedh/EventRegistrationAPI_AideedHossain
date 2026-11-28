namespace EventRegistrationAPI_AideedHossain.DTOs
{
    public class EventDto
    {
        public int EventId { get; set; }

        public string Title { get; set; } = null!;

        public string Location { get; set; } = null!;

        public DateTime EventDate { get; set; }

        public int Capacity { get; set; }

        public int RegisteredCount { get; set; }

        public int SpotsLeft { get; set; }
    }
}