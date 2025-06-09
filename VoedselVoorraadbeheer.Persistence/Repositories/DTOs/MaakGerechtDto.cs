using System;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

public class MaakGerechtDto
{
        public int GerechtId { get; set; }
        public string Naam { get; set; }
        public int MaxAantalTeMaken { get; set; }
        public string GerechtPath { get; set; }

        public string FotoBestandsnaam { get; set; }
}
