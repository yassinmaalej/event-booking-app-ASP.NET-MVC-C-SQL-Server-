using EventBookingApp.Models;

namespace EventBookingApp.Models.ViewModels
{
    public class EventViewModel
    {
        public Event Event { get; set; }
        public int RemainingSeats { get; set; }
    }
}