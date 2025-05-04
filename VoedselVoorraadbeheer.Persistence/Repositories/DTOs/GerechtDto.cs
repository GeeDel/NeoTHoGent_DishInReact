using System;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

public class GerechtDto
{
    public int Id { get; set; }
    public string GerechtNaam { get; set; }
    public string GerechtPath { get; set; }
    public string FotoBestandsnaam { get; set; }
    public byte IsVerwijderd { get; set; }

    public IEnumerable<GerechtIngredientDto> GerechtIngredienten { get; set; }
}
