using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SongForge.Models
{
    public class MidiNote
    {
        public int Note { get; set; }
        public double StartTime { get; set; } // In seconds
        public double Duration { get; set; } // In seconds
        public double PositionX => StartTime * 50; // 1 second = 50 pixels
        public double PositionY => (127 - Note) * 30; // 1 note = 30 pixels
        public double DurationWidth => Duration * 50;
    }
}
