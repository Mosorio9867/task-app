using Microsoft.EntityFrameworkCore;
using TaskApi.Repositories.Interfaces;
using TaskApi.Services;
using Task = TaskApi.Models.Task;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowOrigin",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("TaskDb"));

builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<TaskService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!dbContext.Tasks.Any())
    {
        dbContext.Tasks.AddRange(new Task
        {
            Name = "Task 1",
            IsCompleted = true,
            Description = "Task 1"
        }, new Task
        {
            Name = "Task 2",
            IsCompleted = false,
            Description = "Task 2"
        }, new Task
        {
            Name = "Task 3",
            IsCompleted = true,
            Description = "Task 3"
        });

        dbContext.SaveChanges();
    }
}

app.UseCors("AllowOrigin");

app.Use((context, next) =>
{
    if (context.Request.Path == "/")
    {
        context.Response.Redirect("/swagger");
        return System.Threading.Tasks.Task.CompletedTask;
    }
    return next();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
