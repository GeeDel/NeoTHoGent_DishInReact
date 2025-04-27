using System.Text.Json.Serialization;

namespace VoedselVoorraadbeheer.Persistence.Entities;

public class GerechtIngredient
{
    public int GerechtId { get; set; }
    public int VoedselItemId { get; set; }
    // Navigation properties
    public virtual Gerecht Gerecht { get; set; }
    public virtual VoedselItem VoedselItem { get; set; }

    // Additional properties
    public decimal Hoeveelheid { get; set; }
    public string Eenheid { get; set; } = null!;
    public byte IsVerwijderd { get; set; }



}
