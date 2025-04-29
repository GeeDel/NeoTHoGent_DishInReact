
using System;
using Microsoft.EntityFrameworkCore;
using VoedselVoorraadbeheer.Persistence.Entities;

namespace VoedselVoorraadbeheer.Persistence.Data.Seeding;

public class Seeder
{

public static void Seed(ModelBuilder modelBuilder)
{
// Seed Voedselgroepen
modelBuilder.Entity<Voedselgroep>().HasData(
    new Voedselgroep { Id = 1, VoedselgroepNaam = "Groenten", IsVerwijderd = 0 },
    new Voedselgroep { Id = 2, VoedselgroepNaam = "Vlees", IsVerwijderd = 0 },
    new Voedselgroep { Id = 3, VoedselgroepNaam = "Zuivel", IsVerwijderd = 0 },
    new Voedselgroep { Id = 4, VoedselgroepNaam = "Granen", IsVerwijderd = 0 },
    new Voedselgroep { Id = 5, VoedselgroepNaam = "Kruiden", IsVerwijderd = 0 }
);

// Seed VoedselItems
modelBuilder.Entity<VoedselItem>().HasData(
    new VoedselItem { Id = 1, VoedselItemNaam = "Spaghetti", FotoBestandsnaam = "spaghetti.jpg", VoedselItemPath = "pasta/spaghetti", Eenheid = "gram", IsVerwijderd = 0, VoedselgroepId = 4 },
    new VoedselItem { Id = 2, VoedselItemNaam = "Gehakt", FotoBestandsnaam = "spaghetti.jpg", VoedselItemPath = "vlees/gehakt", Eenheid = "gram", IsVerwijderd = 0, VoedselgroepId = 2 },
    new VoedselItem { Id = 3, VoedselItemNaam = "Tomaten", FotoBestandsnaam = "tomaat.jpg", VoedselItemPath = "groenten/tomaten", Eenheid = "stuks", IsVerwijderd = (byte)0, VoedselgroepId = 1 },
    new VoedselItem { Id = 4, VoedselItemNaam = "Ui", FotoBestandsnaam = "uien.jpg", VoedselItemPath = "groenten/ui", Eenheid = "stuks", IsVerwijderd = (byte)0, VoedselgroepId = 1 },
    new VoedselItem { Id = 5, VoedselItemNaam = "Kaas", FotoBestandsnaam = "gruyere.jpeg", VoedselItemPath = "zuivel/kaas", Eenheid = "gram", IsVerwijderd = (byte)0, VoedselgroepId = 3 },
    new VoedselItem { Id = 6, VoedselItemNaam = "Bloem", FotoBestandsnaam = "bloem.jpeg", VoedselItemPath = "granen/bloem", Eenheid = "gram", IsVerwijderd = (byte)0, VoedselgroepId = 4 },
    new VoedselItem { Id = 7, VoedselItemNaam = "Eieren", FotoBestandsnaam = "eieren.jpeg", VoedselItemPath = "zuivel/eieren", Eenheid = "stuks", IsVerwijderd = (byte)0, VoedselgroepId = 3 },
    new VoedselItem { Id = 8, VoedselItemNaam = "Melk", FotoBestandsnaam = "milk.jpg",VoedselItemPath = "zuivel/melk", Eenheid = "ml", IsVerwijderd = (byte)0, VoedselgroepId = 3 },
    new VoedselItem { Id = 9, VoedselItemNaam = "Zout", FotoBestandsnaam = "zout.jpeg",VoedselItemPath = "kruiden/zout", Eenheid = "theelepel", IsVerwijderd = (byte)0, VoedselgroepId = 5 }
);

// Seed Gerechten
modelBuilder.Entity<Gerecht>().HasData(
    new Gerecht { Id = 1, GerechtNaam = "Spaghetti Bolognese", FotoBestandsnaam = "spaghetti_bolonese.jpg", GerechtPath = "hoofdgerechten/spaghetti-bolognese", IsVerwijderd = 0 },
    new Gerecht { Id = 2, GerechtNaam = "Pannenkoeken", FotoBestandsnaam = "pannekoeken.jpeg", GerechtPath = "ontbijt/pannenkoeken", IsVerwijderd = 0 }
);

// Seed GerechtIngredienten
modelBuilder.Entity<GerechtIngredient>().HasData(
    new GerechtIngredient { Id = 1, GerechtId = 1, VoedselItemId = 1, Hoeveelheid = 100m, Eenheid = "gram", IsVerwijderd = 0 },
    new GerechtIngredient { Id = 2, GerechtId = 1, VoedselItemId = 2, Hoeveelheid = 150m, Eenheid = "gram", IsVerwijderd = 0 },
    new GerechtIngredient { Id =3, GerechtId = 1, VoedselItemId = 3, Hoeveelheid = 2m, Eenheid = "stuks", IsVerwijderd = (byte)0 },
    new GerechtIngredient { Id =4, GerechtId = 1, VoedselItemId = 4, Hoeveelheid = 1m, Eenheid = "stuks", IsVerwijderd = (byte)0 },
    new GerechtIngredient { Id =5, GerechtId = 1, VoedselItemId = 5, Hoeveelheid = 30m, Eenheid = "gram", IsVerwijderd = (byte)0 },
    new GerechtIngredient { Id =6, GerechtId = 1, VoedselItemId = 9, Hoeveelheid = 1m, Eenheid = "theelepel", IsVerwijderd = (byte)0 },
    new GerechtIngredient { Id =7, GerechtId = 2, VoedselItemId = 6, Hoeveelheid = 250m, Eenheid = "gram", IsVerwijderd = (byte)0 },
    new GerechtIngredient { Id =8, GerechtId = 2, VoedselItemId = 7, Hoeveelheid = 2m, Eenheid = "stuks", IsVerwijderd = (byte)0 },
    new GerechtIngredient { Id =9, GerechtId = 2, VoedselItemId = 8, Hoeveelheid = 500m, Eenheid = "ml", IsVerwijderd = (byte)0 },
    new GerechtIngredient { Id =10, GerechtId = 2, VoedselItemId = 9, Hoeveelheid = 0.5m, Eenheid = "theelepel", IsVerwijderd = (byte)0 });

// Seed VoedselVoorraad
modelBuilder.Entity<VoedselVoorraad>().HasData(
    new VoedselVoorraad { Id = 1, FotoLink = "", Hoeveelheid = 500m, DatumInVoorraad = new DateTime(2025, 04, 18), Houdbaarheidsdatum = new DateTime(2026, 04, 28), IsVerwijderd = 0, VoedselItemId = 1 },
    new VoedselVoorraad { Id = 2, FotoLink = "", Hoeveelheid = 300m, DatumInVoorraad = new DateTime(2025, 04, 26), Houdbaarheidsdatum = new DateTime(2025, 05, 01), IsVerwijderd = 0, VoedselItemId = 2 },
    new VoedselVoorraad { Id = 3, FotoLink = "", Hoeveelheid = 6m, DatumInVoorraad = new DateTime(2025, 04, 28), Houdbaarheidsdatum = new DateTime(2025, 04, 28).AddDays(5), IsVerwijderd = (byte)0, VoedselItemId = 3 },
    new VoedselVoorraad { Id = 4, FotoLink = "", Hoeveelheid = 4m, DatumInVoorraad = new DateTime(2025, 04, 28), Houdbaarheidsdatum = new DateTime(2025, 04, 28).AddDays(14), IsVerwijderd = (byte)0, VoedselItemId = 4 },
    new VoedselVoorraad { Id = 5, FotoLink = "", Hoeveelheid = 200m, DatumInVoorraad = new DateTime(2025, 04, 28), Houdbaarheidsdatum = new DateTime(2025, 04, 28).AddDays(21), IsVerwijderd = (byte)0, VoedselItemId = 5 },
    new VoedselVoorraad { Id = 6, FotoLink = "", Hoeveelheid = 1000m, DatumInVoorraad = new DateTime(2025, 04, 28), Houdbaarheidsdatum = new DateTime(2025, 04, 28).AddYears(1), IsVerwijderd = (byte)0, VoedselItemId = 6 },
    new VoedselVoorraad { Id = 7, FotoLink = "", Hoeveelheid = 10m, DatumInVoorraad = new DateTime(2025, 04, 28), Houdbaarheidsdatum = new DateTime(2025, 04, 28).AddDays(14), IsVerwijderd = (byte)0, VoedselItemId = 7 },
    new VoedselVoorraad { Id = 8, FotoLink = "", Hoeveelheid = 1000m, DatumInVoorraad = new DateTime(2025, 04, 28), Houdbaarheidsdatum = new DateTime(2025, 04, 28).AddDays(7), IsVerwijderd = (byte)0, VoedselItemId = 8 },
    new VoedselVoorraad { Id = 9, FotoLink = "", Hoeveelheid = 50m, DatumInVoorraad = new DateTime(2025, 04, 28), Houdbaarheidsdatum = new DateTime(2025, 04, 28).AddYears(5), IsVerwijderd = (byte)0, VoedselItemId = 9 }
);

}
}
