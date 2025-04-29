using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VoedselVoorraadbeheer.Persistence.Entities;

namespace VoedselVoorraadbeheer.Persistence.Data.Seeding;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new VoedselVoorraadbeheerContext(
            serviceProvider.GetRequiredService<DbContextOptions<VoedselVoorraadbeheerContext>>()))
        {
            if (context.Gerechten.Any())
            {
                return; // DB has been seeded
            }

            // Add food groups
            var groenten = new Voedselgroep { VoedselgroepNaam = "Groenten", IsVerwijderd = 0 };
            var vlees = new Voedselgroep { VoedselgroepNaam = "Vlees", IsVerwijderd = 0 };
            var zuivel = new Voedselgroep { VoedselgroepNaam = "Zuivel", IsVerwijderd = 0 };
            var granen = new Voedselgroep { VoedselgroepNaam = "Granen", IsVerwijderd = 0 };
            var kruiden = new Voedselgroep { VoedselgroepNaam = "Kruiden", IsVerwijderd = 0 };

            context.Voedselgroepen.AddRange(groenten, vlees, zuivel, granen, kruiden);
            context.SaveChanges();

            // Add food items
            var spaghetti = new VoedselItem { VoedselItemNaam = "Spaghetti", VoedselItemPath = "pasta/spaghetti", Eenheid = "gram", IsVerwijderd = 0,VoedselgroepId = granen.Id };
            var gehakt = new VoedselItem { VoedselItemNaam = "Gehakt", VoedselItemPath = "vlees/gehakt", Eenheid = "gram", IsVerwijderd = 0, VoedselgroepId = vlees.Id };
            var tomaten = new VoedselItem { VoedselItemNaam = "Tomaten", VoedselItemPath = "groenten/tomaten", Eenheid = "stuks", IsVerwijderd = 0, VoedselgroepId = groenten.Id };
            var ui = new VoedselItem { VoedselItemNaam = "Ui", VoedselItemPath = "groenten/ui", Eenheid = "stuks", IsVerwijderd = 0, VoedselgroepId = groenten.Id };
            var kaas = new VoedselItem { VoedselItemNaam = "Kaas", VoedselItemPath = "zuivel/kaas", Eenheid = "gram", IsVerwijderd = 0, VoedselgroepId = zuivel.Id };
            var bloem = new VoedselItem { VoedselItemNaam = "Bloem", VoedselItemPath = "granen/bloem", Eenheid = "gram", IsVerwijderd = 0, VoedselgroepId = granen.Id };
            var eieren = new VoedselItem { VoedselItemNaam = "Eieren", VoedselItemPath = "zuivel/eieren", Eenheid = "stuks", IsVerwijderd = 0, VoedselgroepId = zuivel.Id };
            var melk = new VoedselItem { VoedselItemNaam = "Melk", VoedselItemPath = "zuivel/melk", Eenheid = "ml", IsVerwijderd = 0, VoedselgroepId = zuivel.Id };
            var zout = new VoedselItem { VoedselItemNaam = "Zout", VoedselItemPath = "kruiden/zout", Eenheid = "theelepel", IsVerwijderd = 0, VoedselgroepId = kruiden.Id };

            context.VoedselItems.AddRange(spaghetti, gehakt, tomaten, ui, kaas, bloem, eieren, melk, zout);
            context.SaveChanges();

            // Add inventory items
            var spaghettiVoorraad = new VoedselVoorraad { Hoeveelheid = 500, DatumInVoorraad = DateTime.Now.AddDays(-10), Houdbaarheidsdatum = DateTime.Now.AddYears(1), IsVerwijderd = 0, VoedselItemId = spaghetti.Id };
            var gehaktVoorraad = new VoedselVoorraad { Hoeveelheid = 300, DatumInVoorraad = DateTime.Now.AddDays(-2), Houdbaarheidsdatum = DateTime.Now.AddDays(3), IsVerwijderd = 0, VoedselItemId = gehakt.Id };
            var tomatenVoorraad = new VoedselVoorraad { Hoeveelheid = 6, DatumInVoorraad = DateTime.Now.AddDays(-1), Houdbaarheidsdatum = DateTime.Now.AddDays(5), IsVerwijderd = 0, VoedselItemId = tomaten.Id };
            var uiVoorraad = new VoedselVoorraad { Hoeveelheid = 4, DatumInVoorraad = DateTime.Now.AddDays(-5), Houdbaarheidsdatum = DateTime.Now.AddDays(14), IsVerwijderd = 0, VoedselItemId = ui.Id };
            var kaasVoorraad = new VoedselVoorraad { Hoeveelheid = 200, DatumInVoorraad = DateTime.Now.AddDays(-7), Houdbaarheidsdatum = DateTime.Now.AddDays(21), IsVerwijderd = 0, VoedselItemId = kaas.Id };
            var bloemVoorraad = new VoedselVoorraad { Hoeveelheid = 1000, DatumInVoorraad = DateTime.Now.AddDays(-30), Houdbaarheidsdatum = DateTime.Now.AddYears(1), IsVerwijderd = 0, VoedselItemId = bloem.Id };
            var eierenVoorraad = new VoedselVoorraad { Hoeveelheid = 10, DatumInVoorraad = DateTime.Now.AddDays(-3), Houdbaarheidsdatum = DateTime.Now.AddDays(14), IsVerwijderd = 0, VoedselItemId = eieren.Id };
            var melkVoorraad = new VoedselVoorraad { Hoeveelheid = 1000, DatumInVoorraad = DateTime.Now.AddDays(-1), Houdbaarheidsdatum = DateTime.Now.AddDays(7), IsVerwijderd = 0, VoedselItemId = melk.Id };
            var zoutVoorraad = new VoedselVoorraad { Hoeveelheid = 50, DatumInVoorraad = DateTime.Now.AddDays(-100), Houdbaarheidsdatum = DateTime.Now.AddYears(5), IsVerwijderd = 0, VoedselItemId = zout.Id };

            context.VoedselVoorraad.AddRange(spaghettiVoorraad, gehaktVoorraad, tomatenVoorraad, uiVoorraad, 
                kaasVoorraad, bloemVoorraad, eierenVoorraad, melkVoorraad, zoutVoorraad);
            context.SaveChanges();

            // Add dishes
            var spaghettiBolognese = new Gerecht { GerechtNaam = "Spaghetti Bolognese", GerechtPath = "hoofdgerechten/spaghetti-bolognese", IsVerwijderd = 0 };
            var pannenkoeken = new Gerecht { GerechtNaam = "Pannenkoeken", GerechtPath = "ontbijt/pannenkoeken", IsVerwijderd = 0 };

            context.Gerechten.AddRange(spaghettiBolognese, pannenkoeken);
            context.SaveChanges();
/* versie one op veel relatie
            // Add dish ingredients
            var spaghettiIngredients = new List<GerechtIngredient>
            {
                new GerechtIngredient { GerechtId = spaghettiBolognese.Id, VoedselItemId = spaghetti.Id, Hoeveelheid = 100, Eenheid = "gram" },
                new GerechtIngredient { GerechtId = spaghettiBolognese.Id, VoedselItemId = gehakt.Id, Hoeveelheid = 150, Eenheid = "gram" },
                new GerechtIngredient { GerechtId = spaghettiBolognese.Id, VoedselItemId = tomaten.Id, Hoeveelheid = 2, Eenheid = "stuks" },
                new GerechtIngredient { GerechtId = spaghettiBolognese.Id, VoedselItemId = ui.Id, Hoeveelheid = 1, Eenheid = "stuks" },
                new GerechtIngredient { GerechtId = spaghettiBolognese.Id, VoedselItemId = kaas.Id, Hoeveelheid = 30, Eenheid = "gram" },
                new GerechtIngredient { GerechtId = spaghettiBolognese.Id, VoedselItemId = zout.Id, Hoeveelheid = 1, Eenheid = "theelepel" }
            };

            var pannenkoekIngredients = new List<GerechtIngredient>
            {
                new GerechtIngredient { GerechtId = pannenkoeken.Id, VoedselItemId = bloem.Id, Hoeveelheid = 250, Eenheid = "gram" },
                new GerechtIngredient { GerechtId = pannenkoeken.Id, VoedselItemId = eieren.Id, Hoeveelheid = 2, Eenheid = "stuks" },
                new GerechtIngredient { GerechtId = pannenkoeken.Id, VoedselItemId = melk.Id, Hoeveelheid = 500, Eenheid = "ml" },
                new GerechtIngredient { GerechtId = pannenkoeken.Id, VoedselItemId = zout.Id, Hoeveelheid = 0.5m, Eenheid = "theelepel" }
            };

*/
            // Add dish ingredients
            var spaghettiIngredients = new List<GerechtIngredient>
            {
                new GerechtIngredient { Id = spaghettiBolognese.Id, VoedselItemId = spaghetti.Id, Hoeveelheid = 100, Eenheid = "gram" },
                new GerechtIngredient { Id = spaghettiBolognese.Id, VoedselItemId = gehakt.Id, Hoeveelheid = 150, Eenheid = "gram" },
                new GerechtIngredient { Id = spaghettiBolognese.Id, VoedselItemId = tomaten.Id, Hoeveelheid = 2, Eenheid = "stuks" },
                new GerechtIngredient { Id = spaghettiBolognese.Id, VoedselItemId = ui.Id, Hoeveelheid = 1, Eenheid = "stuks" },
                new GerechtIngredient { Id = spaghettiBolognese.Id, VoedselItemId = kaas.Id, Hoeveelheid = 30, Eenheid = "gram" },
                new GerechtIngredient { Id = spaghettiBolognese.Id, VoedselItemId = zout.Id, Hoeveelheid = 1, Eenheid = "theelepel" }
            };

            var pannenkoekIngredients = new List<GerechtIngredient>
            {
                new GerechtIngredient { Id = pannenkoeken.Id, VoedselItemId = bloem.Id, Hoeveelheid = 250, Eenheid = "gram" },
                new GerechtIngredient { Id = pannenkoeken.Id, VoedselItemId = eieren.Id, Hoeveelheid = 2, Eenheid = "stuks" },
                new GerechtIngredient { Id = pannenkoeken.Id, VoedselItemId = melk.Id, Hoeveelheid = 500, Eenheid = "ml" },
                new GerechtIngredient { Id = pannenkoeken.Id, VoedselItemId = zout.Id, Hoeveelheid = 0.5m, Eenheid = "theelepel" }
            };
            context.GerechtIngredienten.AddRange(spaghettiIngredients);
            context.GerechtIngredienten.AddRange(pannenkoekIngredients);
            context.SaveChanges();
        }
    }
}