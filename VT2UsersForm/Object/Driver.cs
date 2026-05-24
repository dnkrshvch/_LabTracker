using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VT2UsersForm.Object
{
    public enum COLOREYES { brown, blue, green, gray, black, other }
    public enum GENDER { male, female, variant }
    public class Driver : INotifyPropertyChanged, IDataErrorInfo
    {
        int number;
        char class1;
        string name;
        string address;
        DateTime dob;
        DateTime iss;
        DateTime exp;
        double hgt;
        bool donor;
        COLOREYES eyes;
        GENDER gender;
        string uriImage;

        public Driver() { }

        public string this[string Name]
        {
            get
            {
                string error = string.Empty;
                switch (Name)
                {
                    case "Number":
                        if (Number < 1000000 || Number > 9999999)
                            error = "Неверный номер";
                        break;
                    case "Class1":
                        if (Class1 < 'A' || Class1 > 'E')
                            error = "Неверная категория";
                        break;
                    case "Exp":
                        if (Exp < DateTime.Now)
                            error = "Закончен срок действия";
                        break;
                    case "Dob":
                        if (Dob.Year < 1900)
                            error = "Год рождения не может быть раньше 1900";
                        else if ((DateTime.Now - Dob).TotalDays < 16 * 365.25)
                            error = "Владельцу должно быть не менее 16 лет";
                        break;
                    case "Iss":
                        if (Iss > DateTime.Now)
                            error = "Дата выдачи не может быть в будущем";
                        else if ((Iss - Dob).TotalDays < 16 * 365.25)
                            error = "Нельзя выдать права раньше 16 лет";
                        break;
                }
                return error;
            }
        }

        public int Number
        {
            get => number;
            set
            {
                number = value;
            OnPropertyChanged("Number");
            }
        }
        public char Class1
        {
            get => class1;
            set
            {
                class1 = value;
                OnPropertyChanged("Class1");
            }
        }
        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged("Name");
            }
        }

        public string Address
        {
            get => address;
            set
            {
                address = value;
                OnPropertyChanged("Address");
            }
        }
        public DateTime Dob
        {
            get => dob;
            set
            {
                dob = value;
                OnPropertyChanged("Dob");
            }
        }
        public DateTime Iss
        {
            get => iss;
            set
            {
                iss = value;
                OnPropertyChanged("Iss");
            }
        }
        public DateTime Exp
        {
            get => exp;
            set
            {
                exp = value;
                OnPropertyChanged("Exp");
            }
        }
        public double Hgt
        {
            get => hgt;
            set
            {
                hgt = value;
                OnPropertyChanged("Hgt");
            }
        }
        public bool Donor
        {
            get => donor;
            set
            {
                donor = value;
                OnPropertyChanged("Donor");
            }
        }
        public string UriImage
        {
            get => uriImage;
            set
            {
                uriImage = value;
                OnPropertyChanged("UriImage");
            }
        }

        public string Error => string.Empty;

        public COLOREYES Eyes
        {
            get => eyes;
            set
            {
                eyes = value;
                OnPropertyChanged("Eyes");
            }
        }
        public GENDER Gender
        {
            get => gender;
            set
            {
                gender = value;
                OnPropertyChanged("Gender");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }

        public override string ToString()
        {
            return $"№ {Number} {Class1} from {Iss:d} to {Exp:d}.\n{Name}, {Gender} Dob({Dob:d}). \n{Address}. \nHeight: {Hgt:0}, Eyes: {Eyes}." +
                $"{(Donor ? "Donor" : " Not donor")} \n{UriImage}";
        }
    }
}
