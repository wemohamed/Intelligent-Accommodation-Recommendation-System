using ChaletBooking.Core.Entities;

namespace ChaletBooking.Core.Interfaces
{
    public interface IMealTypeRepository : IRepository<MealType>
    {
        void Update(MealType entity);
        IEnumerable<MealType> GetActiveMeals();
        IEnumerable<MealType> GetMealsByCategory(string category);
    }

    public interface IAddOnRepository : IRepository<AddOn>
    {
        void Update(AddOn entity);
        IEnumerable<AddOn> GetActiveAddOns();
    }

    public interface IChaletMealConfigRepository : IRepository<ChaletMealConfig>
    {
        IEnumerable<MealType> GetAvailableMealsForChalet(int chaletId);
        ChaletMealConfig GetConfigForMeal(int chaletId, int mealTypeId);
        void Update(ChaletMealConfig config);
    }

    public interface IBookingMealSelectionRepository : IRepository<BookingMealSelection>
    {
        IEnumerable<BookingMealSelection> GetByBookingId(int bookingId);
        IEnumerable<BookingMealSelection> GetByDateRange(DateTime startDate, DateTime endDate);
        void RemoveByBookingId(int bookingId);
        void RemoveRange(IEnumerable<BookingMealSelection> existingMealSelections);
        void Update(BookingMealSelection meal);
    }

    public interface IBookingAddOnSelectionRepository : IRepository<BookingAddOnSelection>
    {
        IEnumerable<BookingAddOnSelection> GetByBookingId(int bookingId);
        void RemoveByBookingId(int bookingId);
        void RemoveRange(IEnumerable<BookingAddOnSelection> existingAddOnSelections);
        void Update(BookingAddOnSelection addOn);
    }
}