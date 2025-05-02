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
        // No other configuration needed for configuration by  convention 
        Seeder.Seed(modelBuilder);
        base.OnModelCreating(modelBuilder);
      }

}
