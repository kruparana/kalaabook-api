using KalaaBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KalaaBook.Infrastructure.Persistence.Configurations;

public sealed class ArtistProfileConfiguration : IEntityTypeConfiguration<ArtistProfile>
{
    public void Configure(EntityTypeBuilder<ArtistProfile> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.BusinessName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.About).HasMaxLength(2000);
        builder.Property(x => x.Slug).HasMaxLength(120).IsRequired();
        builder.Property(x => x.ArtistType).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.AddressLine).HasMaxLength(300);
        builder.Property(x => x.WhatsAppNumber).HasMaxLength(20);
        builder.Property(x => x.ProfileStatus).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.RejectionReason).HasMaxLength(500);

        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => new { x.CityId, x.ProfileStatus });

        builder.HasOne(x => x.User)
            .WithOne(u => u.ArtistProfile)
            .HasForeignKey<ArtistProfile>(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.City)
            .WithMany(c => c.ArtistProfiles)
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Area)
            .WithMany(a => a.ArtistProfiles)
            .HasForeignKey(x => x.AreaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CoverImage)
            .WithMany()
            .HasForeignKey(x => x.CoverImageId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public sealed class ArtistCategoryConfiguration : IEntityTypeConfiguration<ArtistCategory>
{
    public void Configure(EntityTypeBuilder<ArtistCategory> builder)
    {
        builder.HasKey(x => new { x.ArtistProfileId, x.ServiceCategoryId });

        builder.HasOne(x => x.ArtistProfile)
            .WithMany(a => a.ArtistCategories)
            .HasForeignKey(x => x.ArtistProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ServiceCategory)
            .WithMany(c => c.ArtistCategories)
            .HasForeignKey(x => x.ServiceCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ArtistServiceConfiguration : IEntityTypeConfiguration<ArtistService>
{
    public void Configure(EntityTypeBuilder<ArtistService> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1000);

        builder.HasOne(x => x.ArtistProfile)
            .WithMany(a => a.Services)
            .HasForeignKey(x => x.ArtistProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ServiceCategory)
            .WithMany(c => c.ArtistServices)
            .HasForeignKey(x => x.ServiceCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ArtistPortfolioImageConfiguration : IEntityTypeConfiguration<ArtistPortfolioImage>
{
    public void Configure(EntityTypeBuilder<ArtistPortfolioImage> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.StorageKey).HasMaxLength(300).IsRequired();
        builder.Property(x => x.ImageUrl).HasMaxLength(500).IsRequired();
        builder.Property(x => x.ThumbnailUrl).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Caption).HasMaxLength(300);

        builder.HasOne(x => x.ArtistProfile)
            .WithMany(a => a.PortfolioImages)
            .HasForeignKey(x => x.ArtistProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
