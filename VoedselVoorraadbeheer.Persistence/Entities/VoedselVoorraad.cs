using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VoedselVoorraadbeheer.Persistence.Entities;

public class VoedselVoorraad
{
    public int Id { get; set; }
    public decimal Hoeveelheid { get; set; }
    public DateTime DatumInVoorraad { get; set; }
    public DateTime Houdbaarheidsdatum { get; set; }
    public byte IsVerwijderd { get; set; }
    public string? FotoLink {get; set; }

    // Relationship
    public int VoedselItemId { get; set; }
    public virtual VoedselItem VoedselItem { get; set; }
}
