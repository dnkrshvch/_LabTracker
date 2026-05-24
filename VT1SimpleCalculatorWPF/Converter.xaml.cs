using System;
using System.Windows;
using System.Windows.Controls;

namespace VT1SimpleCalculatorWPF
{
    public partial class Converter : Window
    {
        public Converter()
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
            try
            {
                var btn = (Button)sender;
                string str = btn.Content.ToString();

                if (btn == ConvertBtn)
                {
                    ConvertValue();
                    return;
                }

                if (str == "AC")
                {
                    Input.Text = "";
                    Output.Text = "";
                    return;
                }

                if (str == "C")
                {
                    if (Input.Text.Length > 0)
                        Input.Text = Input.Text[..^1];
                    return;
                }

                Input.Text += str;
            }
            catch
            {
                Output.Text = "Error";
            }
        }

        private void ConvertValue()
        {
            try
            {
                switch (ModeBox.SelectedIndex)
                {
                    case 0:
                        Output.Text = Convert.ToString(int.Parse(Input.Text), 2);
                        break;

                    case 1:
                        Output.Text = Convert.ToInt32(Input.Text, 2).ToString();
                        break;

                    case 2:
                        Output.Text = Convert.ToString(int.Parse(Input.Text), 16).ToUpper();
                        break;

                    case 3:
                        Output.Text = Convert.ToInt32(Input.Text, 16).ToString();
                        break;

                    case 4:
                        Output.Text = Convert.ToString(int.Parse(Input.Text), 8);
                        break;
                }
            }
            catch
            {
                Output.Text = "Error";
            }
        }
    }
}