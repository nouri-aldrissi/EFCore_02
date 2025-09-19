using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using musician.Models;
namespace musician.Contexts
{
    internal class MyMusicianContext :DbContext
    {
        public MyMusicianContext() : base()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-R9G3NE4;Database=MyMusicianDb;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Album_Song
            modelBuilder.Entity<Album_Song>()
                .HasKey(asg => asg.Song_Tittle);

            modelBuilder.Entity<Album_Song>()
                .HasOne(asg => asg.Album)
                .WithMany(a => a.Album_Songs)
                .HasForeignKey(asg => asg.Album_Id);

            modelBuilder.Entity<Album_Song>()
                .HasOne(asg => asg.Song)
                .WithMany(s => s.Album_Songs)
                .HasForeignKey(asg => asg.Song_Tittle);
            #endregion

            #region Mus_Song

            modelBuilder.Entity<Mus_Song>()
                .HasKey(ms => new { ms.Mus_Id, ms.Song_Tittle });
            modelBuilder.Entity<Mus_Song>()
                .HasOne(ms => ms.Song)
                .WithMany(s => s.Mus_Songs)
                .HasForeignKey(ms => ms.Song_Tittle);

            modelBuilder.Entity<Mus_Song>()
                .HasOne(ms => ms.Musician)
                .WithMany(m => m.Mus_Songs)
                .HasForeignKey(ms => ms.Mus_Id);

            #endregion

            #region Mus_Instrument

            modelBuilder.Entity<Mus_Instrument>()
                .HasKey(mi => new { mi.Mus_Id, mi.Inst_Name });

            modelBuilder.Entity<Mus_Instrument>()
               .HasOne(mi => mi.Musician)
               .WithMany(m => m.Mus_Instruments)
               .HasForeignKey(mi => mi.Mus_Id)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Mus_Instrument>()
                .HasOne(mi => mi.Instrument)
                .WithMany(i => i.Mus_Instruments)
                .HasForeignKey(mi => mi.Inst_Name)
                .HasPrincipalKey(i => i.Name)
                .OnDelete(DeleteBehavior.Cascade);
            #endregion

        }

        public DbSet<Musician> Musicians { get; set; } = null!;
        public DbSet<Instrument> Instruments { get; set; } = null!;
        public DbSet<Mus_Instrument> Mus_Instruments { get; set; } = null!;
        public DbSet<Album> Albums { get; set; } = null!;
        public DbSet<Song> Songs { get; set; } = null!;
        public DbSet<Album_Song> Album_Songs { get; set; } = null!;
        public DbSet<Mus_Song> Mus_Songs { get; set; } = null!;

    }
}
