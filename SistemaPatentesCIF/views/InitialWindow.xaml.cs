using System.Windows;
using SistemaPatentesCIF.data;
using SistemaPatentesCIF.services;
using SistemaPatentesCIF.views;
using System.Windows.Controls;

namespace SistemaPatentesCIF
{
    /// <summary>
    /// Lógica de interacción para InitialWindow.xaml
    /// </summary>
    public partial class InitialWindow : Window
    {
        public InitialWindow()
        {
            InitializeComponent();
            this.Loaded += Window_Loaded;
            this.ContentRendered += Window_ContentRendered;
        }

        private async void Window_ContentRendered(object? sender, EventArgs e)
        {
            // Código que se ejecuta cuando la ventana se ha renderizado completamente
            
            await Task.Delay(1000); // Espera 1 segundo antes de actualizar el estado del Engine
            SetTextboxStatus(ALPRStatus, AlprEngine.GetStatus());
            await Task.Delay(200); // Espera 200 milisegundos antes de atualizar el estado de la base de datos
            SetTextboxStatus(ServerStatus, PlateLookupApi.GetStatus());
            await Task.Delay(200); // Espera 200 milisegundos antes de atualizar el estado de la base de datos
            SetTextboxStatus(DataBaseStatus, DataBaseManager.GetStatus());
            await Task.Delay(100);
            LastDetectionTime.Text =
                DataBaseManager.GetLastDetection()?.DetectionDate.ToString("g")
                ?? "No hay detecciones";

        }

        private void SetTextboxStatus(  TextBlock textBlock, bool is_conected )
        {
            if (is_conected)
            {
                textBlock.Text = "● Conectado";
                textBlock.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(76, 175, 80)
                ); // Verde
            }
            else 
            {
                textBlock.Text = "● Desconectado";
                textBlock.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54)
                ); // Rojo
            }
        }

        private void Window_Loaded(object? sender, EventArgs e)
        {
            // Codigo que se ejecuta cuando la ventana se carga, previamente a que se renderice completamente
            // Todos los controles (TextBox, DataGrid, etc.) ya están cargados
            
        }

        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            HistoryWindow historyWindow = new HistoryWindow();
            historyWindow.Show();
        }

        private void DetectionButton_Click(object sender, RoutedEventArgs e)
        {
            DetectionWindow DetectionWindow = new DetectionWindow();
            DetectionWindow.Show();
        }

        private void IntelligenceButton_Click(object sender, RoutedEventArgs e)
        {
            IntelligenceWindow intelligenceWindow = new IntelligenceWindow();
            intelligenceWindow.Show();
        }

        private void VehicleInfo_Click(object sender, RoutedEventArgs e)
        {
            VehicleInfoWindow vehicleInfoWindow = new VehicleInfoWindow();
            vehicleInfoWindow.Show();
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settingsWindow = new SettingsWindow();
            settingsWindow.Show();
        }
    }
}
