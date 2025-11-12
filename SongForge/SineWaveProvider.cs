using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SongForge
{
    public class SineWaveProvider : ISampleProvider
    {
        private readonly Dictionary<int, double> activeNotes = new Dictionary<int, double>();
        private readonly WaveFormat waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(44100, 1);
        private const double BaseFrequency = 440.0; // A4

        public WaveFormat WaveFormat => waveFormat;

        public void PlayNote(int midiNote, double duration = 0.25)
        {
            double frequency = BaseFrequency * Math.Pow(2, (midiNote - 69) / 12.0);
            activeNotes[midiNote] = frequency;
            if (duration > 0)
            {
                Task.Delay((int)(duration * 1000)).ContinueWith(_ => StopNote(midiNote));
            }
        }

        public void StopNote(int midiNote)
        {
            activeNotes.Remove(midiNote);
        }

        public void StopAll()
        {
            activeNotes.Clear();
        }

        public int Read(float[] buffer, int offset, int count)
        {
            for (int i = 0; i < count; i++)
            {
                double sample = 0;
                foreach (var frequency in activeNotes.Values)
                {
                    sample += 0.3 * Math.Sin(2 * Math.PI * frequency * (i + offset) / waveFormat.SampleRate);
                }
                buffer[offset + i] = (float)sample;
            }
            return count;
        }
    }
}
