using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SupportFlowUI.Services;

/// <summary>Typed HttpClient wrapper around the SupportFlow API. Methods returning string? give null on success, or an error message.</summary>
public class ApiClient(HttpClient http, SessionState session)
{
    const string Unreachable = "Cannot reach the API. Make sure SupportFlowApi is running.";

    void Auth() =>
        http.DefaultRequestHeaders.Authorization = session.Token == null ? null : new AuthenticationHeaderValue("Bearer", session.Token);

    async Task<string?> Send(Func<Task<HttpResponseMessage>> call)
    {
        Auth();
        try
        {
            using var r = await call();
            return r.IsSuccessStatusCode ? null : await ErrorText(r);
        }
        catch (HttpRequestException) { return Unreachable; }
        catch (TaskCanceledException) { return "The request timed out."; }
    }

    static async Task<string> ErrorText(HttpResponseMessage r)
    {
        var fallback = $"Request failed ({(int)r.StatusCode}).";
        if (r.StatusCode == HttpStatusCode.Unauthorized) return "Your session has expired. Please log in again.";
        if (r.StatusCode == HttpStatusCode.Forbidden) return "You are not allowed to do that.";
        var body = (await r.Content.ReadAsStringAsync()).Trim();
        if (string.IsNullOrEmpty(body)) return fallback;
        if (body.StartsWith('{'))
        {
            try
            {
                using var d = JsonDocument.Parse(body);
                if (d.RootElement.TryGetProperty("error", out var e) && e.ValueKind == JsonValueKind.String) return e.GetString() ?? fallback;
                if (d.RootElement.TryGetProperty("errors", out var errs) && errs.ValueKind == JsonValueKind.Object)
                    foreach (var p in errs.EnumerateObject())
                        foreach (var m in p.Value.EnumerateArray())
                            return m.GetString() ?? fallback;
            }
            catch (JsonException) { }
            return fallback;
        }
        return body.Trim('"');
    }

    // ---- auth ----
    public async Task<AuthDto?> Login(string email, string password)
    {
        var r = await http.PostAsJsonAsync("api/auth/login", new { email, password });
        if (!r.IsSuccessStatusCode) return null;
        var a = await r.Content.ReadFromJsonAsync<AuthDto>();
        if (a != null) session.Set(a.token, a.userId, a.fullName, a.role);
        return a;
    }

    public async Task<string?> Register(string fullName, string email, string password)
    {
        try
        {
            var r = await http.PostAsJsonAsync("api/auth/register", new { fullName, email, password });
            if (!r.IsSuccessStatusCode) return await ErrorText(r);
            var a = await r.Content.ReadFromJsonAsync<AuthDto>();
            if (a == null) return "Registration failed.";
            session.Set(a.token, a.userId, a.fullName, a.role);
            return null;
        }
        catch (HttpRequestException) { return Unreachable; }
    }

    // ---- tickets ----
    public async Task<List<TicketDto>> Tickets()
    {
        Auth();
        return await http.GetFromJsonAsync<List<TicketDto>>("api/tickets") ?? new();
    }

    /// <summary>Returns null when the ticket does not exist or the user may not see it.</summary>
    public async Task<TicketDto?> Ticket(int id)
    {
        Auth();
        var r = await http.GetAsync($"api/tickets/{id}");
        if (r.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden) return null;
        r.EnsureSuccessStatusCode();
        return await r.Content.ReadFromJsonAsync<TicketDto>();
    }

    public async Task<List<DepartmentDto>> Departments()
    {
        Auth();
        return await http.GetFromJsonAsync<List<DepartmentDto>>("api/departments") ?? new();
    }

    public Task<string?> CreateTicket(string subject, string description, int departmentId) =>
        Send(() => http.PostAsJsonAsync("api/tickets", new { subject, description, departmentId }));

    public Task<string?> UpdateTicket(int id, string subject, string description) =>
        Send(() => http.PutAsJsonAsync($"api/tickets/{id}", new { subject, description }));

    public Task<string?> DeleteTicket(int id) => Send(() => http.DeleteAsync($"api/tickets/{id}"));
    public Task<string?> UpdateStatus(int id, string status) => Send(() => http.PutAsJsonAsync($"api/tickets/{id}/status", new { status }));
    public Task<string?> UpdatePriority(int id, string priority) => Send(() => http.PutAsJsonAsync($"api/tickets/{id}/priority", new { priority }));
    public Task<string?> Assign(int id, int agentId) => Send(() => http.PutAsJsonAsync($"api/tickets/{id}/assign", new { agentId }));

    public async Task<(DraftDto? Result, string? Error)> Draft(int id)
    {
        Auth();
        try
        {
            using var r = await http.PostAsync($"api/tickets/{id}/draft", null);
            if (!r.IsSuccessStatusCode) return (null, await ErrorText(r));
            return (await r.Content.ReadFromJsonAsync<DraftDto>(), null);
        }
        catch (HttpRequestException) { return (null, Unreachable); }
        catch (TaskCanceledException) { return (null, "The request timed out."); }
    }

    // ---- messages ----
    public Task<string?> SendMessage(int id, string text, bool isAiDraft = false) =>
        Send(() => http.PostAsJsonAsync($"api/tickets/{id}/messages", new { messageContent = text, isAIDraft = isAiDraft }));

    public async Task<List<MessageDto>> Messages(int id)
    {
        Auth();
        return await http.GetFromJsonAsync<List<MessageDto>>($"api/tickets/{id}/messages") ?? new();
    }

    // ---- admin ----
    public async Task<List<AdminUserDto>> AdminUsers()
    {
        Auth();
        return await http.GetFromJsonAsync<List<AdminUserDto>>("api/admin/users") ?? new();
    }

    public async Task<List<AgentDto>> Agents()
    {
        Auth();
        return await http.GetFromJsonAsync<List<AgentDto>>("api/admin/agents") ?? new();
    }

    public Task<string?> SetRole(int userId, string role) => Send(() => http.PutAsJsonAsync($"api/admin/users/{userId}/role", new { role }));
    public Task<string?> CreateAgent(string fullName, string email, string password) =>
        Send(() => http.PostAsJsonAsync("api/auth/agents", new { fullName, email, password }));
    public Task<string?> AddDepartment(string name, string description) =>
        Send(() => http.PostAsJsonAsync("api/admin/departments", new { departmentName = name, description }));
}

public class AuthDto { public string token { get; set; } = ""; public int userId { get; set; } public string fullName { get; set; } = ""; public string email { get; set; } = ""; public string role { get; set; } = ""; }
public class TicketDto
{
    public int ticketId { get; set; } public string subject { get; set; } = ""; public string description { get; set; } = "";
    public string category { get; set; } = ""; public string priority { get; set; } = ""; public string status { get; set; } = "";
    public int customerId { get; set; } public string customerName { get; set; } = "";
    public int? assignedAgentId { get; set; } public string? assignedAgentName { get; set; }
    public int departmentId { get; set; } public string departmentName { get; set; } = "";
    public string? aiSummary { get; set; } public string? aiDraftResponse { get; set; }
    public DateTime dateCreated { get; set; } public DateTime dateUpdated { get; set; }
}
public class DepartmentDto { public int departmentId { get; set; } public string departmentName { get; set; } = ""; public string description { get; set; } = ""; }
public class DraftDto { public string analysis { get; set; } = ""; public string? summary { get; set; } public string draft { get; set; } = ""; public string? department { get; set; } public string? priority { get; set; } }
public class AdminUserDto { public int userId { get; set; } public string fullName { get; set; } = ""; public string email { get; set; } = ""; public string role { get; set; } = ""; public DateTime dateCreated { get; set; } }
public class AgentDto { public int userId { get; set; } public string fullName { get; set; } = ""; public string email { get; set; } = ""; }
public class MessageDto
{
    public int messageId { get; set; } public int ticketId { get; set; } public int senderId { get; set; }
    public string senderName { get; set; } = ""; public string messageContent { get; set; } = "";
    public bool isAIDraft { get; set; } public DateTime dateSent { get; set; }
}
