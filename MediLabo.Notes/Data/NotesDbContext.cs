using MediLabo.Notes.Domain;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.EntityFrameworkCore.Extensions;
using MongoDB.EntityFrameworkCore.Metadata.Conventions;

namespace MediLabo.Notes.Data;

public class NotesDbContext(DbContextOptions<NotesDbContext> options) : DbContext(options)
{
    public DbSet<Note> Notes { get; set; }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        configurationBuilder.Conventions.Add(_ => new CamelCaseElementNameConvention());
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Note>(entity =>
        {
            entity.ToCollection("notes");

            // string côté C#, vrai ObjectId en base, fabriqué par le programme à l'ajout
            entity.Property(n => n.Id)
                .HasBsonRepresentation(BsonType.ObjectId)
                .ValueGeneratedOnAdd();

            // Les notes se lisent toujours par patient : l'index évite de parcourir toute la collection.
            entity.HasIndex(n => n.PatId);
        });
    }
}