using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace VT1SimpleCalculatorWPF
{
    public partial class Simple : Window
    {
        public Simple()
        {
            InitializeComponent();
            foreach (UIElement el in MainRoot.Children)
            {
                if (el is Button)
                {
                    ((Button)el).Click += Button_Click;
                }
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string str = (string)((Button)e.OriginalSource).Content;
            if (str == "AC")
                textLabel.Text = "";

            else if (str == "C")
            {
                if (textLabel.Text.Length > 0)
                {
                    textLabel.Text =
                        textLabel.Text.Remove(textLabel.Text.Length - 1);
                }
            }
            else if (str == "=")
            {
                try
                {
                    string replays = textLabel.Text.Replace(',', '.');
                    replays = NormalizeExpression(replays);
                    double result = Convert.ToDouble(new DataTable().Compute(replays, null));
                    string res = result.ToString();
                    textLabel.Text = res.Replace('.', ',');
                }
                catch (Exception ex)
                {
                    string msg = ex.Message.ToLower();

                    if (msg.Contains("divide"))
                        textLabel.Text = "Cannot divide by zero";
                    else
                        textLabel.Text = "Invalid expression";
                }
            }
            else if (str == ",")
            {
                if (textLabel.Text.Length > 0)
                {
                    char last = textLabel.Text[textLabel.Text.Length - 1];

                    if (last != ',')
                        textLabel.Text += ",";
                }
            }
            else
            {
                textLabel.Text += str;
            }
        }
        private string NormalizeExpression(string input)
        {
            if (input.Contains(","))
                return input;

            return System.Text.RegularExpressions.Regex.Replace(
                input,
                @"\b\d+\b",
                m => m.Value + ".0"
            );
        }
    }
}
