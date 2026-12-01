
using System.Linq;
using AppointmentBookingSystem.Models;
using AppointmentBookingSystem.Data;

namespace AppointmentBookingSystem.Services
{
    public class AppointmentService
    {
        private readonly JsonDataStore dataStore;

        private readonly List<Client> clients;

        private readonly List<Appointment> appointments;

        public AppointmentService(JsonDataStore store)
        {
            dataStore = store;

            clients = dataStore.LoadClients();

            appointments = dataStore.LoadAppointments();
        }

        // REGISTER A NEW CLIENT

        public Client RegisterClient(
            string fullName,
            string phoneNumber,
            string email)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                throw new Exception("Name is required.");
            }

            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                throw new Exception("Phone number is required.");
            }

            Client client = new Client
            {
                FullName = fullName.Trim(),
                PhoneNumber = phoneNumber.Trim(),
                Email = email.Trim()
            };

            clients.Add(client);

            dataStore.SaveClients(clients);

            return client;
        }

        // DISPLAY ALL CLIENTS

        public List<Client> GetClients()
        {
            return clients
                .OrderBy(c => c.FullName)
                .ToList();
        }

        // DISPLAY AVAILABLE TIME SLOTS

        public List<DateTime> GetAvailableSlots(DateTime date)
        {
            List<DateTime> availableSlots = new List<DateTime>();

            if (date.Date < DateTime.Today)
                return availableSlots;

            if (date.DayOfWeek == DayOfWeek.Saturday ||
                date.DayOfWeek == DayOfWeek.Sunday)
            {
                return availableSlots;
            }

            for (int hour = 9; hour < 17; hour++)
            {
                for (int minute = 0; minute < 60; minute += 30)
                {
                    DateTime slot = date.Date
                        .AddHours(hour)
                        .AddMinutes(minute);

                    DateTime endTime = slot.AddMinutes(30);

                    if (slot <= DateTime.Now)
                        continue;

                    bool isBooked = appointments.Any(a =>
                        a.StartTime < endTime &&
                        slot < a.EndTime
                    );

                    if (!isBooked)
                    {
                        availableSlots.Add(slot);
                    }
                }
            }

            return availableSlots;
        }

        // BOOK AN APPOINTMENT

        public Appointment BookAppointment(
            Guid clientId,
            DateTime startTime,
            string reason)
        {
            Client client = clients.FirstOrDefault(
                c => c.Id == clientId
            );

            if (client == null)
            {
                throw new Exception("Client not found.");
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new Exception("Appointment reason is required.");
            }

            DateTime endTime = startTime.AddMinutes(30);

            if (startTime.Date < DateTime.Today ||
                startTime <= DateTime.Now)
            {
                throw new Exception("Cannot book a past appointment.");
            }

            if (startTime.DayOfWeek == DayOfWeek.Saturday ||
                startTime.DayOfWeek == DayOfWeek.Sunday)
            {
                throw new Exception("Appointments are only available on weekdays.");
            }

            if (startTime.TimeOfDay < TimeSpan.FromHours(9) ||
                endTime.TimeOfDay > TimeSpan.FromHours(17))
            {
                throw new Exception("Appointment is outside working hours.");
            }

            if ((startTime.Minute != 0 &&
                 startTime.Minute != 30) ||
                startTime.Second != 0 ||
                startTime.Millisecond != 0)
            {
                throw new Exception("Invalid appointment time slot.");
            }

            bool isBooked = appointments.Any(a =>
                a.StartTime < endTime &&
                startTime < a.EndTime
            );

            if (isBooked)
            {
                throw new Exception(
                    "This time slot has already been booked."
                );
            }

            Appointment appointment = new Appointment
            {
                ClientId = clientId,
                StartTime = startTime,
                EndTime = endTime,
                Reason = reason.Trim()
            };

            appointments.Add(appointment);

            dataStore.SaveAppointments(appointments);

            return appointment;
        }

        // DISPLAY ALL APPOINTMENTS

        public List<Appointment> GetAppointments()
        {
            return appointments
                .OrderBy(a => a.StartTime)
                .ToList();
        }
    }
}
