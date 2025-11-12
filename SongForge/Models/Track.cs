using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SongForge.Models;

namespace SongForge.Models
{
    public class Track : INotifyPropertyChanged
    {
        private string _name;
        private string _instrument;
        private TimeSpan _duration;
        private string _filePath;
        private float _volume;
        private bool _isMuted;
        public ObservableCollection<TrackItem> TrackItems { get; set; } = new ObservableCollection<TrackItem>();

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        public string Instrument
        {
            get => _instrument;
            set { _instrument = value; OnPropertyChanged(nameof(Instrument)); }
        }

        public TimeSpan Duration
        {
            get => _duration;
            set { _duration = value; OnPropertyChanged(nameof(Duration)); }
        }

        public string FilePath
        {
            get => _filePath;
            set { _filePath = value; OnPropertyChanged(nameof(FilePath)); }
        }
        public float Volume
        {
            get => _volume;
            set { _volume = value; OnPropertyChanged(nameof(Volume)); }
        }

        public bool IsMuted
        {
            get => _isMuted;
            set { _isMuted = value; OnPropertyChanged(nameof(IsMuted)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
