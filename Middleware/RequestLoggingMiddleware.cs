using System.Diagnostics;

namespace NoteManager.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _logsPath;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        private static readonly SemaphoreSlim _fileLock = new(1, 1);

        public RequestLoggingMiddleware(
            RequestDelegate next,
            IWebHostEnvironment environment,
            ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;

            _logsPath = Path.Combine(
                environment.ContentRootPath, "Logs");

            Directory.CreateDirectory(_logsPath);
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            bool requestFailed = false;

            try
            {
                await _next(context);
            }
            catch
            {
                requestFailed = true;
                throw;
            }
            finally
            {
                stopwatch.Stop();

                int statusCode = requestFailed
                    ? 500
                    : context.Response.StatusCode;

                string method = context.Request.Method;
                string path = context.Request.Path.ToUriComponent();

                string logEntry =
                    $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC] " +
                    $"{method} {path} | " +
                    $"Status: {statusCode} | " +
                    $"Duration: {stopwatch.ElapsedMilliseconds}ms";

                await WriteLogAsync(logEntry);
            }
        }

        private async Task WriteLogAsync(string logEntry)
        {
            string fileName =
                $"requests-{DateTime.UtcNow:yyyy-MM-dd}.log";

            string filePath = Path.Combine(_logsPath, fileName);

            await _fileLock.WaitAsync();

            try
            {
                await File.AppendAllTextAsync(
                    filePath,
                    logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to write request log.");
            }
            finally
            {
                _fileLock.Release();
            }
        }
    }
}