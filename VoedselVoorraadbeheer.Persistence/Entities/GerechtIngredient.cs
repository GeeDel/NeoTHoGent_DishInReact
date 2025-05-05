using System.Text.Json.Serialization;

namespace VoedselVoorraadbeheer.Persistence.Entities;

public class GerechtIngredient
{
    public int Id { get; set; }
    public int GerechtId { get; set; }
    public int VoedselItemId { get; set; }
    // Properties
    public decimal Hoeveelheid { get; set; }
    public string Eenheid { get; set; }
    public byte IsVerwijderd { get; set; }

    // Navigation properties
    public VoedselItem VoedselItem { get; set; }
    public Gerecht Gerecht { get; set; }

}
