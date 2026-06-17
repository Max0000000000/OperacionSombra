using System;
using System.IO;
using System.Media;
using System.Threading;

namespace OperacionSombra.Core
{
    public static class SoundManager
    {
        private static SoundPlayer? ambientPlayer;
        private static readonly string ExitoWav = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "exito.wav");
        private static readonly string ErrorWav = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error.wav");
        private static readonly string AlarmaWav = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "alarma.wav");
        private static readonly string AmbienteWav = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ambiente.wav");

        static SoundManager()
        {
            try
            {
                GenerarEfectosWav();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al generar archivos de sonido: " + ex.Message);
            }
        }

        public static bool Muted { get; set; } = true;

        public static void PlayExito()
        {
            if (Muted) return;
            PlaySoundFile(ExitoWav, () =>
            {
                // Fallback tones
                Console.Beep(523, 100); // C5
                Console.Beep(659, 100); // E5
                Console.Beep(784, 150); // G5
            });
        }

        public static void PlayError()
        {
            if (Muted) return;
            PlaySoundFile(ErrorWav, () =>
            {
                // Fallback tones
                Console.Beep(180, 250);
                Console.Beep(150, 250);
            });
        }

        public static void PlayAlarma()
        {
            if (Muted) return;
            PlaySoundFile(AlarmaWav, () =>
            {
                // Fallback tones
                for (int i = 0; i < 3; i++)
                {
                    Console.Beep(880, 200);
                    Console.Beep(660, 200);
                }
            });
        }

        public static void PlayAmbiente()
        {
            if (Muted) return;
            try
            {
                if (File.Exists(AmbienteWav))
                {
                    if (ambientPlayer == null)
                    {
                        ambientPlayer = new SoundPlayer(AmbienteWav);
                    }
                    ambientPlayer.PlayLooping();
                }
                else
                {
                    // Fallback looping drone on a thread
                    ThreadPool.QueueUserWorkItem(_ =>
                    {
                        while (true)
                        {
                            try
                            {
                                Console.Beep(100, 1000);
                            }
                            catch { break; }
                        }
                    });
                }
            }
            catch
            {
                // Graceful fallback
            }
        }

        public static void StopAmbiente()
        {
            try
            {
                ambientPlayer?.Stop();
            }
            catch { }
        }

        private static void PlaySoundFile(string filePath, Action fallback)
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    if (File.Exists(filePath))
                    {
                        using (var player = new SoundPlayer(filePath))
                        {
                            player.PlaySync(); // Wait till finished on background thread
                        }
                    }
                    else
                    {
                        fallback();
                    }
                }
                catch
                {
                    try { fallback(); } catch { }
                }
            });
        }

        private static void GenerarEfectosWav()
        {
            if (!File.Exists(ExitoWav))
                GenerarSineWav(ExitoWav, new double[] { 523.25, 659.25, 783.99 }, 0.45); // Rising C-E-G chord

            if (!File.Exists(ErrorWav))
                GenerarSineWav(ErrorWav, new double[] { 180, 140 }, 0.4); // Descending low buzz

            if (!File.Exists(AlarmaWav))
                GenerarAlternatingWav(AlarmaWav, 800, 600, 1.2); // Alternating siren

            if (!File.Exists(AmbienteWav))
                GenerarDroneWav(AmbienteWav, 90, 4.0); // 4 seconds low drone
        }

        private static void GenerarSineWav(string filePath, double[] frecs, double duracionTotal)
        {
            int sampleRate = 8000;
            int numSamples = (int)(sampleRate * duracionTotal);
            byte[] wav = SetupWavHeader(numSamples, sampleRate);

            int segs = frecs.Length;
            int samplesPerSeg = numSamples / segs;

            for (int i = 0; i < numSamples; i++)
            {
                int segIdx = Math.Min(i / samplesPerSeg, segs - 1);
                double freq = frecs[segIdx];
                double t = (double)i / sampleRate;
                byte sample = (byte)(128 + 127 * Math.Sin(2.0 * Math.PI * freq * t));
                wav[44 + i] = sample;
            }

            File.WriteAllBytes(filePath, wav);
        }

        private static void GenerarAlternatingWav(string filePath, double f1, double f2, double duracionTotal)
        {
            int sampleRate = 8000;
            int numSamples = (int)(sampleRate * duracionTotal);
            byte[] wav = SetupWavHeader(numSamples, sampleRate);

            for (int i = 0; i < numSamples; i++)
            {
                double t = (double)i / sampleRate;
                double freq = (int)(t * 4) % 2 == 0 ? f1 : f2; // switch every 0.25s
                byte sample = (byte)(128 + 127 * Math.Sin(2.0 * Math.PI * freq * t));
                wav[44 + i] = sample;
            }

            File.WriteAllBytes(filePath, wav);
        }

        private static void GenerarDroneWav(string filePath, double baseFreq, double duracionTotal)
        {
            int sampleRate = 8000;
            int numSamples = (int)(sampleRate * duracionTotal);
            byte[] wav = SetupWavHeader(numSamples, sampleRate);

            for (int i = 0; i < numSamples; i++)
            {
                double t = (double)i / sampleRate;
                // Double oscillator (baseFreq + baseFreq * 1.01) creates beat drone frequency
                double val = 0.5 * Math.Sin(2.0 * Math.PI * baseFreq * t) + 
                             0.5 * Math.Sin(2.0 * Math.PI * (baseFreq * 1.02) * t);
                byte sample = (byte)(128 + 127 * val);
                wav[44 + i] = sample;
            }

            File.WriteAllBytes(filePath, wav);
        }

        private static byte[] SetupWavHeader(int numSamples, int sampleRate)
        {
            byte[] wav = new byte[44 + numSamples];
            
            // "RIFF"
            wav[0] = (byte)'R'; wav[1] = (byte)'I'; wav[2] = (byte)'F'; wav[3] = (byte)'F';
            BitConverter.GetBytes(36 + numSamples).CopyTo(wav, 4);
            // "WAVE"
            wav[8] = (byte)'W'; wav[9] = (byte)'A'; wav[10] = (byte)'V'; wav[11] = (byte)'E';
            // "fmt "
            wav[12] = (byte)'f'; wav[13] = (byte)'m'; wav[14] = (byte)'t'; wav[15] = (byte)' ';
            BitConverter.GetBytes(16).CopyTo(wav, 16);
            BitConverter.GetBytes((short)1).CopyTo(wav, 20); // PCM
            BitConverter.GetBytes((short)1).CopyTo(wav, 22); // Mono
            BitConverter.GetBytes(sampleRate).CopyTo(wav, 24);
            BitConverter.GetBytes(sampleRate).CopyTo(wav, 28); // ByteRate (SampleRate * 1)
            BitConverter.GetBytes((short)1).CopyTo(wav, 32); // BlockAlign
            BitConverter.GetBytes((short)8).CopyTo(wav, 34); // 8-bit
            // "data"
            wav[36] = (byte)'d'; wav[37] = (byte)'a'; wav[38] = (byte)'t'; wav[39] = (byte)'a';
            BitConverter.GetBytes(numSamples).CopyTo(wav, 40);

            return wav;
        }
    }
}
