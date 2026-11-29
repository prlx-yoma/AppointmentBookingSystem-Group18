
using System.Text.Json;
using AppointmentBookingSystem.Models;

namespace AppointmentBookingSystem.Data
{
    public class JsonDataStore
    {
        private readonly string dataDirectory;

        private readonly JsonSerializerOptions options =
            new JsonSerializerOptions
            {
                WriteIndented = true
            };

        public JsonDataStore()
        {
            dataDirectory = Path.Combine(
                AppContext.BaseDirectory,
                "Data"
            );

            Directory.CreateDirectory(dataDirectory);
        }

        private List<T> Load<T>(string fileName)
        {
            string path = Path.Combine(
                dataDirectory,
                fileName
            );

            if (!File.Exists(path))
            {
                return new List<T>();
            }

            string json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<List<T>>(json)
                   ?? new List<T>();
        }

        private void Save<T>(
            string fileName,
            List<T> data)
        {
            string path = Path.Combine(
                dataDirectory,
                fileName
            );

            string json = JsonSerializer.Serialize(
                data,
                options
            );

            File.WriteAllText(path, json);
        }

        public List<Client> LoadClients()
        {
            return Load<Client>("clients.json");
        }

        public void SaveClients(List<Client> clients)
        {
            Save("clients.json", clients);
        }

        public List<Appointment> LoadAppointments()
        {
            return Load<Appointment>("appointments.json");
        }

        public void SaveAppointments(
            List<Appointment> appointments)
        {
            Save("appointments.json", appointments);
        }
    }
}

