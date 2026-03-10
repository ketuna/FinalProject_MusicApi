using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FinalProject.Entities;

namespace FinalProject.Data.Configs
{
    public class SongConfiguration : IEntityTypeConfiguration<Song>
    {
        public void Configure(EntityTypeBuilder<Song> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Title)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(s => s.ReleaseDate)
                   .IsRequired();

            builder.Property(s => s.Duration)
                   .IsRequired();


            builder.Property(s => s.IsAvailable)
                   .HasDefaultValue(true); 

        }
    }
}