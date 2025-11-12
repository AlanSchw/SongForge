using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SongForge.Models
{
    public class Instrument
    {
        public string Name { get; set; }
        public string ImagePath { get; set; }

        public Instrument(string name, string imagePath)
        {
            Name = name;
            ImagePath = imagePath;
        }
    }
}
