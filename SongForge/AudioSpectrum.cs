using NAudio.Dsp;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SongForge
{
    public class AudioSpectrum
    {
        private WaveInEvent waveIn;
        private Canvas canvas;
        private int bandCount = 4; // Можно настроить количество полос
        private float[] bandValues;

        public AudioSpectrum(Canvas spectrumCanvas)
        {
            canvas = spectrumCanvas;
            bandValues = new float[bandCount];

            waveIn = new WaveInEvent
            {
                WaveFormat = new WaveFormat(44100, 16, 1),
                BufferMilliseconds = 50 // Уменьшаем задержку для лучшего обновления
            };

            waveIn.DataAvailable += OnDataAvailable;
        }

        public void Start() => waveIn.StartRecording();
        public void Stop() => waveIn.StopRecording();

        private void OnDataAvailable(object sender, WaveInEventArgs e)
        {
            int fftSize = 1024; // Достаточно для качественного анализа
            Complex[] complexData = new Complex[fftSize];

            for (int i = 0; i < fftSize && i * 2 < e.Buffer.Length; i++)
            {
                complexData[i].X = BitConverter.ToInt16(e.Buffer, i * 2) / 32768f;
                complexData[i].Y = 0;
            }

            FastFourierTransform.FFT(true, (int)Math.Log(fftSize, 2), complexData);

            for (int i = 0; i < bandCount; i++)
            {
                int index = i * (fftSize / bandCount);
                bandValues[i] = Math.Abs(complexData[index].X);
            }

            UpdateSpectrum();
        }

        private void UpdateSpectrum()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                canvas.Children.Clear();
                double barWidth = canvas.Width / bandCount;

                for (int i = 0; i < bandCount; i++)
                {
                    double amplitude = Math.Max(10, bandValues[i] * 500); // Усиливаем чувствительность
                    amplitude = Math.Min(amplitude, canvas.Height);

                    Rectangle bar = new Rectangle
                    {
                        Width = barWidth - 5,
                        Height = amplitude,
                        Fill = new SolidColorBrush(Color.FromRgb(0, 180, 255)), // Цвет полос
                        VerticalAlignment = VerticalAlignment.Bottom
                    };

                    Canvas.SetLeft(bar, i * barWidth);
                    Canvas.SetBottom(bar, 0);
                    canvas.Children.Add(bar);
                }
            });
        }
    }
}
