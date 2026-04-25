var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add Swagger for easy visual testing of the API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// -------------------------------------------------------------
// Custom Logging Middleware
// Logs the request method and path for each incoming request
// -------------------------------------------------------------
app.Use(async (context, next) =>
{
    // Retrieve the logger from the application services
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    
    // Log details about the incoming request
    logger.LogInformation("Incoming Request: {Method} {Path}", context.Request.Method, context.Request.Path);
    
    // Hand over control to the next middleware in the pipeline
    await next.Invoke();
});

app.UseAuthorization();

// Map the attributes on controllers to endpoints
app.MapControllers();

app.Run();
