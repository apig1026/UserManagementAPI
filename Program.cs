using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware pipeline order (as per requirements):
// 1. Error-handling middleware first (catches exceptions from all downstream middleware)
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2. Authentication middleware next (validates tokens before reaching endpoints)
app.UseMiddleware<AuthenticationMiddleware>();

// 3. Logging middleware last (logs all requests/responses including auth failures)
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
