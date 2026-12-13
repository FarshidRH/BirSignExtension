using System.Net;
using System.Text;
using System.Text.Json;
using MapIdeaHub.BirSign.SharedKernel.Dtos;
using MapIdeaHub.BirSign.SharedKernel.Services;

const string softwareId = "11111111-1111-1111-1111-111111111111";
const string roleId = "22222222-2222-2222-2222-222222222222";
const string entry = """{"id":"22222222-2222-2222-2222-222222222222","sourcePrimaryKey":"reviewer","name":"Reviewer","description":null}""";
int checks = 0;
void Check(bool condition, string label)
{
    if (!condition) throw new Exception("FAIL: " + label);
    ++checks;
    Console.WriteLine("PASS: " + label);
}

using var handler = new ScriptedHandler();
using var client = new HttpClient(handler);
var ids = new IdsService(client, "https://authority.test/", "https://api.test/", "app", "secret");
void Token()
{
    handler.Enqueue(async (request, ct) =>
    {
        Check(request.Method == HttpMethod.Post && request.RequestUri!.AbsolutePath == "/connect/token", "token route");
        var body = await request.Content!.ReadAsStringAsync(ct);
        Check(body.Contains("grant_type=client_credentials") && body.Contains("scope=send_roles_to_ids_scope") &&
              body.Contains("client_id=app") && body.Contains("client_secret=secret"), "client credentials and scope");
        return Reply(HttpStatusCode.OK, """{"access_token":"test-token"}""");
    });
}
void Bearer(HttpRequestMessage request) =>
    Check(request.Headers.Authorization?.Scheme == "Bearer" && request.Headers.Authorization.Parameter == "test-token", "Bearer header");
static HttpResponseMessage Reply(HttpStatusCode status, string content) =>
    new(status) { Content = new StringContent(content, Encoding.UTF8, "application/json") };

Token();
handler.Enqueue(async (request, ct) =>
{
    Bearer(request);
    Check(request.Method == HttpMethod.Post && request.RequestUri!.AbsolutePath == "/Api/ManageRolesApi/AddRoles", "add endpoint");
    Check(request.Content!.Headers.ContentType!.MediaType == "application/json", "JSON content type");
    using var json = JsonDocument.Parse(await request.Content.ReadAsStringAsync(ct));
    var role = json.RootElement.GetProperty("Roles")[0];
    Check(role.GetProperty("SourcePrimaryKey").GetString() == "reviewer" &&
          role.GetProperty("Name").GetString() == "Reviewer" &&
          !role.TryGetProperty("IsPublicForAll", out _), "private role request contract");
    return Reply(HttpStatusCode.OK, $$$"""{"isSuccess":true,"data":{"softwareId":"{{{softwareId}}}","softwareName":"App","added":[{{{entry}}}],"existing":["old"]}}""");
});
var added = await ids.AddRolesAsync(new AddSoftwareRolesRequest
{
    Roles = new List<NewSoftwareRole> { new() { SourcePrimaryKey = "reviewer", Name = "Reviewer" }, new() { SourcePrimaryKey = "old", Name = "Old" } }
});
Check(added.IsSuccess && added.Data.SoftwareId == Guid.Parse(softwareId) &&
      added.Data.Added.Single().Id == Guid.Parse(roleId) && added.Data.Existing.Single() == "old", "typed added/existing response");

Token();
handler.Enqueue((request, _) =>
{
    Bearer(request);
    Check(request.Method == HttpMethod.Get && request.RequestUri!.AbsolutePath == "/Api/ManageRolesApi/GetSoftwareRoles", "list endpoint");
    Check(request.RequestUri!.Query == "?page=2&search=" + Uri.EscapeDataString("نقش & +"), "page and encoded Unicode search");
    return Task.FromResult(Reply(HttpStatusCode.OK, $$$"""{"isSuccess":true,"data":{"softwareId":"{{{softwareId}}}","softwareName":"App","roles":[{{{entry}}}],"totalCount":26}}"""));
});
var page = await ids.GetSoftwareRolesAsync(2, " نقش & + ");
Check(page.IsSuccess && page.Data.TotalCount == 26 && page.Data.Roles.Single().SourcePrimaryKey == "reviewer", "typed paginated response");

foreach (var (status, body, expected) in new[]
{
    (HttpStatusCode.BadRequest, """{"isSuccess":false,"error":"DuplicateRoleKey"}""", "DuplicateRoleKey"),
    (HttpStatusCode.Forbidden, "", "403"),
    (HttpStatusCode.NotFound, "", "404"),
    (HttpStatusCode.BadRequest, """{"title":"Invalid request","errors":{"Roles":["Required"]}}""", "Roles: Required"),
    (HttpStatusCode.OK, """{"isSuccess":false,"error":"Rejected"}""", "Rejected"),
    (HttpStatusCode.OK, """{"unrelated":true}""", "Invalid BirSign"),
    (HttpStatusCode.OK, "not-json", "Invalid BirSign"),
    (HttpStatusCode.OK, "", "Invalid BirSign")
})
{
    Token();
    handler.Enqueue((_, _) => Task.FromResult(Reply(status, body)));
    var failure = await ids.GetSoftwareRolesAsync();
    Check(!failure.IsSuccess && failure.Error.Contains(expected), "failure: " + expected);
}

Token();
handler.Enqueue((request, _) =>
{
    Check(request.RequestUri!.Query == "?page=1", "default page without search");
    return Task.FromResult(Reply(HttpStatusCode.OK, $$$"""{"isSuccess":true,"data":{"softwareId":"{{{softwareId}}}","softwareName":"App","roles":[],"totalCount":0}}"""));
});
var empty = await ids.GetSoftwareRolesAsync();
Check(empty.IsSuccess && empty.Data.Roles.Count == 0 && empty.Data.TotalCount == 0, "valid empty catalogue");

handler.Enqueue((_, _) => Task.FromResult(Reply(HttpStatusCode.BadRequest, """{"error":"invalid_scope"}""")));
try { await ids.GetSoftwareRolesAsync(); throw new Exception("Expected token refusal"); }
catch (HttpRequestException e) { Check(e.Message.Contains("invalid_scope"), "token refusal preserves OAuth error"); }

using (var cts = new CancellationTokenSource())
{
    cts.Cancel();
    try { await ids.GetSoftwareRolesAsync(cancellationToken: cts.Token); throw new Exception("Expected cancellation"); }
    catch (OperationCanceledException) { Check(true, "pre-cancelled request"); }
}
Token();
handler.Enqueue(async (_, ct) =>
{
    await Task.Delay(Timeout.Infinite, ct);
    throw new Exception("Expected cancellation");
});
using (var cts = new CancellationTokenSource())
{
    cts.CancelAfter(250);
    try { await ids.GetSoftwareRolesAsync(cancellationToken: cts.Token); throw new Exception("Expected cancellation"); }
    catch (OperationCanceledException) { Check(true, "in-flight cancellation"); }
}

Token();
handler.Enqueue((request, _) =>
{
    Check(request.RequestUri!.AbsolutePath == "/Api/ManageRolesApi/SendRoles", "legacy endpoint unchanged");
    return Task.FromResult(Reply(HttpStatusCode.OK, """{"isSuccess":true,"data":"ok"}"""));
});
var legacy = await ids.SendRolesAsync(new RoleRequest());
Check(legacy.IsSuccess && legacy.Data == "ok", "legacy response unchanged");
Check(handler.Pending == 0, "all expected requests consumed");
Console.WriteLine($"All {checks} role catalogue checks passed.");

sealed class ScriptedHandler : HttpMessageHandler
{
    private readonly Queue<Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>> steps = new();
    public int Pending => steps.Count;
    public void Enqueue(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> step) => steps.Enqueue(step);
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        => steps.Dequeue()(request, cancellationToken);
}