using System;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

public class VoedselVoorraadDto
{
        public int VoedselId { get; set; }
        public string VoedselNaam { get; set; }
        public decimal Hoeveelheid { get; set; }
        public DateTime Houdbaarheidsdatum { get; set; }
        public DateTime DatumInVoorraad { get; set; }
        public int VoedselItemId { get; set; }
        public string VoedselItemNaam { get; set; }
        public string VoedselItemPath { get; set; }
        public string VoedselgroepNaam { get; set; } = null!;
        public string VoedselEenheid { get; set; } = null!;

        public string FotoBestandsnaam {get; set; }

        public byte isVerwijderd {get; set; }
}
