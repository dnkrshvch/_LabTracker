using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FP2ImportingExportingDataWPF.ViewModels
{
    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged; // событие чтобы сообщать свойство X изменилось, обновись

        protected void SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "") // это помощник. чтобы свойства писать короче
        {
            if (!Equals(field, value))
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}