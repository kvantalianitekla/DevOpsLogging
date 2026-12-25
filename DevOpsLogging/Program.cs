using Microsoft.EntityFrameworkCore;
using Serilog;
using DevOpsLogging.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .WriteTo.Console());

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseSerilogRequestLogging();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features
            .Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?
            .Error;

        Log.Error(exception, "An unhandled exception occurred");

        context.Response.StatusCode = 500;

        await context.Response.WriteAsync("An error occurred.");
    });
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

Console.WriteLine("APPLICATION STARTED");

await app.RunAsync();