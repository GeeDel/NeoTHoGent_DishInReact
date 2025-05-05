using System;

namespace VoedselVoorraadbeheer.Api.Models;

public class GerechtIngredientRequestModel
{
    public int? Id { get; set;}
    public decimal Hoeveelheid { get; set;}
    public string Eenheid { get; set;}

    public byte IsVerwijderd  { get; set;}

    public int GerechtId { get; set;}
     public int VoedselItemId { get; set;}

}
