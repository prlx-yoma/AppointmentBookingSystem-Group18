
namespace AppointmentBookingSystem.Models
{
    public class Client
    {
        public Guid Id { get; set; }

        public string FullName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public Client()
        {
            Id = Guid.NewGuid();
            FullName = "";
            PhoneNumber = "";
            Email = "";
        }
    }
}
