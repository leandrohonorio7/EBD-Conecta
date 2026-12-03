using System.Text.RegularExpressions;

namespace EBDConecta.Api.Middleware;

public sealed class ApiMetadataMiddleware(RequestDelegate next)
{
    private static readonly Regex SemanticVersion = new(
        @"^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)(?:-[0-9A-Za-z.-]+)?(?:\+[0-9A-Za-z.-]+)?$",
        RegexOptions.Compiled);

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        if (HttpMethods.IsOptions(context.Request.Method)
            || (HttpMethods.IsGet(context.Request.Method) && path.StartsWith("/api/v1/profile/photo/", StringComparison.OrdinalIgnoreCase))
            || !path.StartsWith("/api/v1/", StringComparison.OrdinalIgnoreCase)
            || path.Equals("/api/v1/health", StringComparison.OrdinalIgnoreCase)
            || path.Equals("/api/v1/meta", StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }

        var correlationId = GetRequiredHeader(context, "X-Correlation-Id");
        var deviceId = GetRequiredHeader(context, "X-Device-Id");
        var clientVersion = GetRequiredHeader(context, "X-Client-Version");
        var platform = GetRequiredHeader(context, "X-Platform");

        if (!Guid.TryParse(correlationId, out var parsedCorrelationId))
        {
            await WriteProblemAsync(context, 400, "correlation-id-invalido", "X-Correlation-Id deve ser um GUID válido.");
            return;
        }

        if (!Guid.TryParse(deviceId, out _))
        {
            await WriteProblemAsync(context, 400, "device-id-invalido", "X-Device-Id deve ser um GUID válido.");
            return;
        }

        if (!SemanticVersion.IsMatch(clientVersion))
        {
            await WriteProblemAsync(context, 400, "client-version-invalida", "X-Client-Version deve usar SemVer válido.");
            return;
        }

        if (!platform.Equals("web", StringComparison.OrdinalIgnoreCase)
            && !platform.Equals("android", StringComparison.OrdinalIgnoreCase)
            && !platform.Equals("ios", StringComparison.OrdinalIgnoreCase))
        {
            await WriteProblemAsync(context, 400, "platform-invalida", "X-Platform deve ser web, android ou ios.");
            return;
        }

        var authSessionPath = path.StartsWith("/api/v1/auth/", StringComparison.OrdinalIgnoreCase);
        if (!authSessionPath && context.Request.Method is "POST" or "PUT" or "PATCH" or "DELETE")
        {
            var idempotencyKey = context.Request.Headers["Idempotency-Key"].ToString();
            if (!Guid.TryParse(idempotencyKey, out _))
            {
                await WriteProblemAsync(context, 400, "idempotency-key-obrigatoria", "Idempotency-Key deve ser um GUID válido em mutações.");
                return;
            }
        }

        context.Items["CorrelationId"] = parsedCorrelationId;
        context.Response.Headers["X-Correlation-Id"] = parsedCorrelationId.ToString();

        await next(context);
    }

    private static string GetRequiredHeader(HttpContext context, string name)
        => context.Request.Headers[name].ToString().Trim();

    private static async Task WriteProblemAsync(HttpContext context, int status, string code, string detail)
    {
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(new
        {
            type = $"https://api.leoapp.cloud/problems/{code}",
            title = "Requisição inválida",
            status,
            detail,
            code,
            traceId = context.TraceIdentifier
        });
    }
}
