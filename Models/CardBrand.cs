using System.Text.RegularExpressions;

namespace TrilhaFinalDesafio.Models;

public class CardBrand
{
    public string Name { get; set; }
    public Regex Pattern { get; set; }
}