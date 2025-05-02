using System;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

public class GerechtIngredientDto
{
    public int Id { get; set; }
    public decimal Hoeveelheid { get; set; }
    public string Eenheid { get; set; }

    public VoedselItemDto VoedselItem { get; set; }
}
