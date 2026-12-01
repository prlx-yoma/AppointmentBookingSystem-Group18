
namespace AppointmentBookingSystem.Models
{
    public class Appointment
    {
        public Guid Id { get; set; }

        public Guid ClientId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string Reason { get; set; }

        public Appointment()
        {
            Id = Guid.NewGuid();
            Reason = "";
        }
    }
}
