using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Utilities
{
    public static class SD
    {
        public const string Role_Administrator = "Administrator - المدير";
        public const string Role_BookingCoordinator = "BookingCoordinator - منسق حجوزات";
        public const string Role_Marketer = "Marketer - المسوق";
        public const string Role_GeneralWorker = "GeneralWorker - العامل العادي";
    }

    public enum InspectionStatus
    {
        Pending,
        Passed,
        Failed
    }

    public enum RefundStatus
    {
        [Description("Pending")]
        Pending = 0,
        [Description("Refunded")]
        Refunded = 1,
        [Description("Withheld")]
        Withheld = 2,
        [Description("Partially Refunded")]
        PartiallyRefunded = 3,  // NEW - for partial refunds
        [Description("Failed")]
        Failed = 4  // NEW - for failed SIPG refund attempts
    }

    public enum BookingStatus
    {
        Pending,
        Confirmed,
        Cancelled,
        Completed,
        PaymentProcessing,
        PaymentFailed,
        PaymentPending,
        AwaitingPaymentVerification  // Manual transfer receipt uploaded, awaiting admin approval
    }

    public enum PaymentMethod
    {
        OnlineGateway = 0,   // SIPG payment gateway (existing)
        CashOnArrival = 1,   // Guest pays upon arrival
        ManualTransfer = 2   // Bank/wallet transfer with receipt upload
    }

    public enum CouponType
    {
        Percentage,
        FixedAmount
    }

    public enum BookingSource
    {
        Direct = 0,
        BookingCom = 1,
        Airbnb = 2
    }

    public enum BookingMode
    {
        FullDay     = 0,   // multi-day overnight stays (default)
        EveningSlot = 1    // single calendar day, evening window, no overnight
    }

    public enum InitialPaymentType
    {
        Percentage  = 0,   // percentage of TotalPrice
        FixedAmount = 1    // fixed OMR amount
    }

    public enum ReviewStatus
    {
        Pending  = 0,
        Approved = 1,
        Rejected = 2
    }
}

