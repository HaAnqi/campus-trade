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
}
