using tdlimoveis.Application.UseCases;
using TrilhaFinalDesafio.DTOs;

namespace TrilhaFinalDesafio.Services;

public interface ICardBrandDetector
{
  public Task<ServiceResult<CardResponse>> Detect(CardRequest card);
}