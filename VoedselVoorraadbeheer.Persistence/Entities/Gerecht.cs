using System;
using System.ComponentModel.DataAnnotations;

namespace VoedselVoorraadbeheer.Persistence.Entities;

public class Gerecht
{
    public int Id { get; set; }

    public string GerechtNaam { get; set; } = null!;

    public string GerechtPath { get; set; } = null!;
    public string? FotobestandsNaam { get; set; }

    public byte IsVerwijderd { get; set; }

    public virtual ICollection<GerechtIngredient>? GerechtIngredients { get; set; } = new List<GerechtIngredient>();
}
