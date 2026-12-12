using KalaaBook.Domain.Common;
using KalaaBook.Domain.Enums;

namespace KalaaBook.Domain.Entities;

public class BookingStatusHistory : BaseEntity
{
    public Guid BookingId { get; set; }
    public BookingStatus FromStatus { get; set; }
    public BookingStatus ToStatus { get; set; }
    public Guid? ChangedByUserId { get; set; }
    public string? Note { get; set; }

    public Booking Booking { get; set; } = null!;
}
