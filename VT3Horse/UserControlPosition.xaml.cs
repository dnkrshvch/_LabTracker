using System.Windows.Controls;

namespace VT4Horse
{
    public partial class UserControlPosition : UserControl
    {
        public UserControlPosition()
        {
            InitializeComponent();
        }
        public void SetPosition (int pos)
        {
            position.Text = pos.ToString();
        }
    }
}
