using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SongForge
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static int SelectedInputDeviceIndex { get; set; } = 0;
        public static int SelectedOutputDeviceIndex { get; set; } = 0;
        public static bool UseAsio { get; set; } = false;
        public static string AsioDriverName { get; set; } = null;
        public MainWindow()
        {
            InitializeComponent();
            main_frame.NavigationService.Navigate(new Pages.ProjectsListPage(this));
            ProjectsBtn.BorderThickness = new Thickness(0, 0, 0, 8);
            SongsBtn.BorderThickness = new Thickness(0, 0, 0, 4);

            // Загружаем настройки при запуске
            SelectedInputDeviceIndex = Properties.Settings.Default.InputDeviceIndex;
            SelectedOutputDeviceIndex = Properties.Settings.Default.OutputDeviceIndex;
            UseAsio = Properties.Settings.Default.UseAsio;
            AsioDriverName = Properties.Settings.Default.AsioDriverName;
            System.Diagnostics.Debug.WriteLine($"Загружены настройки: Ввод={SelectedInputDeviceIndex}, Вывод={SelectedOutputDeviceIndex}, ASIO={UseAsio}, Драйвер={AsioDriverName}");


            CommandBinding help = new CommandBinding(ApplicationCommands.Help);
            help.CanExecute += CanHelpExecute;
            help.Executed += HelpButton_Click;
            CommandBindings.Add(help);
        }

        private void Menu_Projects(object sender, RoutedEventArgs e)
        {
            main_frame.NavigationService.Navigate(new Pages.ProjectsListPage(this));
            ProjectsBtn.BorderThickness = new Thickness(0, 0, 0, 8);
            SongsBtn.BorderThickness = new Thickness(0, 0, 0, 4);
        }

        private void Menu_Songs(object sender, RoutedEventArgs e)
        {
            main_frame.NavigationService.Navigate(new Pages.SongsListPage());
            ProjectsBtn.BorderThickness = new Thickness(0, 0, 0, 4);
            SongsBtn.BorderThickness = new Thickness(0, 0, 0, 8);
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            string helpFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SongForgeHelp.chm");
            System.Diagnostics.Process.Start(helpFilePath);
        }
        private void CanHelpExecute(object senter, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            OpenSettingsWindow();
        }
        private void OpenSettingsWindow()
        {
            var settingsWindow = new SettingsWindow(SelectedInputDeviceIndex, SelectedOutputDeviceIndex, UseAsio, AsioDriverName);
            if (settingsWindow.ShowDialog() == true)
            {
                System.Diagnostics.Debug.WriteLine($"Настройки обновлены: Ввод={SelectedInputDeviceIndex}, Вывод={SelectedOutputDeviceIndex}, ASIO={UseAsio}, Драйвер={AsioDriverName}");
            }
        }
    }
}
