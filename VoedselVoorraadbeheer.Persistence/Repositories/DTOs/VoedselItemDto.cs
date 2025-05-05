using System;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;
public class VoedselItemDto
{

    public int Id { get; set; }
    public string VoedselItemNaam { get; set; }
    public string VoedselItemPath { get; set; }
    public string Eenheid { get; set; }
    public string FotoBestandsnaam { get; set; }

    public VoedselgroepDto Voedselgroep { get; set; }
    public List<VoedselItemVoedselVoorraadDto> VoedselVoorraad { get; set; }

    public List<VoedselItemIngredientDto> GerechtIngrediënten{ get; set; }

}