using System;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

public class VoedselItemDto
{

    public int Id { get; set; }
    public string VoedselItemNaam { get; set; }
    public string VoedselItemPath { get; set; }
    public string Eenheid { get; set; }
    public string FotoBestandsnaam { get; set; }
}
