namespace SupportFlowUI.Services;

public record ToastMessage(Guid Id, string Message, string Kind);

/// <summary>Shared (scoped) state service: any component can raise a toast; the Toasts component renders them.</summary>
public class ToastService
{
    readonly List<ToastMessage> _items = new();
    public event Action? Changed;

    public List<ToastMessage> Snapshot() { lock (_items) return _items.ToList(); }

    public void Success(string message) => Add(message, "success");
    public void Error(string message) => Add(message, "error");
    public void Info(string message) => Add(message, "info");

    void Add(string message, string kind)
    {
        var toast = new ToastMessage(Guid.NewGuid(), message, kind);
        lock (_items) _items.Add(toast);
        Changed?.Invoke();
        _ = Task.Run(async () => { await Task.Delay(4500); Dismiss(toast.Id); });
    }

    public void Dismiss(Guid id)
    {
        lock (_items) _items.RemoveAll(x => x.Id == id);
        Changed?.Invoke();
    }
}
