using System;

namespace VoedselVoorraadbeheer.Api.Models;

public class GerechtMultipartRequestModel
{
    public string GerechtNaam { get; set; }

    public string GerechtPath { get; set; }
    public string FotoBestandsnaam { get; set; }

    public byte IsVerwijderd { get; set; }
    public IEnumerable<IFormFile>? filesToUpload { get; set; }
}
