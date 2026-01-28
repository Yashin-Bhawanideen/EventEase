namespace EventEase.Models
{
    public class BookingModel
    {
        
        public int Id { get; set; }

        public int EventId { get; set; }
        public int VenueId { get; set; }
       
        public DateTime Date { get; set; }

        public string EventName { get; set; }
        public string VenueName { get; set; }
    }
}
