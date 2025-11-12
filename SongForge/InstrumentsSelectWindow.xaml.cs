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
using System.Windows.Shapes;
using SongForge.Models;
//using NAudio.SoundFont;

namespace SongForge
{
    /// <summary>
    /// Логика взаимодействия для InstrumentsSelectWindow.xaml
    /// </summary>
    public partial class InstrumentsSelectWindow : Window
    {
        public string instrumentName = "";
        public string instrumentImagePath = "";
        private readonly List<Instrument> instruments;
        public Project project;
        public InstrumentsSelectWindow(Project project)
        {
            InitializeComponent();
            string path = "/Images/Instruments/";
            instruments = new List<Instrument>()
            {
                new Instrument("Recording",path + "icon-mic.png"),
                new Instrument("Synthesizer",path + "icon-synthesizer.png"),
                new Instrument("Drums",path + "icon-drum-set.png"),
                new Instrument("Electric guitar",path + "icon-electric-guitar.png"),
                new Instrument("Acoustic guitar",path + "icon-guitar.png"),
                new Instrument("Bass",path + "icon-bass.png")
            };
            ListView1.ItemsSource = instruments;
            this.project = project;
        }

        private void ListView1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListView1.SelectedItem is Instrument selectedInstrument)
            {
                instrumentName = selectedInstrument.Name;
                instrumentImagePath = "pack://application:,,," + selectedInstrument.ImagePath;
            }

            if (ListView1.SelectedIndex > 1)
            {
                // Открытие окна с инструментом
                MessageBox.Show("Данный музыкальный инструмент пока в находится на стадии разработки...", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            if (ListView1.SelectedIndex == 1)
            {
                PlaySynthesizerWindow playSynthesizerWindow = new PlaySynthesizerWindow(project);
                playSynthesizerWindow.Show();
            }
            Close();
        }
    }
}
