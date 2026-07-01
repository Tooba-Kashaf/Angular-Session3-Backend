using TaskManager.Services;
using TaskManager.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Allow the Angular dev server to call this API
const string AngularCors = "AngularDev";
builder.Services.AddCors(options =>
{
    options.AddPolicy(AngularCors, policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Register the task service for dependency injection
builder.Services.AddSingleton<ITaskServices, TaskServices>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(AngularCors);
app.UseAuthorization();
app.MapControllers();

app.Run();
