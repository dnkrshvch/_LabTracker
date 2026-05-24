namespace FP1SerializationDataWPF.Models
{
    [Serializable]
    public class UserSession
    {
        public string UserName { get; set; }
        public DateTime LoginTime { get; set; }
        public DateTime LastActivityTime { get; set; }
        public bool IsAdmin { get; set; }

        [NonSerialized]
        public string AuthToken;

    }
}