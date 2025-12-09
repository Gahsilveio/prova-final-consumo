using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API.Data;
using API.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>();
builder.Services.AddCors(options => options.AddPolicy("AcessoTotal", 
    p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AcessoTotal");

// --- FUNCIONALIDADE 1: CADASTRAR ---
app.MapPost("/api/consumo/cadastrar", async (AppDbContext db, [FromBody] RegistroConsumoAgua registro) =>
{
    // Cálculos
    registro.ConsumoIdeal = registro.Peso * 35;
    registro.CriadoEm = DateTime.Now;

    if (registro.ConsumoIdeal < 1500) 
        registro.Classificacao = "Baixo";
    else if (registro.ConsumoIdeal <= 2500) 
        registro.Classificacao = "Consumo adequado";
    else 
        registro.Classificacao = "Alto";

    db.Registros.Add(registro);
    await db.SaveChangesAsync();
    return Results.Created($"/api/consumo/{registro.Id}", registro);
});

// --- FUNCIONALIDADE 2: LISTAR ---
app.MapGet("/api/consumo/listar", async (AppDbContext db) => 
    await db.Registros.ToListAsync());

// --- FUNCIONALIDADE 3: LISTAR POR STATUS ---
app.MapGet("/api/consumo/listarporstatus/{classificacao}", async (AppDbContext db, string classificacao) => 
{
    var lista = await db.Registros
        .Where(x => x.Classificacao == classificacao)
        .ToListAsync();
    return Results.Ok(lista);
});

// --- FUNCIONALIDADE 4: ALTERAR ---
app.MapPut("/api/consumo/alterar/{id}", async (int id, AppDbContext db, [FromBody] RegistroConsumoAgua dadosAtualizados) => 
{
    var registro = await db.Registros.FindAsync(id);
    if (registro is null) return Results.NotFound();

    registro.Peso = dadosAtualizados.Peso;

    // Recalcula tudo
    registro.ConsumoIdeal = registro.Peso * 35;
    if (registro.ConsumoIdeal < 1500) 
        registro.Classificacao = "Baixo";
    else if (registro.ConsumoIdeal <= 2500) 
        registro.Classificacao = "Consumo adequado";
    else 
        registro.Classificacao = "Alto";

    await db.SaveChangesAsync();
    return Results.Ok(registro);
});

app.Run();