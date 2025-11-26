using Microsoft.AspNetCore.Mvc;
using TrilhaFinalDesafio.DTOs;
using TrilhaFinalDesafio.Services;

[ApiController]
public class CardController : ControllerBase
{
  private readonly ICardBrandDetector _service;

  public CardController (ICardBrandDetector service)
  {
    _service = service;
  }

  [HttpPost("/detect")]
  public async Task<IActionResult> Detect ([FromBody] CardRequest card)
  {
    var result = await _service.Detect(card);

    if (!result.Result)
      return BadRequest(result.Message);

    return Ok(result.Data);
  }
}