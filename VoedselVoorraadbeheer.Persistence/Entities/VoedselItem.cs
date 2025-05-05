using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace VoedselVoorraadbeheer.Persistence.Entities;

public class VoedselItem
{
    public int Id { get; set; }
    public string VoedselItemNaam { get; set; } = null!;
    public string VoedselItemPath { get; set; } = null!;
    public string Eenheid { get; set; } = null!;
    public byte IsVerwijderd { get; set; }
    public string FotoBestandsnaam { get; set; }

    // Relationships
    public int VoedselgroepId { get; set; }
    public Voedselgroep Voedselgroep { get; set; }

    public ICollection<GerechtIngredient> GerechtIngredienten { get; set; }
    public ICollection<VoedselVoorraad> VoedselVoorraad { get; set; }
}
