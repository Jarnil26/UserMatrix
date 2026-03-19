namespace UserManagementAPI.Middleware
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthMiddleware> _logger;

        public AuthMiddleware(RequestDelegate next, ILogger<AuthMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Token-based authentication: Check for an 'Authorization' header.
            // In a real app, this would verify a JWT.
            if (!context.Request.Headers.ContainsKey("Authorization") || 
                !context.Request.Headers["Authorization"].ToString().StartsWith("Bearer "))
            {
                _logger.LogWarning("Unauthorized access attempt at {Path}", context.Request.Path);
                
                // Allow /api/users GET for demo, but secure everything else or just show 401
                if (context.Request.Method != "GET")
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsJsonAsync(new { error = "Unauthorized access. Valid token required." });
                    return;
                }
            }

            await _next(context);
        }
    }
}
