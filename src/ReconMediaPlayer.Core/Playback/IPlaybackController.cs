using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Xml.Linq;

namespace ReconMediaPlayer.Core.Playback
{
    public interface IPlaybackController : INotifyPropertyChanged
    {
        void Play(string path);
        void Pause();
        void Stop();
        void Seek(TimeSpan position);
        event EventHandler<TimeSpan> PositionChanged;
        event EventHandler PlaybackEnded;
        TimeSpan Position { get; }
        TimeSpan Duration { get; }
        bool IsPlaying { get; }
        MediaTrack CurrentTrack { get; }
    }

    public record MediaTrack
    {
        public string FilePath { get; init; }
        public string Title { get; init; }
        public string Artist { get; init; }
        public string Album { get; init; }
        public TimeSpan Duration { get; init; }
        public MediaMediaType MediaType { get; init; }
    }

    public enum MediaMediaType
    {
        Audio,
        Video,
        OpticalDisc
    }

    public class PlaybackController : IPlaybackController, IDisposable
    {
        private readonly MediaTrack _currentTrack;
        private Timer _positionTimer;
        private Process _playerProcess;
        private CancellationTokenSource _cancellationTokenSource;

        public PlaybackController(MediaTrack currentTrack)
        {
            _currentTrack = currentTrack;
            _positionTimer = new Timer(1000);
            _positionTimer.Elapsed += OnPositionTimerElapsed;
            _positionTimer.AutoReset = true;
            _positionTimer.Enabled = false;
            _cancellationTokenSource = new CancellationTokenSource();
        }

        public event EventHandler<TimeSpan> PositionChanged;
        public event EventHandler PlaybackEnded;

        public TimeSpan Position { get; private set; }
        public TimeSpan Duration => _currentTrack.Duration;
        public bool IsPlaying { get; private set; }
        public MediaTrack CurrentTrack => _currentTrack;

        public void Play(string path)
        {
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                _currentTrack = new MediaTrack { FilePath = path };
                Position = TimeSpan.Zero;
                IsPlaying = true;
                StartPlayback(path);
                _positionTimer.Start();
            }
            else
            {
                throw new FileNotFoundException("The specified file was not found.");
            }
        }

        public void Pause()
        {
            if (IsPlaying)
            {
                IsPlaying = false;
                _playerProcess?.Kill();
            }
        }

        public void Stop()
        {
            Pause();
            _positionTimer.Stop();
            Position = TimeSpan.Zero;
        }

        public void Seek(TimeSpan position)
        {
            if (IsPlaying && position >= TimeSpan.Zero && position <= Duration)
            {
                _playerProcess?.Kill();
                StartPlayback(_currentTrack.FilePath);
                Position = position;
            }
        }

        private void StartPlayback(string path)
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true,
                CreateNoWindow = true
            };

            _playerProcess = Process.Start(processInfo);
            _playerProcess.EnableRaisingEvents = true;
            _playerProcess.Exited += OnPlayerProcessExited;
        }

        private void OnPositionTimerElapsed(object sender, ElapsedEventArgs e)
        {
            Position += TimeSpan.FromSeconds(1);
            PositionChanged?.Invoke(this, Position);
        }

        private void OnPlayerProcessExited(object sender, EventArgs e)
        {
            IsPlaying = false;
            _positionTimer.Stop();
            PlaybackEnded?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            _cancellationTokenSource.Cancel();
            _playerProcess?.Kill();
            _positionTimer?.Stop();
            _positionTimer?.Dispose();
        }
    }
}