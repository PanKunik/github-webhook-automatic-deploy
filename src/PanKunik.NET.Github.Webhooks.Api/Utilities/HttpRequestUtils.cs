using System.Text;

namespace PanKunik.NET.Github.Webhooks.Utilities;

public static class HttpRequestUtils
{
    public static async Task<string> EnableBufferingAndReturnRawBody(HttpRequest request)
    {
        request.EnableBuffering();
        
        using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
        var rawBody = await reader.ReadToEndAsync();
        request.Body.Position = 0; // reset pozycji
        
        return rawBody;
    }
}