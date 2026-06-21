using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;

namespace ChaletBooking.Web.ViewModels
{
    public class ChaletInspectionVM
    {
        public List<Booking> PendingInspections { get; set; } = new List<Booking>();
    }

    public class ChaletInspectionHistoryVM
    {
        public IEnumerable<Booking> InspectedBookings { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Search functionality
        public string SearchTerm { get; set; }

        // Pagination properties
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
