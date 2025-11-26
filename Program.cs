using FluentValidation;
using FluentValidation.AspNetCore;
using TrilhaFinalDesafio.Services;
using TrilhaFinalDesafio.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ICardBrandDetector, CardBrandDetector>();

builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CardValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
