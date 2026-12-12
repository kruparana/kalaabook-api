using KalaaBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KalaaBook.Infrastructure.Persistence.Configurations;

public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.BookingNumber).HasMaxLength(32).IsRequired();
        builder.Property(x => x.ServiceNameSnapshot).HasMaxLength(150).IsRequired();
        builder.Property(x => x.ServiceLocationType).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.ServiceAddress).HasMaxLength(400);
        builder.Property(x => x.CustomerName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.CustomerPhone).HasMaxLength(20).IsRequired();
        builder.Property(x => x.CustomerNote).HasMaxLength(500);
        builder.Property(x => x.ReceiptNumber).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.DeclineReason).HasMaxLength(500);
        builder.Property(x => x.CancelledBy).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.CancellationReason).HasMaxLength(500);

        // SQL Server rowversion concurrency token to prevent accept vs expiry race conditions
        builder.Property(x => x.Version).IsRowVersion();

        builder.HasIndex(x => x.BookingNumber).IsUnique();
        builder.HasIndex(x => x.ReceiptNumber).IsUnique();
        builder.HasIndex(x => new { x.ArtistProfileId, x.Status });
        builder.HasIndex(x => new { x.Status, x.ExpiresAtUtc });

        builder.HasOne(x => x.Customer)
            .WithMany(u => u.CustomerBookings)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ArtistProfile)
            .WithMany(a => a.Bookings)
            .HasForeignKey(x => x.ArtistProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ArtistService)
            .WithMany(s => s.Bookings)
            .HasForeignKey(x => x.ArtistServiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class BookingStatusHistoryConfiguration : IEntityTypeConfiguration<BookingStatusHistory>
{
    public void Configure(EntityTypeBuilder<BookingStatusHistory> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FromStatus).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.ToStatus).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.Note).HasMaxLength(500);

        builder.HasOne(x => x.Booking)
            .WithMany(b => b.StatusHistory)
            .HasForeignKey(x => x.BookingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Provider).HasMaxLength(30).IsRequired();
        builder.Property(x => x.RazorpayOrderId).HasMaxLength(100).IsRequired();
        builder.Property(x => x.RazorpayPaymentId).HasMaxLength(100);
        builder.Property(x => x.Currency).HasMaxLength(10).IsRequired();
        builder.Property(x => x.Method).HasMaxLength(30);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.FailureReason).HasMaxLength(500);

        builder.HasIndex(x => x.RazorpayOrderId).IsUnique();
        builder.HasIndex(x => x.RazorpayPaymentId).IsUnique();

        builder.HasOne(x => x.Booking)
            .WithMany(b => b.Payments)
            .HasForeignKey(x => x.BookingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class RefundConfiguration : IEntityTypeConfiguration<Refund>
{
    public void Configure(EntityTypeBuilder<Refund> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RazorpayRefundId).HasMaxLength(100);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.Reason).HasConversion<string>().HasMaxLength(30).IsRequired();

        builder.HasOne(x => x.Payment)
            .WithMany(p => p.Refunds)
            .HasForeignKey(x => x.PaymentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class WebhookEventConfiguration : IEntityTypeConfiguration<WebhookEvent>
{
    public void Configure(EntityTypeBuilder<WebhookEvent> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Provider).HasMaxLength(30).IsRequired();
        builder.Property(x => x.EventId).HasMaxLength(120).IsRequired();
        builder.Property(x => x.EventType).HasMaxLength(100).IsRequired();
        builder.Property(x => x.PayloadJson).IsRequired();

        builder.HasIndex(x => x.EventId).IsUnique();
    }
}
