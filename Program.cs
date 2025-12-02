using GcpWorkstations.Api.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<GcpWorkstationsService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("AllowAngular");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// === GET: listă de workstations ===
app.MapGet("/api/workstations", async (GcpWorkstationsService service) =>
{
    try
    {
        var ws = await service.ListWorkstationsAsync();
        return Results.Ok(ws);
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(
            title: "Failed to list workstations",
            detail: ex.Message,
            statusCode: 500);
    }
});

// === POST: start workstation ===
app.MapPost("/api/workstations/start", async (
    [FromBody] WorkstationActionRequest req,
    GcpWorkstationsService service) =>
{
    try
    {
        await service.StartWorkstationAsync(req.Name);
        return Results.Ok();
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(
            title: "Failed to start workstation",
            detail: ex.Message,
            statusCode: 500);
    }
});

// === POST: stop workstation ===
app.MapPost("/api/workstations/stop", async (
    [FromBody] WorkstationActionRequest req,
    GcpWorkstationsService service) =>
{
    try
    {
        await service.StopWorkstationAsync(req.Name);
        return Results.Ok();
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(
            title: "Failed to stop workstation",
            detail: ex.Message,
            statusCode: 500);
    }
});

app.Run();

// DTO simplu pentru start/stop
public record WorkstationActionRequest(string Name);
