using API.models;
using API.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc; 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDataContext>();

builder.Services.AddCors(options =>
{
   options.AddPolicy("AcessoTotal", policy=>
   {
       policy.AllowAnyOrigin()
       .AllowAnyHeader()
       .AllowAnyMethod();
   }) ;
});

var app = builder.Build();

app.UseCors("AcessoTotal");

app.MapPost("/api/imc/cadastrar",
    ([FromServices] AppDataContext ctx,
    [FromBody] CadastroRequest request) =>{ 

    var imc = request.Peso / (request.Altura * request.Altura);
    var classificacao = string.Empty;
        if(imc < 18.5){
            classificacao = "Magreza";
        }else if(imc < 25){
            classificacao =  "Normal";
        }else if(imc < 30){
            classificacao =  "Sobrepeso";
        }else if(imc < 35){
            classificacao =  "Obesidade I";
        }else if(imc < 40){
            classificacao =  "Obesidade II";
        }else{
            classificacao =  "Obesidade III";
        }
    var perfil = new ImcModel{
        Nome = request.Nome,
        Altura = request.Altura,
        Peso = request.Peso,
        Imc = imc,
        Classificacao = classificacao,
        DataCriacao = DateTime.Now.AddDays(7)
    };

    ctx.ImcModel.Add(perfil);
    ctx.SaveChanges();
    return Results.Created("", perfil);
});

app.MapGet("/api/imc/listar", 
    ([FromServices] AppDataContext ctx) =>
    {
        if(ctx.ImcModel.Any()){
            return Results.Ok(ctx.ImcModel.ToList());
        }
        return Results.NotFound("nada encontrado");
    });

app.MapGet("/api/imc/listarporstatus/{classificacao}", 
([FromServices] AppDataContext ctx,
[FromRoute] string classificacao) =>
{
    var listaStatus = ctx.ImcModel
            .Where(ImcModel => ImcModel.Classificacao == classificacao)
            .ToList();

    if(listaStatus is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(listaStatus);

});

app.MapPut("/api/imc/alterar/{id}", 
    ([FromServices] AppDataContext ctx,
    [FromRoute] int id,
    [FromBody] AlterarRequest request) =>
    {
        var perfil = ctx.ImcModel.Find(id);
        if(perfil is null)
        {
            return Results.NotFound("não encontrado o id mano");
        }

        var novoImc = request.Peso / (request.Altura * request.Altura);
        var classificacao = string.Empty;
        if(novoImc < 18.5){
            classificacao = "Magreza";
        }else if(novoImc < 25){
            classificacao =  "Normal";
        }else if(novoImc < 30){
            classificacao =  "Sobrepeso";
        }else if(novoImc < 35){
            classificacao =  "Obesidade I";
        }else if(novoImc < 40){
            classificacao =  "Obesidade II";
        }else{
            classificacao =  "Obesidade III";
        }
        perfil.Altura = request.Altura;
        perfil.Peso = request.Peso;
        perfil.Imc = novoImc;
        perfil.Classificacao = classificacao;

        ctx.SaveChanges();

        return Results.Ok(perfil);
    });

app.Run();
