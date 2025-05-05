using System;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

public class VoedselItemGerechtDto
{
    public int Id { get; set; }
    public string GerechtNaam { get; set; }
    public string GerechtPath { get; set; }
    public string FotoBestandsnaam { get; set; }
    public byte IsVerwijderd { get; set; }

    public List<VoedselVoorraadDto> VoedselVoorraad { get; set; }

}
