using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PanKunik.NET.Github.Webhooks.Configuration;
using PanKunik.NET.Github.Webhooks.Contract;
using PanKunik.NET.Github.Webhooks.Utilities;

namespace PanKunik.NET.Github.Webhooks.Controllers;

[Route("api/webhook-github")]
public class WebhookGithubController
    : ControllerBase
{
    [HttpPost("deploy")]
    public async Task<IResult> TriggerDeploy(
        [FromServices] IOptions<AuthorizationOptions> authorizationOptions,
        [FromServices] IOptions<ApplicationOptions> applicationOptions    
    )
    {
        var request = HttpContext.Request;
        var githubSignature = request.Headers["X-Hub-Signature-256"].FirstOrDefault();
        
        if (string.IsNullOrEmpty(githubSignature))
            return Results.Unauthorized();
        
        var rawBody = await HttpRequestUtils.EnableBufferingAndReturnRawBody(request);
        var secretBytes = Encoding.UTF8.GetBytes(authorizationOptions.Value.ApplicationKey);
        var bodyBytes = Encoding.UTF8.GetBytes(rawBody);
        var computedSignature = HmacHelper.ComputeSignatureOfBody(secretBytes, bodyBytes);

        if (computedSignature != githubSignature)
            return Results.Unauthorized();

        var rootJson = JsonSerializer.Deserialize<GithubWebhookWorkflowJob>(rawBody, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        if (rootJson!.Action == "completed")
        {
            var fullFilename = Path.Combine(applicationOptions.Value.OutputPath, applicationOptions.Value.FileName);
            if (System.IO.File.Exists(fullFilename))
                return Results.Ok("Webhook verified - already has been triggered.");
            
            System.IO.File.Create(fullFilename);
            return Results.Ok("Webhook verified - deploy triggered.");
        }

        return Results.Ok("Webhook verified - nothing happened.");
    }
}