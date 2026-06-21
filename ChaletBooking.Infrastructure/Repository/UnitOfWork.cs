using ChaletBooking.Core.Interfaces;
using ChaletBooking.Infrastructure.Data;
using ChaletBooking.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;
        public IChaletRepository Chalet { get; private set; }
        public IAmenityRepository Amenity { get; private set; }
        public IMainAmenityRepository MainAmenity { get; private set; }
        public IChaletAmenityRepository ChaletAmenity { get; private set; }
        public IChaletMainAmenityRepository ChaletMainAmenity { get; private set; }
        public ISocialMediaRepository SocialMedia { get; private set; }
        public IContactInfoRepository ContactInfo { get; private set; }
        public IBookingRepository Booking { get; private set; }
        public IDinnerOptionRepository DinnerOption { get; private set; }
        public ITermsConditionsRepository TermsConditions { get; private set; }
        public IBookingDinnerOptionRepository BookingDinnerOption { get; private set; }
        public IPartyCoordinatorRepository PartyCoordinator { get; private set; }
        public IPaymentRepository Payment { get; private set; }
        public IExpenseCategoryRepository ExpenseCategory { get; private set; }
        public IExpenseRepository Expense { get; private set; }
        public ICouponRepository Coupon { get; private set; }
        public IPriceAdjustmentRepository PriceAdjustment { get; private set; }
        public IBookingSecurityDepositRepository BookingSecurityDeposit { get; private set; }
        public IDinnerPaymentRepository DinnerPayment { get; private set; }

        // NEW REPOSITORIES
        public IMealTypeRepository MealType { get; private set; }
        public IAddOnRepository AddOn { get; private set; }
        public IChaletMealConfigRepository ChaletMealConfig { get; private set; }
        public IBookingMealSelectionRepository BookingMealSelection { get; private set; }
        public IBookingAddOnSelectionRepository BookingAddOnSelection { get; private set; }
        public IAuditLogRepository AuditLog { get; private set; }
        public IChaletReviewRepository ChaletReview { get; private set; }
        public IChaletReviewSummaryRepository ChaletReviewSummary { get; private set; }


        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;

            Chalet = new ChaletRepository(db);
            Amenity = new AmenityRepository(db);
            MainAmenity = new MainAmenityRepository(db);
            ChaletAmenity = new ChaletAmenityRepository(db);
            ChaletMainAmenity = new ChaletMainAmenityRepository(db);
            SocialMedia = new SocialMediaRepository(db);
            ContactInfo = new ContactInfoRepository(db);
            Booking = new BookingRepository(db);
            DinnerOption = new DinnerOptionRepository(db);
            TermsConditions = new TermsConditionsRepository(db);
            BookingDinnerOption = new BookingDinnerOptionRepository(db);
            PartyCoordinator = new PartyCoordinatorRepository(db);
            Payment = new PaymentRepository(db);
            ExpenseCategory = new ExpenseCategoryRepository(db);
            Expense = new ExpenseRepository(db);
            Coupon = new CouponRepository(db);
            PriceAdjustment = new PriceAdjustmentRepository(db);
            BookingSecurityDeposit = new BookingSecurityDepositRepository(db);
            DinnerPayment = new DinnerPaymentRepository(db);

            // Initialize new repositories
            MealType = new MealTypeRepository(db);
            AddOn = new AddOnRepository(db);
            ChaletMealConfig = new ChaletMealConfigRepository(db);
            BookingMealSelection = new BookingMealSelectionRepository(db);
            BookingAddOnSelection = new BookingAddOnSelectionRepository(db);
            AuditLog = new AuditLogRepository(db);
            ChaletReview = new ChaletReviewRepository(db);
            ChaletReviewSummary = new ChaletReviewSummaryRepository(db);
        }

        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
