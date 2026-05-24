using FP1SerializationDataWPF.Models;
using System.IO;
using System.Text.Json;

namespace FP1SerializationDataWPF.Service
{
    public class JsonSessionService
    {
        private readonly string _filePath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "session.json");

        public void SaveJson(UserSession session)
        {
            var list = LoadJson();
            list.Add(session);

            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_filePath, JsonSerializer.Serialize(list, options));
        }

        public List<UserSession> LoadJson()
        {
            if (!File.Exists(_filePath)) return new List<UserSession>();
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<UserSession>>(json) ?? new List<UserSession>();
        }
        public string GetRawJson()
        {
            if (!File.Exists(_filePath)) return null;
            return File.ReadAllText(_filePath);
        }
    }
}