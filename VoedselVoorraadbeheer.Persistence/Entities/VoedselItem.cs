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
    public virtual Voedselgroep Voedselgroep { get; set; }

    public virtual ICollection<GerechtIngredient> GerechtIngredients { get; set; } = new List<GerechtIngredient>();
    public virtual ICollection<VoedselVoorraad> VoedselVoorraad { get; set; } = new List<VoedselVoorraad>();
}
