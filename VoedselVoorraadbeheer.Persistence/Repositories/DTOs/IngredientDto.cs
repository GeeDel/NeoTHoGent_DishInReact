using System;
using VoedselVoorraadbeheer.Persistence.Entities;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

public class IngredientDto
{
    public int Id { get; set; }

    public decimal Hoeveelheid { get; set; }
    public string Eenheid { get; set; }
    public byte IsVerwijderd { get; set; }

    public VoedselItemDto VoedselItem{ get; set; }


}
