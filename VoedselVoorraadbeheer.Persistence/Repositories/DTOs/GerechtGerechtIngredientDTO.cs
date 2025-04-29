using System;

namespace VoedselVoorraadbeheer.Persistence.Repositories.DTOs;

public class GerechtGerechtIngredientDTO
{
        
        public int GerechtIngredientId { get; set; } 
        public int GerechtId { get; set; }            
        public string GerechtNaam { get; set; }       
        public int VoedselItemId { get; set; }      
        
        public string VoedselItemNaam { get; set; }  
        public decimal Hoeveelheid { get; set; }
        public string Eenheid { get; set; } = null!;
}
