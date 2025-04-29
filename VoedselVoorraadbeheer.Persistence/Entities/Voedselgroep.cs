using System;
using System.ComponentModel.DataAnnotations;

namespace VoedselVoorraadbeheer.Persistence.Entities;

public class Voedselgroep
{
    public int Id { get; set; }

    public string VoedselgroepNaam { get; set; }

    public byte IsVerwijderd { get; set; }

    public ICollection<VoedselItem> VoedselItems { get; set; }
}
