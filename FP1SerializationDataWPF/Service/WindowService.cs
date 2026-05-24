using System.Windows;

namespace FP1SerializationDataWPF.Service
{
    public class WindowService:IWindowService
    {
        public void ExitApplication()
        {
            Application.Current.Shutdown();
        }
    }
}
