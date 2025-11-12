using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Shapes;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using SongForge.Properties;

namespace SongForge
{
    /// <summary>
    /// Логика взаимодействия для SettingsWindow.xaml
    /// </summary>
    public partial class SettingsWindow : Window
    {
        private int _originalInputDeviceIndex;
        private int _originalOutputDeviceIndex;
        private bool _originalUseAsio;
        private string _originalAsioDriverName;

        private bool _originalAutoSave;
        private int _originalAutoSaveInterval;
        private int _originalDefaultTempo;
        private bool _originalPreCount;
        private Button _currentMenuButton;
        public SettingsWindow(int currentInputDeviceIndex, int currentOutputDeviceIndex, bool useAsio, string asioDriverName)
        {
            InitializeComponent();
            _originalInputDeviceIndex = currentInputDeviceIndex;
            _originalOutputDeviceIndex = currentOutputDeviceIndex;
            _originalUseAsio = useAsio;
            _originalAsioDriverName = asioDriverName;

            _currentMenuButton = DevicesMenuButton; // Устройства выбраны по умолчанию
            //LoadDevices();
            LoadSettings();
        }

        private void LoadSettings()
        {
            // Загружаем настройки (здесь предполагается, что они хранятся где-то, например, в Properties.Settings)
            _originalInputDeviceIndex = Properties.Settings.Default.InputDeviceIndex;
            _originalOutputDeviceIndex = Properties.Settings.Default.OutputDeviceIndex;
            _originalAsioDriverName = Properties.Settings.Default.AsioDriverName;
            _originalUseAsio = Properties.Settings.Default.UseAsio;
            _originalAutoSave = Properties.Settings.Default.AutoSaveEnabled;
            _originalAutoSaveInterval = Properties.Settings.Default.AutoSaveInterval;
            _originalDefaultTempo = Properties.Settings.Default.DefaultTempo;
            _originalPreCount = Properties.Settings.Default.PreCountEnabled;

            // Устройства
            LoadDevices();

            // Сохранение проекта
            AutoSaveCheckBox.IsChecked = _originalAutoSave;
            AutoSaveIntervalTextBox.Text = _originalAutoSaveInterval.ToString();

            // Метроном
            DefaultTempoTextBox.Text = _originalDefaultTempo.ToString();
            PreCountCheckBox.IsChecked = _originalPreCount;
        }

        private void LoadDevices()
        {
            // Устройства ввода через MMDevice API
            InputDeviceComboBox.Items.Clear();
            var enumerator = new MMDeviceEnumerator();
            var captureDevices = enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active);
            var waveInDeviceMap = new Dictionary<string, int>();

            // Сопоставляем устройства MMDevice с WaveIn
            for (int i = 0; i < WaveIn.DeviceCount; i++)
            {
                var waveInCaps = WaveIn.GetCapabilities(i);
                waveInDeviceMap[waveInCaps.ProductName] = i;
            }

            for (int i = 0; i < captureDevices.Count; i++)
            {
                var device = captureDevices[i];
                string deviceName = device.FriendlyName; // Полное имя устройства
                Debug.WriteLine($"MMDevice {i}: '{deviceName}', Length: {deviceName.Length}");

                // Находим соответствующий индекс WaveIn
                int waveInIndex = -1;
                var waveInCaps = WaveIn.GetCapabilities(i); // Предполагаем, что индексы совпадают
                if (waveInDeviceMap.TryGetValue(waveInCaps.ProductName, out int index))
                {
                    waveInIndex = index;
                }
                else
                {
                    // Если точное совпадение не найдено, используем индекс по порядку
                    waveInIndex = i < WaveIn.DeviceCount ? i : -1;
                }

                // Добавляем устройство с именем и индексом
                InputDeviceComboBox.Items.Add(new DeviceItem { DisplayName = deviceName, WaveInIndex = waveInIndex });
            }

            // Устанавливаем выбранное устройство
            InputDeviceComboBox.SelectedIndex = _originalInputDeviceIndex >= 0 && _originalInputDeviceIndex < captureDevices.Count ? _originalInputDeviceIndex : 0;

            // Устройства вывода
            OutputDeviceComboBox.Items.Clear();
            for (int i = 0; i < WaveOut.DeviceCount; i++)
            {
                var capabilities = WaveOut.GetCapabilities(i);
                OutputDeviceComboBox.Items.Add(capabilities.ProductName);
            }
            OutputDeviceComboBox.SelectedIndex = _originalOutputDeviceIndex >= 0 && _originalOutputDeviceIndex < WaveOut.DeviceCount ? _originalOutputDeviceIndex : 0;

            // ASIO драйверы
            AsioDriverComboBox.Items.Clear();
            foreach (var driverName in AsioOut.GetDriverNames())
            {
                AsioDriverComboBox.Items.Add(driverName);
            }
            AsioDriverComboBox.SelectedItem = _originalAsioDriverName;
            UseAsioCheckBox.IsChecked = _originalUseAsio;
            AsioDriverComboBox.IsEnabled = _originalUseAsio;
        }

        private void InputDeviceComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (InputDeviceComboBox.SelectedItem is DeviceItem selectedDevice && selectedDevice.WaveInIndex >= 0)
            {
                // Используем selectedDevice.WaveInIndex для настройки WaveIn
                Debug.WriteLine($"Selected WaveIn device index: {selectedDevice.WaveInIndex}");
                // Здесь можно обновить настройки аудио
                ProjectCreateWindow.SelectedInputDeviceIndex = InputDeviceComboBox.SelectedIndex;
            }
        }

        // Вспомогательный класс для хранения имени и индекса устройства
        private class DeviceItem
        {
            public string DisplayName { get; set; }
            public int WaveInIndex { get; set; }

            public override string ToString() => DisplayName;
        }




        //private void LoadDevices()
        //{
        //    // Устройства ввода
        //    InputDeviceComboBox.Items.Clear();
        //    for (int i = 0; i < WaveIn.DeviceCount; i++)
        //    {
        //        var capabilities = WaveIn.GetCapabilities(i);
        //        InputDeviceComboBox.Items.Add(capabilities.ProductName);
        //        MessageBox.Show(capabilities.ProductName + $"\n{capabilities.ProductName.Length} символов");
        //    }
        //    InputDeviceComboBox.SelectedIndex = _originalInputDeviceIndex >= 0 && _originalInputDeviceIndex < WaveIn.DeviceCount ? _originalInputDeviceIndex : 0;

        //    // Устройства вывода
        //    OutputDeviceComboBox.Items.Clear();
        //    for (int i = 0; i < WaveOut.DeviceCount; i++)
        //    {
        //        var capabilities = WaveOut.GetCapabilities(i);
        //        OutputDeviceComboBox.Items.Add(capabilities.ProductName);
        //    }
        //    OutputDeviceComboBox.SelectedIndex = _originalOutputDeviceIndex >= 0 && _originalOutputDeviceIndex < WaveOut.DeviceCount ? _originalOutputDeviceIndex : 0;

        //    // ASIO драйверы
        //    AsioDriverComboBox.Items.Clear();
        //    foreach (var driverName in AsioOut.GetDriverNames())
        //    {
        //        AsioDriverComboBox.Items.Add(driverName);
        //    }
        //    AsioDriverComboBox.SelectedItem = _originalAsioDriverName;
        //    UseAsioCheckBox.IsChecked = _originalUseAsio;
        //    AsioDriverComboBox.IsEnabled = _originalUseAsio;
        //}
        //private void InputDeviceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (InputDeviceComboBox.SelectedIndex >= 0)
        //    {
        //        ProjectCreateWindow.SelectedInputDeviceIndex = InputDeviceComboBox.SelectedIndex;
        //    }
        //}

        private void OutputDeviceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OutputDeviceComboBox.SelectedIndex >= 0 && !(bool)UseAsioCheckBox.IsChecked)
            {
                ProjectCreateWindow.SelectedOutputDeviceIndex = OutputDeviceComboBox.SelectedIndex;
                ProjectCreateWindow.UseAsio = false;
            }
        }
        private void UseAsioCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            AsioDriverComboBox.IsEnabled = true;
            if (AsioDriverComboBox.SelectedItem != null)
            {
                ProjectCreateWindow.UseAsio = true;
                ProjectCreateWindow.AsioDriverName = AsioDriverComboBox.SelectedItem.ToString();
            }
        }

        private void UseAsioCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            AsioDriverComboBox.IsEnabled = false;
            ProjectCreateWindow.UseAsio = false;
            ProjectCreateWindow.AsioDriverName = null;
            if (OutputDeviceComboBox.SelectedIndex >= 0)
            {
                ProjectCreateWindow.SelectedOutputDeviceIndex = OutputDeviceComboBox.SelectedIndex;
            }
        }
        private void AsioDriverComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AsioDriverComboBox.SelectedItem != null)
            {
                ProjectCreateWindow.UseAsio = true;
                ProjectCreateWindow.AsioDriverName = AsioDriverComboBox.SelectedItem.ToString();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация настроек
            if (!ValidateSettings())
            {
                MessageBox.Show("Пожалуйста, исправьте ошибки в настройках.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Сохранение настроек
            //Properties.Settings.Default.InputDeviceIndex = ProjectCreateWindow.SelectedInputDeviceIndex;
            //Properties.Settings.Default.OutputDeviceIndex = ProjectCreateWindow.SelectedOutputDeviceIndex;
            //Properties.Settings.Default.UseAsio = ProjectCreateWindow.UseAsio;
            //Properties.Settings.Default.AsioDriverName = ProjectCreateWindow.AsioDriverName;
            Properties.Settings.Default.InputDeviceIndex = InputDeviceComboBox.SelectedItem is DeviceItem inputDevice ? inputDevice.WaveInIndex : 0;
            Properties.Settings.Default.OutputDeviceIndex = OutputDeviceComboBox.SelectedIndex;
            Properties.Settings.Default.AsioDriverName = AsioDriverComboBox.SelectedItem?.ToString();
            Properties.Settings.Default.UseAsio = UseAsioCheckBox.IsChecked == true;
            Properties.Settings.Default.AutoSaveEnabled = AutoSaveCheckBox.IsChecked == true;
            Properties.Settings.Default.AutoSaveInterval = int.Parse(AutoSaveIntervalTextBox.Text);
            Properties.Settings.Default.DefaultTempo = int.Parse(DefaultTempoTextBox.Text);
            Properties.Settings.Default.PreCountEnabled = PreCountCheckBox.IsChecked == true;


            Properties.Settings.Default.Save();
            DialogResult = true;
            Close();
        }
        private bool ValidateSettings()
        {
            // Валидация интервала автосохранения
            if (AutoSaveCheckBox.IsChecked == true)
            {
                if (!int.TryParse(AutoSaveIntervalTextBox.Text, out int interval) || interval < 1 || interval > 60)
                {
                    MessageBox.Show("Интервал автосохранения должен быть числом от 1 до 60 минут.");
                    return false;
                }
            }

            // Валидация темпа метронома
            if (!int.TryParse(DefaultTempoTextBox.Text, out int tempo) || tempo < 40 || tempo > 240)
            {
                MessageBox.Show("Темп метронома должен быть числом от 40 до 240 BPM.");
                return false;
            }

            return true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // Восстанавливаем исходные настройки
            //ProjectCreateWindow.SelectedInputDeviceIndex = _originalInputDeviceIndex;
            //ProjectCreateWindow.SelectedOutputDeviceIndex = _originalOutputDeviceIndex;
            //ProjectCreateWindow.UseAsio = _originalUseAsio;
            //ProjectCreateWindow.AsioDriverName = _originalAsioDriverName;
            DialogResult = false;
            Close();
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button clickedButton && clickedButton.Tag is string gridName)
            {
                // Сбрасываем стиль предыдущей кнопки
                _currentMenuButton.Style = (Style)FindResource("MenuButton");

                // Устанавливаем стиль для текущей кнопки
                clickedButton.Style = (Style)FindResource("SelectedMenuButton");
                _currentMenuButton = clickedButton;

                // Переключаем видимость Grid
                DevicesGrid.Visibility = gridName == "DevicesGrid" ? Visibility.Visible : Visibility.Collapsed;
                ProjectSaveGrid.Visibility = gridName == "ProjectSaveGrid" ? Visibility.Visible : Visibility.Collapsed;
                MetronomeGrid.Visibility = gridName == "MetronomeGrid" ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}
