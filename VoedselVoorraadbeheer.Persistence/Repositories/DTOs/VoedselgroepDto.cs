using System;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

public class VoedselgroepDto
{
    public int Id { get; set; }
    public string VoedselgroepNaam { get; set; }
    public byte IsVerwijderd { get; set; }
}
