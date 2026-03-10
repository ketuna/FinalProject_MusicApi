using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FinalProject.Entities;

namespace FinalProject.Data.Configs
{
    public class AlbumConfiguration : IEntityTypeConfiguration<Album>
    {
       public void Configure(EntityTypeBuilder<Album> builder)
        {
            builder.HasKey(al => al.Id);
            
            builder.Property(al => al.Title)
                .IsRequired()
                .HasMaxLength(100);

            
            builder.Property(al => al.ReleaseDate)
                .IsRequired(); 

           
            builder.HasMany(al => al.Songs)
                .WithOne(s => s.Album)
                .HasForeignKey(s => s.AlbumId)
                .OnDelete(DeleteBehavior.SetNull);

           
            builder.HasOne(al => al.Artist)
                .WithMany(ar => ar.Albums)
                .HasForeignKey(al => al.ArtistId)
                .OnDelete(DeleteBehavior.Restrict); 
        }   
    }
}