using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SongForge.Models
{
    public class KeyModel
    {
        public string NoteName { get; set; }
        public bool IsBlackKey { get; set; }
        public bool IsPianoRollKey { get; set; }
        public Thickness Margin { get; set; }
        public double PositionY { get; set; }
        public string KeyboardKeyHint { get; set; }
    }
}
