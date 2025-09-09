using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Wpf;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfApp2;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            InitializeAsync();
        }


        private async void InitializeAsync()
        {
            try
            {
                var path = AppDomain.CurrentDomain.BaseDirectory + "WebViewCache";
                var env = await CoreWebView2Environment.CreateAsync(userDataFolder: path,
                      browserExecutableFolder: null,
                      options: new CoreWebView2EnvironmentOptions("-disable-web-security --user-data-dir=D:/ChromeDevSession"));
                await webview2.EnsureCoreWebView2Async(env);

                // vsaichatwin  build index.html path
                string indexPath = System.IO.Path.Combine(
                    Environment.CurrentDirectory,
                    @"..\..\..\mychatdemo\build\index.html"
                );

                string model = "deepseek-coder-v2:latest";
                string apiKey = "sk-NiivuyKUTkIIRZoxZQDkMTH2ZNaXcatf0Oy8EtlGcy6g5WSK";

                //using your own server address
                string baseUrl = "*******";

                webview2.CoreWebView2.Navigate(new Uri(indexPath).AbsolutePath);

                webview2.NavigationCompleted += (sender, e) =>
                {
                    if (!e.IsSuccess)
                    {
                        MessageBox.Show($"{e.WebErrorStatus}");
                        return;
                    }

                    webview2.CoreWebView2.OpenDevToolsWindow();


                    string backgroundColor = "#1e1e1e";
                    string font = "Consolas";
                    string fontColor = "#ffffff";

                    webview2.CoreWebView2.ExecuteScriptAsync($"window.setTheme('{backgroundColor}', '{font}','{fontColor}');");

                    string script = $"window.initializeParams('{model}','{apiKey}','{baseUrl}');";

                    webview2.CoreWebView2.ExecuteScriptAsync(script);

                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"WebView2: {ex.Message}");
            }
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string script = $"window.messageSend('Find Bugs','int a = 0');";
                await webview2.CoreWebView2.ExecuteScriptAsync(script);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"WebView2: {ex.Message}");
            }

        }
    }
}