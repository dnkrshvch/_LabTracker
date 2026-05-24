namespace VT2UsersForm.Object
{
    enum COUNTRIES { Belarus, USA, Russia, Georgy, other }
    public class Participant
    {
        private string firstName;
        private string lastName;
        private string email;
        private string company;
        private string position;
        COUNTRIES country;
        private bool onlineParticipation;
        private string uriImage;

        public Participant() { }

        public string FirstName { get => firstName; set => firstName = value; }
        public string LastName { get => lastName; set => lastName = value; }
        public string Email { get => email; set => email = value; }
        public string Company { get => company; set => company = value; }
        public string Position { get => position; set => position = value; }
        internal COUNTRIES Country { get => country; set => country = value; }
        public bool OnlineParticipation { get => onlineParticipation; set => onlineParticipation = value; }
        public string UriImage { get => uriImage; set => uriImage = value; }

        public override string ToString()
        {
            return $"Participant: {FirstName} {LastName}\n" +
                   $"Email: {Email}\n" +
                   $"Company: {Company}\n" +
                   $"Position: {Position}\n" +
                   $"Country: {Country}\n" +
                   $"Participation: {(OnlineParticipation ? "Online" : "Offline")}\n" +
                   $"Photo: {UriImage}";
        }
    }
}