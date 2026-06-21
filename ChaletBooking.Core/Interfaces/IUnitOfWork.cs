using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Interfaces
{
    public interface IUnitOfWork
    {
        IChaletRepository Chalet { get; }
        IAmenityRepository Amenity{ get; }
        IMainAmenityRepository MainAmenity { get; }
        IChaletAmenityRepository ChaletAmenity { get; }
        IChaletMainAmenityRepository ChaletMainAmenity { get; }
        IContactInfoRepository ContactInfo { get; }
        ISocialMediaRepository SocialMedia { get; }
        IBookingRepository Booking { get; }
        IDinnerOptionRepository DinnerOption { get; }
        ITermsConditionsRepository TermsConditions { get; }
        IBookingDinnerOptionRepository BookingDinnerOption { get; }
        IPartyCoordinatorRepository PartyCoordinator { get; }
        IPaymentRepository Payment { get; }
        IExpenseCategoryRepository ExpenseCategory { get; }
        IExpenseRepository Expense { get; }
        ICouponRepository Coupon { get; }
        IPriceAdjustmentRepository PriceAdjustment { get; }
        IBookingSecurityDepositRepository BookingSecurityDeposit { get; }
        IDinnerPaymentRepository DinnerPayment { get; }

        // NEW REPOSITORIES
        IMealTypeRepository MealType { get; }
        IAddOnRepository AddOn { get; }
        IChaletMealConfigRepository ChaletMealConfig { get; }
        IBookingMealSelectionRepository BookingMealSelection { get; }
        IBookingAddOnSelectionRepository BookingAddOnSelection { get; }
        IAuditLogRepository AuditLog { get; }
        IChaletReviewRepository ChaletReview { get; }
        IChaletReviewSummaryRepository ChaletReviewSummary { get; }

        void Save();
    }
}
