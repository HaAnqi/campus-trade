namespace CampusTrade.Domain;

public static class DomainConstants
{
    public static class Roles
    {
        public const string User = "User";
        public const string Admin = "Admin";
    }

    public static class ProductStatus
    {
        public const string PendingReview = "PendingReview";
        public const string OnShelf = "OnShelf";
        public const string SoldOut = "SoldOut";
        public const string OffShelf = "OffShelf";
    }

    public static class OrderStatus
    {
        public const string PendingConfirm = "PendingConfirm";
        public const string InProgress = "InProgress";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";
    }

    public static class PaymentStatus
    {
        public const string Unpaid = "Unpaid";
        public const string Paid = "Paid";
    }

    public static class PaymentMethod
    {
        public const string Offline = "Offline";
        public const string Alipay = "Alipay";
        public const string WeChatPay = "WeChatPay";
    }

    public static class Campus
    {
        public const string Weijin = "天津大学卫津路校区";
        public const string Beiyangyuan = "天津大学北洋园校区";

        public static readonly string[] All = [Weijin, Beiyangyuan];
    }

    public static class WantedPostStatus
    {
        public const string Open = "Open";
        public const string Closed = "Closed";
        public const string Fulfilled = "Fulfilled";
    }

    public static class WantedQuoteStatus
    {
        public const string Pending = "Pending";
        public const string Accepted = "Accepted";
        public const string Rejected = "Rejected";
    }

    public static class SupportTicketCategory
    {
        public const string Suggestion = "Suggestion";
        public const string PlatformUpdate = "PlatformUpdate";
        public const string TransactionIssue = "TransactionIssue";
        public const string Appeal = "Appeal";

        public static readonly string[] All = [Suggestion, PlatformUpdate, TransactionIssue, Appeal];
    }

    public static class SupportTicketStatus
    {
        public const string Pending = "Pending";
        public const string Processing = "Processing";
        public const string Resolved = "Resolved";
        public const string Rejected = "Rejected";
    }
}
