using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using ReconMediaPlayer.App.ViewModels;
using ReconMediaPlayer.Core.Playback;

namespace ReconMediaPlayer.App.Views;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _hideControls = new() { Interval = TimeSpan.FromSeconds(3) };
    private readonly PlayerEngine _engine;
    private WindowState _before = WindowState.Normal;

    public MainViewModel Model { get; }

    public MainWindow() : this(new PlayerEngine())
    {
    }

    public MainWindow(PlayerEngine engine)
    {
        InitializeComponent();
        _engine = engine;
        Model = new MainViewModel(engine);
        DataContext = Model;

        Video.Attach(engine);
        Video.FrameShown += () => Model.HasPicture = true;
        Model.PropertyChanged += OnModelChanged;

        OpenFileButton.Click += OpenFiles;
        OpenFolderButton.Click += OpenFolder;
        FullScreenButton.Click += (_, _) => ToggleFullScreen();
        Stage.DoubleTapped += (_, _) => ToggleFullScreen();
        AddHandler(DragDrop.DropEvent, OnDrop);
        AddHandler(DragDrop.DragOverEvent, (_, e) =>
            e.DragEffects = e.DataTransfer.Contains(DataFormat.File) ? DragDropEffects.Copy : DragDropEffects.None);

        PointerMoved += (_, _) => ShowControls();
        _hideControls.Tick += (_, _) =>
        {
            if (!IsFullScreen || Controls.IsPointerOver || !Model.IsPlaying) return;
            Controls.IsVisible = false;
            _hideControls.Stop();
        };
        Closed += (_, _) =>
        {
            _hideControls.Stop();
            _engine.Dispose();
        };
    }

    public bool IsFullScreen => WindowState == WindowState.FullScreen;

    public void ToggleFullScreen()
    {
        var enter = !IsFullScreen;
        if (enter) _before = WindowState;
        WindowState = enter ? WindowState.FullScreen : _before;

        // In full screen the picture takes the whole window and the controls lie on top of it.
        TopBar.IsVisible = !enter;
        Grid.SetRow(Stage, enter ? 0 : 1);
        Grid.SetRowSpan(Stage, enter ? 3 : 1);
        Controls.VerticalAlignment = VerticalAlignment.Bottom;
        ShowControls();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape && IsFullScreen)
        {
            ToggleFullScreen();
            e.Handled = true;
        }
        base.OnKeyDown(e);
    }

    private void ShowControls()
    {
        Controls.IsVisible = true;
        _hideControls.Stop();
        if (IsFullScreen) _hideControls.Start();
    }

    private void OnModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.HasPicture) && !Model.HasPicture) Video.Clear();
        if (e.PropertyName == nameof(MainViewModel.Title)) Title = $"{Model.Title} - Recon Media Player";
    }

    private async void OpenFiles(object? sender, RoutedEventArgs e)
    {
        var picked = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open",
            AllowMultiple = true,
            FileTypeFilter =
            [
                new FilePickerFileType("Sound and video") { Patterns = MediaFiles.Extensions.Select(x => "*" + x).ToList() },
                FilePickerFileTypes.All
            ]
        });
        OpenItems(picked);
    }

    private async void OpenFolder(object? sender, RoutedEventArgs e)
    {
        OpenItems(await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = "Open folder" }));
    }

    private void OnDrop(object? sender, DragEventArgs e) => OpenItems(e.DataTransfer.TryGetFiles() ?? []);

    private void OpenItems(IEnumerable<IStorageItem> items)
    {
        var paths = items.Select(i => i.TryGetLocalPath()).OfType<string>().ToList();
        if (paths.Count > 0) Model.Open(paths);
    }
}
