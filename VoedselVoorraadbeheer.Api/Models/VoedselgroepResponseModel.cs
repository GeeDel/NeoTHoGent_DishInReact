using System;

namespace VoedselVoorraadbeheer.Api.Models;

public class VoedselgroepResponseModel
{
    public int Id { get; set; }
    public string VoesdelgroepNaam { get; set; }
    public byte IsVerwijderd { get; set; }
}
