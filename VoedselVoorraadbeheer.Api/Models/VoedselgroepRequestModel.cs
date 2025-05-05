using System;

namespace VoedselVoorraadbeheer.Api.Models;

public class VoedselgroepRequestModel
{
    public string VoedselgroepNaam { get; set;}
    public byte IsVerwijderd {get; set; }

}
