using FP1SerializationDataWPF.Models;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace FP1SerializationDataWPF.Service
{
    public class BinarySessionService
    {
        private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "session.bin");

        public void SerializeBinary(UserSession session)
        {
            var list = DeserializeBinary();
            list.Add(session);
#pragma warning disable SYSLIB0011
            using var stream = File.Open(_filePath, FileMode.Create);
            new BinaryFormatter().Serialize(stream, list);
#pragma warning restore SYSLIB0011
        }

        public List<UserSession> DeserializeBinary()
        {
            if (!File.Exists(_filePath)) return new List<UserSession>();
#pragma warning disable SYSLIB0011
            using var stream = File.OpenRead(_filePath);
            return (List<UserSession>)new BinaryFormatter().Deserialize(stream);
#pragma warning restore SYSLIB0011
        }
        public byte[] GetRawBinary()
        {
            if (!File.Exists(_filePath)) return null;
            return File.ReadAllBytes(_filePath);
        }
    }
}