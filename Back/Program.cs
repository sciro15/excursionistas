using Microsoft.EntityFrameworkCore;
using Prueba_tecnica.Models;
using Prueba_tecnica.Services;
using Prueba_tecnica.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", b =>
        b.AllowAnyOrigin()
         .AllowAnyMethod()
         .AllowAnyHeader());
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=excursionistas.db"));

var app = builder.Build();

app.UseCors("AllowAll");

app.MapPost("/solve", async (SolveRequest req, AppDbContext db) =>
{
    var result = CalorieMinWeightSolver.Solve(req.Item, req.Cmin, req.Wmax);

    var history = new History
    {
        Nombre = req.Nombre,
        Cmin = req.Cmin,
        Wmax = req.Wmax,
        TotalCalories = result.TotalCalories,
        TotalWeight = result.TotalWeight,
        Resultado = System.Text.Json.JsonSerializer.Serialize(result),
        Fecha = DateTime.Now
    };

    db.Histories.Add(history);
    await db.SaveChangesAsync();

    return Results.Json(result);
});

app.MapGet("/history", async (AppDbContext db) =>
{
    return await db.Histories.ToListAsync();
});

app.MapGet("/history/{id}", async (int id, AppDbContext db) =>
{
    var record = await db.Histories.FindAsync(id);
    return record is not null ? Results.Ok(record) : Results.NotFound();
});

app.MapDelete("/history/{id}", async (int id, AppDbContext db) =>
{
    var record = await db.Histories.FindAsync(id);
    if (record is null) return Results.NotFound();

    db.Histories.Remove(record);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
