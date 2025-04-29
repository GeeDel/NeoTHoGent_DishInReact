using System;
using Microsoft.EntityFrameworkCore;
using VoedselVoorraadbeheer.Persistence.Data.Seeding;
using VoedselVoorraadbeheer.Persistence.Entities;

namespace VoedselVoorraadbeheer.Persistence.Data;

public class VoedselVoorraadbeheerContext : DbContext
{


        public  DbSet<Gerecht> Gerechten { get; set; }
        public  DbSet<GerechtIngredient> GerechtIngredienten { get; set; }
        public  DbSet<VoedselVoorraad> VoedselVoorraad { get; set; }
        public  DbSet<VoedselItem> VoedselItems { get; set; }
        public  DbSet<Voedselgroep> Voedselgroepen { get; set; }


    

        public VoedselVoorraadbeheerContext(DbContextOptions<VoedselVoorraadbeheerContext> options) : base(options)
        {
        }


      protected override void OnModelCreating(ModelBuilder modelBuilder)
      {

        // Bij een op veel relatie Configure the composite primary key for GerechtIngredient
    //    modelBuilder.Entity<GerechtIngredient>()
    //        .HasKey(gi => new { gi.Id, gi.VoedselItemId });
        
        // No other configuration needed for configuration by  convention 
        Seeder.Seed(modelBuilder);
        base.OnModelCreating(modelBuilder);
        TestRelationships();
      }


      public async Task TestRelationships()
{
    // 1. Test Gerecht to Ingredients relationship
    var spaghetti = await Gerechten
        .Include(g => g.GerechtIngredienten)
        .ThenInclude(gi => gi.VoedselItem)
        .FirstOrDefaultAsync(g => g.GerechtNaam == "Spaghetti Bolognese");
    
    Console.WriteLine($"Dish: {spaghetti.GerechtNaam}");
    Console.WriteLine("Ingredients:");
    foreach (var ingredient in spaghetti.GerechtIngredienten)
    {
        Console.WriteLine($"- {ingredient.VoedselItem.VoedselItemNaam}: {ingredient.Hoeveelheid} {ingredient.Eenheid}");
    }

    // 2. Test VoedselItem to Gerechten relationship
 /* tijdelijk weg    var bloem = await VoedselItems
        .Include(vi => vi.GerechtIngredienten)
        .ThenInclude(gi => gi.Gerecht)
        .FirstOrDefaultAsync(vi => vi.VoedselItemNaam == "Bloem");
    
    Console.WriteLine($"\nFood Item: {bloem.VoedselItemNaam}");
    Console.WriteLine("Used in dishes:");
    foreach (var dishIngredient in bloem.GerechtIngredienten)
    {
        Console.WriteLine($"- {dishIngredient.Gerecht.GerechtNaam}");
    }
*/

    // 3. Test Voedselgroep hierarchy
    var granen = await Voedselgroepen
        .Include(vg => vg.VoedselItems)
        .ThenInclude(vi => vi.VoedselVoorraad)
        .FirstOrDefaultAsync(vg => vg.VoedselgroepNaam == "Granen");
    
    Console.WriteLine($"\nFood Group: {granen.VoedselgroepNaam}");
    Console.WriteLine("Inventory items:");
    foreach (var item in granen.VoedselItems)
    {
        Console.WriteLine($"- {item.VoedselItemNaam}:");
        foreach (var stock in item.VoedselVoorraad)
        {
            Console.WriteLine($"  Stock: {stock.Hoeveelheid}, Expires: {stock.Houdbaarheidsdatum:d}");
        }
    }
}

}
