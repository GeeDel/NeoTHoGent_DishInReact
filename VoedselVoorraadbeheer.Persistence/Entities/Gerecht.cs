using System;
using System.ComponentModel.DataAnnotations;

namespace VoedselVoorraadbeheer.Persistence.Entities;

public class Gerecht
{
    public int Id { get; set; }

    public string GerechtNaam { get; set; }

    public string GerechtPath { get; set; }
    public string FotoBestandsnaam { get; set; }

    public byte IsVerwijderd { get; set; }

    public ICollection<GerechtIngredient> GerechtIngredienten { get; set; }
}
