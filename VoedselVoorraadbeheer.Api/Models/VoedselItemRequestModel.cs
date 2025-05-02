using System;

namespace VoedselVoorraadbeheer.Api.Models;

public class VoedselItemRequestModel
{
    public string VoedselItemNaam { get; set; }
    public string VoedselItemPath { get; set; }
    public string Eenheid { get; set; } = null!;
    public byte IsVerwijderd { get; set; }
    public string FotoBestandsnaam { get; set; }
    public int VoedselgroepId { get; set; }
}
