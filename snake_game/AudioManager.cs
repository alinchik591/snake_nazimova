using System;
using System.IO;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Media;

namespace snake_game
{
    /// <summary>
    /// Управляет звуковыми эффектами и фоновой музыкой. 
    /// Использует SoundPlayer для коротких звуков и MediaPlayer для непрерывной музыки.
    /// </summary>
    public class AudioManager : IDisposable
    {
        private SoundPlayer _eat;
        private SoundPlayer _bonus;
        private SoundPlayer _crash;
        private MediaPlayer _music;
        private double _volume = 0.5;

        /// <summary>
        /// Громкость звука (от 0.0 до 1.0).
        /// </summary>
        public double Volume
        {
            get => _volume;
            set
            {
                if (value < 0 || value > 1) return;
                _volume = value;
                if (_music != null) _music.Volume = _volume;
            }
        }

        /// <summary>
        /// Загружает звуковые файлы из папки Sound.
        /// </summary>
        public void Initialize()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sound");

                if (File.Exists(Path.Combine(path, "eat.wav"))) _eat = new SoundPlayer(Path.Combine(path, "eat.wav"));
                if (File.Exists(Path.Combine(path, "ding.wav"))) _bonus = new SoundPlayer(Path.Combine(path, "ding.wav"));
                if (File.Exists(Path.Combine(path, "crash.wav"))) _crash = new SoundPlayer(Path.Combine(path, "crash.wav"));

                string musicPath = Path.Combine(path, "music.wav");
                if (File.Exists(musicPath))
                {
                    _music = new MediaPlayer();
                    _music.Open(new Uri(musicPath));
                    _music.MediaEnded += (s, e) =>
                    {
                        _music.Position = TimeSpan.Zero;
                        _music.Play();
                    };
                    _music.Volume = _volume;
                }
            }
            catch { }
        }

        /// <summary>
        /// Воспроизводит звук поедания обычной еды.
        /// </summary>
        public void PlayEat()
        {
            if (_eat != null && _volume > 0.01)
                Task.Run(() => { try { _eat.Play(); } catch { } });
        }

        /// <summary>
        /// Воспроизводит звук получения бонуса.
        /// </summary>
        public void PlayBonus()
        {
            if (_bonus != null && _volume > 0.01)
                Task.Run(() => { try { _bonus.Play(); } catch { } });
        }

        /// <summary>
        /// Воспроизводит звук столкновения (проигрыша).
        /// </summary>
        public void PlayCrash()
        {
            if (_crash != null && _volume > 0.01)
                Task.Run(() => { try { _crash.Play(); } catch { } });
        }

        /// <summary>
        /// Запускает фоновую музыку.
        /// </summary>
        public void StartMusic()
        {
            try
            {
                if (_music != null)
                {
                    _music.Volume = _volume;
                    _music.Play();
                }
            }
            catch { }
        }

        /// <summary>
        /// Ставит фоновую музыку на паузу.
        /// </summary>
        public void StopMusic()
        {
            try { _music?.Pause(); } catch { }
        }

        /// <summary>
        /// Освобождает ресурсы.
        /// </summary>
        public void Dispose()
        {
            _eat?.Dispose();
            _bonus?.Dispose();
            _crash?.Dispose();
            _music?.Close();
        }
    }
}