using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ReconMediaPlayer.Core.Playback;
using System.Collections.ObjectModel;

namespace ReconMediaPlayer.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _currentTrackTitle = "No Media Loaded";

    [ObservableProperty]
    private string _currentArtist = "Recon Media Player v1.0";

    [ObservableProperty]
    private TimeSpan _position = TimeSpan.Zero;

    [ObservableProperty]
    private TimeSpan _duration = TimeSpan.Zero;

    [ObservableProperty]
    private double _volume = 80.0;

    [ObservableProperty]
    private bool _isPlaying = false;

    public ObservableCollection<MediaTrack> Playlist { get; } = [];

    [RelayCommand]
    private void PlayPause()
    {
        IsPlaying = !IsPlaying;
    }

    [RelayCommand]
    private void Stop()
    {
        IsPlaying = false;
        Position = TimeSpan.Zero;
    }

    [RelayCommand]
    private void NextTrack()
    {
        // Skip track logic
    }

    [RelayCommand]
    private void PreviousTrack()
    {
        // Previous track logic
    }
}
