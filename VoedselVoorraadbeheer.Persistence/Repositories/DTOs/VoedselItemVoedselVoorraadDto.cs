using System;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

public class VoedselItemVoedselVoorraadDto
{
    public int   VoedselId { get; set; }
    public DateTime  DatumInVoorraad { get; set; }
    public DateTime Houdbaarheidsdatum{ get; set; }
    public DateTime Hoeveelheid { get; set; }
    public byte  isVerwijderd { get; set; }
}
