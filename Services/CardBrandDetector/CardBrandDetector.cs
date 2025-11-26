using System.Text.RegularExpressions;
using tdlimoveis.Application.UseCases;
using TrilhaFinalDesafio.DTOs;
using TrilhaFinalDesafio.Models;

namespace TrilhaFinalDesafio.Services;

public class CardBrandDetector : ICardBrandDetector
{
  private static readonly List<CardBrand> Brands = new()
    {
        new() { Name = "Visa", Pattern = new Regex(@"^4\d{12}(\d{3})?(\d{3})?$") },
        new() { Name = "MasterCard", Pattern = new Regex(@"^(5[1-5]\d{14}|2(2[2-9]\d{12}|[3-6]\d{13}|7[01]\d{12}|720\d{12}))$") },
        new() { Name = "American Express", Pattern = new Regex(@"^3[47]\d{13}$") },
        new() { Name = "Diners Club", Pattern = new Regex(@"^3(0[0-5]|[68]\d)\d{11}$") },
        new() { Name = "Discover", Pattern = new Regex(@"^(6011\d{12}|65\d{14}|64[4-9]\d{13}|622(12[6-9]|1[3-9]\d|[2-8]\d{2}|9([0-1]\d|2[0-5]))\d{10})$") },
        new() { Name = "JCB", Pattern = new Regex(@"^35(2[89]|[3-8]\d)\d{12}$") },
        new() { Name = "enRoute", Pattern = new Regex(@"^(2014|2149)\d{11}$") },
        new() { Name = "Voyager", Pattern = new Regex(@"^8699\d{11}$") },
        new() { Name = "Aura", Pattern = new Regex(@"^50\d{14}$") },
        new() { Name = "Hipercard", Pattern = new Regex(@"^(606282\d{10}|\d{13,19})$") }
    };

  public async Task<ServiceResult<CardResponse>> Detect(CardRequest card)
  {
    try
    {
      var number = card.Number.Replace(" ", "").Replace("-", "");

      foreach (var brand in Brands)
      {
        if (brand.Pattern.IsMatch(number))
          return ServiceResult<CardResponse>.Success(
              new CardResponse
              {
                Name = brand.Name,
                Number = card.Number
              }
          );
      }

      return ServiceResult<CardResponse>.Fail("Unknown card brand");
    }
    catch (Exception ex)
    {
      return ServiceResult<CardResponse>.Fail($"Error detecting card brand: {ex.Message}");
    }
  }
}