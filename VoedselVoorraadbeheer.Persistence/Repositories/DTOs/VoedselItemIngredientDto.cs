using System;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

public class VoedselItemIngredientDto
{
    public int Id { get; set; }

    public decimal Hoeveelheid { get; set; }
    public string Eenheid { get; set; }
    public byte IsVerwijderd { get; set; }

}
