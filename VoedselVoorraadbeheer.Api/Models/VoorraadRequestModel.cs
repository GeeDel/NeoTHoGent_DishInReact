using System;

namespace VoedselVoorraadbeheer.Api.Models;

public class VoorraadRequestModel
{
    public decimal Hoeveelheid { get; set; }
    public DateTime DatumInVoorraad { get; set; }
    public DateTime Houdbaarheidsdatum { get; set; }
    public byte IsVerwijderd { get; set; }
    public int VoedselItemId { get; set; }
}
