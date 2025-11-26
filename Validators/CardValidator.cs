using FluentValidation;
using TrilhaFinalDesafio.DTOs;

namespace TrilhaFinalDesafio.Validators;

public class CardValidator : AbstractValidator<CardRequest>
{
        public CardValidator()
        {
                RuleFor(x => x.Number)
                        .NotEmpty()
                        .WithMessage("Card number: Required field");
        }
}