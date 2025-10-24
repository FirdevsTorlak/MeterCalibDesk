using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MeterCalibDesk.Data.Entities;
using MeterCalibDesk.Data.Repositories;

namespace MeterCalibDesk.UI;

public partial class MainViewModel : ObservableObject
{
    private readonly IMeterRepository _repo;

    public ObservableCollection<Meter> Meters { get; } = new();

    [ObservableProperty]
    private Meter? selectedMeter;

    private int? _currentRunId;

    // NEW: show current progress in the UI (0..100)
    [ObservableProperty]
    private double currentProgress;

    public bool CanCalibrate => SelectedMeter is not null;
    public bool HasRun => _currentRunId.HasValue;

    public MainViewModel(IMeterRepository repo)
    {
        _repo = repo;
        _ = LoadAsync();

        PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(SelectedMeter))
                OnPropertyChanged(nameof(CanCalibrate));
        };
    }

    private async Task LoadAsync()
    {
        var list = await _repo.ListAsync();
        Meters.Clear();
        foreach (var m in list) Meters.Add(m);
    }

    [RelayCommand]
    private async Task AddMeter()
    {
        var next = new Meter { SerialNumber = $"NEW-{System.DateTime.UtcNow.Ticks % 100000}", Type = "Gas" };
        var created = await _repo.AddAsync(next);
        Meters.Add(created);
    }

    [RelayCommand]
    private async Task StartCalibration()
    {
        if (SelectedMeter is null) return;
        var run = await _repo.StartCalibrationAsync(SelectedMeter.Id);
        _currentRunId = run.Id;
        CurrentProgress = 0;
        OnPropertyChanged(nameof(HasRun));
        await LoadAsync(); // refresh list so Status shows "Calibrating"
    }

    [RelayCommand]
    private async Task HalfProgress()
    {
        if (!_currentRunId.HasValue) return;
        var updated = await _repo.UpdateProgressAsync(_currentRunId.Value, 50.0);
        if (updated is not null) CurrentProgress = updated.Progress;
    }

    [RelayCommand]
    private async Task FinishPass()
    {
        if (!_currentRunId.HasValue) return;
        await _repo.FinishCalibrationAsync(_currentRunId.Value, true);
        _currentRunId = null;
        CurrentProgress = 100;
        OnPropertyChanged(nameof(HasRun));
        await LoadAsync(); // refresh list so Status goes back to "Idle"
    }

    [RelayCommand]
    private async Task FinishFail()
    {
        if (!_currentRunId.HasValue) return;
        await _repo.FinishCalibrationAsync(_currentRunId.Value, false);
        _currentRunId = null;
        CurrentProgress = 100;
        OnPropertyChanged(nameof(HasRun));
        await LoadAsync();
    }
}