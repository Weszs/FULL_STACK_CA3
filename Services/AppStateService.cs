namespace DriveNow.Services;

public sealed class AppStateService
{
    public event Action? Changed;

    public void NotifyDataChanged() => Changed?.Invoke();
}
