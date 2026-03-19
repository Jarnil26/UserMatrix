using UserManagementAPI.Services;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddSingleton<IUserService, UserService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Enable CORS for frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- CORRECT MIDDLEWARE ORDER AS PER INSTRUCTIONS ---
// 1. Error-handling middleware FIRST
app.UseMiddleware<ExceptionHandlerMiddleware>();

// 2. Authentication middleware NEXT
app.UseMiddleware<AuthMiddleware>();

// 3. Logging middleware LAST (in the pipeline, meaning it's the last added before other app logic)
app.UseMiddleware<LoggingMiddleware>();

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
