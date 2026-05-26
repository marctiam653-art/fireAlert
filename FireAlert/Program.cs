using FireAlert.Data;
using FireAlert.Hubs;
using FireAlert.Models;
using FireAlert.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddSingleton<FireAlertService>();
builder.Services.AddDbContext<AlertDbContext>(o =>
    o.UseSqlite("Data Source=firealert.db"));
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AlertDbContext>();
    db.Database.EnsureCreated();
}

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapHub<FireHub>("/hubs/fire");

app.MapGet("/api/fire/heartbeat", () =>
    Results.Ok(new { status = "ok", time = DateTime.UtcNow }));

app.MapPost("/api/fire/alert", async (
    AlertPayload payload,
    FireAlertService svc,
    AlertDbContext db,
    IHubContext<FireHub> hub) =>
{
    svc.PushAlert(payload);
    if (payload.Severity != "CLEARED")
    {
        db.Alerts.Add(new AlertRecord
        {
            Timestamp = payload.Timestamp,
            Location = payload.Location,
            Confidence = payload.Confidence,
            Density = payload.Density,
            Severity = payload.Severity
        });
        await db.SaveChangesAsync();
    }
    await hub.Clients.All.SendAsync("FireAlert", payload);
    return Results.Ok();
});

app.MapPost("/api/fire/frame", async (
    FrameStats stats,
    FireAlertService svc,
    IHubContext<FireHub> hub) =>
{
    svc.PushFrameStats(stats);
    await hub.Clients.All.SendAsync("FrameUpdate", stats);
    return Results.Ok();
});

app.MapGet("/api/fire/history", (FireAlertService svc) => Results.Ok(svc.GetDensityHistory()));
app.MapGet("/api/fire/alerts", (FireAlertService svc) => Results.Ok(svc.GetAlertHistory()));

app.MapGet("/api/fire/stats", async (AlertDbContext db) =>
{
    var total = await db.Alerts.CountAsync();
    var high = await db.Alerts.CountAsync(a => a.Severity == "HIGH");
    var medium = await db.Alerts.CountAsync(a => a.Severity == "MEDIUM");
    var last = await db.Alerts.OrderByDescending(a => a.Id).FirstOrDefaultAsync();
    return Results.Ok(new { total, high, medium, last });
});

app.MapGet("/api/fire/alerts/db", async (AlertDbContext db) =>
    Results.Ok(await db.Alerts.OrderByDescending(a => a.Id).Take(100).ToListAsync()));

app.Run();
