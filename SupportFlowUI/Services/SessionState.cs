namespace SupportFlowUI.Services;

/// <summary>Per-circuit login state. Lives in server memory, so a full browser refresh signs the user out.</summary>
public class SessionState
{
    public event Action? Changed;

    public string? Token { get; private set; }
    public int UserId { get; private set; }
    public string? Name { get; private set; }
    public string? Role { get; private set; }
    public bool LoggedIn => !string.IsNullOrWhiteSpace(Token);

    public void Set(string token, int userId, string name, string role)
    {
        Token = token; UserId = userId; Name = name; Role = role;
        Changed?.Invoke();
    }

    public void Clear()
    {
        Token = null; Name = null; Role = null; UserId = 0;
        Changed?.Invoke();
    }
}
