using Microsoft.EntityFrameworkCore;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Infrastructure.Data;

namespace ChaletBooking.Infrastructure.Repository
{
    public class MealTypeRepository(ApplicationDbContext db) : Repository<MealType>(db), IMealTypeRepository
    {
        private readonly ApplicationDbContext _db = db;

        public void Update(MealType entity)
        {
            _db.MealTypes.Update(entity);
        }

        public IEnumerable<MealType> GetActiveMeals()
        {
            return _db.MealTypes.Where(m => m.IsActive).ToList();
        }

        public IEnumerable<MealType> GetMealsByCategory(string category)
        {
            return _db.MealTypes.Where(m => m.MealCategory == category && m.IsActive).ToList();
        }
    }

    // AddOn Repository
    public class AddOnRepository(ApplicationDbContext db) : Repository<AddOn>(db), IAddOnRepository
    {
        private readonly ApplicationDbContext _db = db;

        public void Update(AddOn entity)
        {
            _db.AddOns.Update(entity);
        }

        public IEnumerable<AddOn> GetActiveAddOns()
        {
            return _db.AddOns.Where(a => a.IsActive).ToList();
        }
    }

    // ChaletMealConfig Repository
    public class ChaletMealConfigRepository(ApplicationDbContext db) : Repository<ChaletMealConfig>(db), IChaletMealConfigRepository
    {
        private readonly ApplicationDbContext _db = db;

        public IEnumerable<MealType> GetAvailableMealsForChalet(int chaletId)
        {
            return _db.ChaletMealConfigs
                .Where(c => c.ChaletId == chaletId && c.IsActive)
                .Include(c => c.MealType)
                .Select(c => c.MealType)
                .ToList();
        }

        public ChaletMealConfig GetConfigForMeal(int chaletId, int mealTypeId)
        {
            return _db.ChaletMealConfigs
                .FirstOrDefault(c => c.ChaletId == chaletId && c.MealTypeId == mealTypeId);
        }

        public void Update(ChaletMealConfig config)
        {
            _db.ChaletMealConfigs.Update(config);
        }
    }

    // BookingMealSelection Repository
    public class BookingMealSelectionRepository(ApplicationDbContext db) : Repository<BookingMealSelection>(db), IBookingMealSelectionRepository
    {
        private readonly ApplicationDbContext _db = db;

        public IEnumerable<BookingMealSelection> GetByBookingId(int bookingId)
        {
            return _db.BookingMealSelections
                .Where(b => b.BookingId == bookingId)
                .Include(b => b.BreakfastType)
                .Include(b => b.DinnerType)
                .Include(b => b.Payment)
                .ToList();
        }

        public IEnumerable<BookingMealSelection> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            return _db.BookingMealSelections
                .Where(b => b.Date >= startDate && b.Date <= endDate)
                .Include(b => b.Booking)
                .Include(b => b.BreakfastType)
                .Include(b => b.DinnerType)
                .ToList();
        }

        public void RemoveByBookingId(int bookingId)
        {
            var selections = _db.BookingMealSelections.Where(b => b.BookingId == bookingId);
            _db.BookingMealSelections.RemoveRange(selections);
        }

        public void RemoveRange(IEnumerable<BookingMealSelection> existingMealSelections)
        {
            _db.BookingMealSelections.RemoveRange(existingMealSelections);
        }

        public void Update(BookingMealSelection newBookingMealSelection)
        {
            _db.BookingMealSelections.Update(newBookingMealSelection);
        }
    }

    // BookingAddOnSelection Repository
    public class BookingAddOnSelectionRepository(ApplicationDbContext db) : Repository<BookingAddOnSelection>(db), IBookingAddOnSelectionRepository
    {
        private readonly ApplicationDbContext _db = db;

        public IEnumerable<BookingAddOnSelection> GetByBookingId(int bookingId)
        {
            return _db.BookingAddOnSelections
                .Where(b => b.BookingId == bookingId)
                .Include(b => b.AddOn)
                .Include(b => b.Payment)
                .ToList();
        }

        public void RemoveByBookingId(int bookingId)
        {
            var selections = _db.BookingAddOnSelections.Where(b => b.BookingId == bookingId);
            _db.BookingAddOnSelections.RemoveRange(selections);
        }

        public void RemoveRange(IEnumerable<BookingAddOnSelection> existingAddOnSelections)
        {
            _db.BookingAddOnSelections.RemoveRange(existingAddOnSelections);
        }

        public void Update(BookingAddOnSelection newBookingAddOnSelection)
        {
            _db.BookingAddOnSelections.Update(newBookingAddOnSelection);
        }
    }
}