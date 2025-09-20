using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace dop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private async void btnStart_Click(object sender, RoutedEventArgs e)
        {
            await DisableButtonForSeconds(10); // Запускаем таймер на 10 секунд
        }

        // Основной метод для временного отключения кнопки
        private async Task DisableButtonForSeconds(int totalSeconds)
        {
            btnStart.IsEnabled = false;                      // Сначала блокируем кнопку
            for (int i = totalSeconds; i >= 0; i--)
            {
                btnStart.Content = $"({i})";                // текущий этап таймера
                await Task.Delay(TimeSpan.FromSeconds(1));   // Задержка на 1 секунду
            }
            btnStart.Content = "Запустить таймер";           // Восстанавливаем исходный текст
            btnStart.IsEnabled = true;                       // Вновь включаем кнопку
        }
    }
}