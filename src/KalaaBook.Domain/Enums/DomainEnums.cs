namespace KalaaBook.Domain.Enums;

public enum UserRole
{
    Customer = 1,
    Artist = 2,
    Admin = 3
}

public enum OtpPurpose
{
    Login = 1
}

public enum ArtistType
{
    Individual = 1,
    Salon = 2
}

public enum ProfileStatus
{
    Draft = 1,
    PendingApproval = 2,
    Approved = 3,
    Rejected = 4
}

public enum ServiceLocationType
{
    Home = 1,
    Salon = 2
}

public enum BookingStatus
{
    PaymentPending = 1,
    Requested = 2,
    Accepted = 3,
    Declined = 4,
    Expired = 5,
    Cancelled = 6,
    Completed = 7
}

public enum CancelledBy
{
    Customer = 1,
    Artist = 2,
    Admin = 3
}

public enum PaymentStatus
{
    Created = 1,
    Captured = 2,
    Failed = 3,
    Refunded = 4
}

public enum RefundStatus
{
    Pending = 1,
    Processed = 2,
    Failed = 3
}

public enum RefundReason
{
    ArtistDeclined = 1,
    Expired = 2,
    AdminManual = 3,
    CustomerCancelled = 4
}

public enum NotificationChannel
{
    WhatsApp = 1,
    Sms = 2,
    Email = 3
}

public enum NotificationStatus
{
    Pending = 1,
    Sent = 2,
    Failed = 3
}
