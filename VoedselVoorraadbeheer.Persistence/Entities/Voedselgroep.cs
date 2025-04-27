using System;
using System.ComponentModel.DataAnnotations;

namespace VoedselVoorraadbeheer.Persistence.Entities;

public class Voedselgroep
{
    public int Id { get; set; }

    public string VoedselgroepNaam { get; set; } = null!;

    public byte IsVerwijderd { get; set; }

    public virtual ICollection<VoedselItem> VoedselItems { get; set; } = new List<VoedselItem>();
}
