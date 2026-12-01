
using System.Globalization;
using AppointmentBookingSystem.Models;
using AppointmentBookingSystem.Data;
using AppointmentBookingSystem.Services;

namespace AppointmentBookingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            JsonDataStore store = new JsonDataStore();

            AppointmentService service =
                new AppointmentService(store);

            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("==============================");
                Console.WriteLine("   APPOINTMENT BOOKING SYSTEM");
                Console.WriteLine("==============================");

                Console.WriteLine("1. Register Client");
                Console.WriteLine("2. View Clients");
                Console.WriteLine("3. View Available Time Slots");
                Console.WriteLine("4. Book Appointment");
                Console.WriteLine("5. View Appointments");
                Console.WriteLine("0. Exit");

                Console.WriteLine("==============================");

                Console.Write("Select an option: ");

                string choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1":
                            RegisterClient(service);
                            break;

                        case "2":
                            ViewClients(service);
                            break;

                        case "3":
                            ViewAvailableSlots(service);
                            break;

                        case "4":
                            BookAppointment(service);
                            break;

                        case "5":
                            ViewAppointments(service);
                            break;

                        case "0":
                            running = false;
                            Console.WriteLine("Thank you for using the system.");
                            break;

                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }

                if (running)
                {
                    Console.WriteLine();
                    Console.WriteLine("Press ENTER to continue...");
                    Console.ReadLine();
                }
            }
        }

        // REGISTER CLIENT

        static void RegisterClient(AppointmentService service)
        {
            Console.Clear();

            Console.WriteLine("REGISTER NEW CLIENT");

            Console.Write("Full Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Phone Number: ");
            string phone = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            Client client = service.RegisterClient(
                name,
                phone,
                email
            );

            Console.WriteLine();
            Console.WriteLine("Client registered successfully!");
            Console.WriteLine("Client ID: " + client.Id);
        }

        // VIEW CLIENTS

        static void ViewClients(AppointmentService service)
        {
            Console.Clear();

            Console.WriteLine("REGISTERED CLIENTS");

            List<Client> clients = service.GetClients();

            if (clients.Count == 0)
            {
                Console.WriteLine("No clients registered.");
                return;
            }

            foreach (Client client in clients)
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine("Name: " + client.FullName);
                Console.WriteLine("Phone: " + client.PhoneNumber);
                Console.WriteLine("Email: " + client.Email);
                Console.WriteLine("ID: " + client.Id);
            }
        }

        // VIEW AVAILABLE TIME SLOTS

        static void ViewAvailableSlots(
            AppointmentService service)
        {
            Console.Clear();

            Console.WriteLine("AVAILABLE APPOINTMENT SLOTS");

            DateTime date = ReadDate();

            List<DateTime> slots =
                service.GetAvailableSlots(date);

            if (slots.Count == 0)
            {
                Console.WriteLine("No available slots for this date.");
                return;
            }

            for (int i = 0; i < slots.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {slots[i]:hh:mm tt}"
                );
            }
        }

        // BOOK APPOINTMENT

        static void BookAppointment(
            AppointmentService service)
        {
            Console.Clear();

            Console.WriteLine("BOOK AN APPOINTMENT");

            List<Client> clients = service.GetClients();

            if (clients.Count == 0)
            {
                Console.WriteLine(
                    "Please register a client first."
                );

                return;
            }

            Console.WriteLine("SELECT CLIENT");

            for (int i = 0; i < clients.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {clients[i].FullName}"
                );
            }

            int clientChoice = ReadNumber(
                "Select client: ",
                1,
                clients.Count
            );

            Client selectedClient = clients[clientChoice - 1];

            Console.WriteLine();

            DateTime date = ReadDate();

            List<DateTime> slots =
                service.GetAvailableSlots(date);

            if (slots.Count == 0)
            {
                Console.WriteLine(
                    "No available slots for this date."
                );

                return;
            }

            Console.WriteLine();
            Console.WriteLine("AVAILABLE TIME SLOTS");

            for (int i = 0; i < slots.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {slots[i]:hh:mm tt}"
                );
            }

            int slotChoice = ReadNumber(
                "Select a time slot: ",
                1,
                slots.Count
            );

            DateTime selectedTime = slots[slotChoice - 1];

            Console.Write("Reason for appointment: ");

            string reason = Console.ReadLine() ?? "";

            Appointment appointment =
                service.BookAppointment(
                    selectedClient.Id,
                    selectedTime,
                    reason
                );

            Console.WriteLine();
            Console.WriteLine("APPOINTMENT BOOKED SUCCESSFULLY!");

            Console.WriteLine(
                "Client: " + selectedClient.FullName
            );

            Console.WriteLine(
                "Date: " + appointment.StartTime.ToString("dd/MM/yyyy")
            );

            Console.WriteLine(
                "Time: " + appointment.StartTime.ToString("hh:mm tt")
            );
        }

        // VIEW APPOINTMENTS

        static void ViewAppointments(
            AppointmentService service)
        {
            Console.Clear();

            Console.WriteLine("ALL APPOINTMENTS");

            List<Appointment> appointments =
                service.GetAppointments();

            List<Client> clients = service.GetClients();

            if (appointments.Count == 0)
            {
                Console.WriteLine("No appointments found.");
                return;
            }

            foreach (Appointment appointment in appointments)
            {
                Client? client = clients.FirstOrDefault(
                    c => c.Id == appointment.ClientId
                );

                Console.WriteLine("------------------------------");

                Console.WriteLine(
                    "Client: " + (client?.FullName ?? "Unknown")
                );

                Console.WriteLine(
                    "Date: " + appointment.StartTime.ToString("dd/MM/yyyy")
                );

                Console.WriteLine(
                    "Time: " + appointment.StartTime.ToString("hh:mm tt")
                );

                Console.WriteLine(
                    "Reason: " + appointment.Reason
                );
            }
        }

        // READ DATE

        static DateTime ReadDate()
        {
            while (true)
            {
                Console.Write("Enter date (YYYY-MM-DD): ");

                string input = Console.ReadLine() ?? "";

                if (DateTime.TryParseExact(
                    input,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
                {
                    return date;
                }

                Console.WriteLine(
                    "Invalid date format. Try again."
                );
            }
        }

        // READ NUMBER

        static int ReadNumber(
            string message,
            int minimum,
            int maximum)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int number) &&
                    number >= minimum &&
                    number <= maximum)
                {
                    return number;
                }

                Console.WriteLine("Invalid selection. Try again.");
            }
        }
    }
}
