using System.IO;
using System.Windows;
using Microsoft.Web.WebView2.Wpf;

namespace FP3PrintingDataWPF.View
{
    public partial class PdfViewerWindow : Window
    {
        public PdfViewerWindow(string filePath)
        {
            InitializeComponent();

            Loaded += async (s, e) =>
            {
                var ext = Path.GetExtension(filePath).ToLower();
                if (ext == ".pdf")
                {
                    PdfWebView.Visibility = Visibility.Visible;
                    TxtViewer.Visibility = Visibility.Collapsed;

                    await PdfWebView.EnsureCoreWebView2Async();
                    PdfWebView.CoreWebView2.Navigate(filePath);
                }
                else if (ext == ".txt")
                {
                    PdfWebView.Visibility = Visibility.Collapsed;
                    TxtViewer.Visibility = Visibility.Visible;
                    TxtViewer.Text = File.ReadAllText(filePath);
                }
            };
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}