# ChaletsBooking — CLAUDE.md

## Project in One Line
ASP.NET MVC (.NET 8) chalet rental platform — bilingual (English/Arabic RTL), three-layer architecture, SQL Server, no test projects.

---

## Quick Commands

```bash
# Build
dotnet build

# Run (from repo root)
dotnet run --project ChaletBooking

# Add EF migration
dotnet ef migrations add <Name> --project ChaletBooking.Infrastructure --startup-project ChaletBooking

# Apply migrations
dotnet ef database update --project ChaletBooking.Infrastructure --startup-project ChaletBooking
```

No test suite exists — there are no test projects in this solution.

---

## Architecture

```
ChaletBooking.Core/              # No dependencies
  Entities/                      # 26 domain models
  Interfaces/                    # IRepository<T>, IUnitOfWork, per-repo interfaces
  Utilities/SD.cs                # All enums + role name constants

ChaletBooking.Infrastructure/    # Depends on Core
  Data/ApplicationDbContext.cs   # EF Core + ASP.NET Identity (47 DbSets)
  Repository/Repository.cs       # Generic IRepository<T> base
  Repository/UnitOfWork.cs       # Exposes all 22 repos + single Save()
  Migrations/

ChaletBooking/                   # Web project, depends on both above
  Areas/Admin/Controllers/       # 21 admin controllers
  Areas/Admin/Views/
  Controllers/                   # Public: BaseController, Home, Booking, Ical, Language
  Views/
  Services/                      # BookingService, WhatsAppService, SipgService, etc.
  ViewModels/
  Resources/                     # .resx files — mirrors Views folder structure
  wwwroot/css/admin.css          # Admin design system (1100+ lines, CSS variables)
  Program.cs                     # DI, middleware, localization, background services
```

---

## Core Patterns (use these every time)

### 1 — Data Access: Unit of Work only
Never inject individual repositories. Always use `IUnitOfWork`:

```csharp
// Single record
var chalet = _unitOfWork.Chalet.Get(c => c.Id == id, includeProperties: "Amenities", tracked: false);

// List
var bookings = _unitOfWork.Booking.GetAll(b => b.Status == BookingStatus.Confirmed,
                                           includeProperties: "Chalet,Payments");

// Create / Update / Delete
_unitOfWork.Amenity.Add(amenity);
_unitOfWork.Amenity.Update(amenity);
_unitOfWork.Amenity.Remove(amenity);
_unitOfWork.Save(); // always required after mutations
```

### 2 — Controller: Form POST success/failure
```csharp
[HttpPost]
public IActionResult Upsert(AmenityVM amenityVM)
{
    if (ModelState.IsValid)
    {
        if (amenityVM.Amenity.Id == 0)
            _unitOfWork.Amenity.Add(amenityVM.Amenity);
        else
            _unitOfWork.Amenity.Update(amenityVM.Amenity);

        _unitOfWork.Save();

        TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar")
            ? "تم الحفظ بنجاح."
            : "Saved successfully.";

        return RedirectToAction(nameof(Index));
    }
    return View(amenityVM); // redisplay form; ModelState errors render automatically
}
```

### 3 — Controller: AJAX / DataTables API endpoints
Group inside `#region API CALLS`. Two required shapes:

```csharp
#region API CALLS

[HttpGet]
public IActionResult GetAll()
{
    var list = _unitOfWork.Amenity.GetAll().ToList();
    return Json(new { data = list });              // DataTables expects { data: [...] }
}

[HttpDelete]
public IActionResult Delete(int? id)
{
    var obj = _unitOfWork.Amenity.Get(u => u.Id == id);
    if (obj == null)
        return Json(new { success = false, message = "Error while deleting" });

    _unitOfWork.Amenity.Remove(obj);
    _unitOfWork.Save();
    return Json(new { success = true, message = "Delete successful" });
}

#endregion
```

### 4 — JavaScript: DataTables + SweetAlert2 delete
Every admin Index page follows this JS file structure:

```javascript
var dataTable;

$(document).ready(function () { loadDataTables(); });

function loadDataTables() {
    const isAr = document.documentElement.lang === 'ar';
    dataTable = $('#tblData').DataTable({
        ajax: { url: '/Admin/Amenity/GetAll' },
        columns: [
            { data: 'id' },
            {
                data: 'name',
                render: function (data, type, row) { return isAr ? row.nameAr : row.name; }
            },
            {
                data: 'id',
                render: function (data) {
                    return `<a href="/Admin/Amenity/Upsert?id=${data}" class="btn btn-outline-primary btn-sm">
                                <i class="bi bi-pencil-square"></i>
                            </a>
                            <a onclick="deleteRecord('/Admin/Amenity/Delete?id=${data}')" class="btn btn-outline-danger btn-sm">
                                <i class="bi bi-trash-fill"></i>
                            </a>`;
                }
            }
        ]
    });
}

function deleteRecord(url) {
    const isAr = document.documentElement.lang === 'ar';
    Swal.fire({
        title: isAr ? 'هل أنت متأكد؟' : 'Are you sure?',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: isAr ? 'نعم، احذفه!' : 'Yes, delete it!'
    }).then(result => {
        if (result.isConfirmed) {
            $.ajax({ url, type: 'DELETE', success: function (data) {
                dataTable.ajax.reload();
                toastr.success(data.message);
            }});
        }
    });
}
```

### 5 — Notifications: TempData → Toastr
TempData keys are `"success"` and `"error"` (lowercase). These are rendered by `_Notification.cshtml` partial included in both layouts. Never use uppercase variants.

```csharp
TempData["success"] = "...";  // ✓
TempData["error"]   = "...";  // ✓
TempData["Success"] = "...";  // ✗ — won't display
```

### 6 — Bilingual entity properties
Arabic field = English field name + `Ar` suffix. Apply to every user-visible string:

```csharp
[Required, MaxLength(100)]
public string Name { get; set; }

[Required, MaxLength(100)]
[DisplayName("Name in Arabic")]
public string NameAr { get; set; }
```

### 7 — Culture detection
```csharp
// In controllers/services
bool isAr = CultureInfo.CurrentCulture.Name.StartsWith("ar");

// In JavaScript
const isAr = document.documentElement.lang === 'ar';
```

### 8 — ViewModels
| Scenario | Pattern |
|---|---|
| Create/Edit form | Thin wrapper VM: `public AmenityVM { Amenity? Amenity; }` |
| Multi-entity display | Composite VM: `public DetailsViewVM { Chalet; IEnumerable<Amenity>; ContactInfo; }` |
| List/Index | Pass `IEnumerable<Entity>` directly — no VM needed |

### 9 — Form validation in views
```html
<input asp-for="Amenity.Name" class="form-control" />
<span asp-validation-for="Amenity.Name" class="text-danger"></span>

@section Scripts {
    @await Html.PartialAsync("_ValidationScriptsPartial")
}
```

---

## Localization Rules

- Every user-facing string must have a key in both `.resx` (en) and `.ar.resx` (ar)
- Resource files mirror view paths: `Resources/Areas/Admin/Views/Amenity/Index.resx`
- Views: `@inject IViewLocalizer Localizer` → `@Localizer["Key"]`
- Controllers: inject `IStringLocalizer<T>` → `_localizer["Key"]`
- **Never hardcode display text** in views or controllers — always use localizer keys

---

## Admin UI Design System

### CSS Variables (`admin.css`)
```css
--admin-primary: #6366f1   /* indigo */
--admin-card-radius: 14px
--admin-body-bg: #f1f5f9
```

### Pattern A — Index / List pages
```html
<div class="admin-page-header">
    <div class="admin-page-header-left">
        <h2 class="admin-page-title">Amenities</h2>
        <p class="admin-page-subtitle">Manage available amenities</p>
    </div>
    <div class="admin-page-header-actions">
        <a asp-action="Upsert" class="btn btn-primary d-flex align-items-center gap-2">
            <i class="bi bi-plus-circle"></i> Create New
        </a>
    </div>
</div>
<div class="card border-0">
    <div class="card-header d-flex align-items-center">
        <h6><i class="bi bi-stars me-2" style="color:var(--admin-primary);"></i> All Amenities</h6>
    </div>
    <div class="card-body p-0">
        <div class="table-responsive">
            <table id="tblData" class="table mb-0 w-100">
                <thead>...</thead>
            </table>
        </div>
    </div>
</div>
@section scripts { <script src="~/js/Amenity.js"></script> }
```

### Pattern B — Upsert / Form / Details pages
```html
<div class="card shadow border-0 my-4">
    <div class="card-header bg-secondary bg-gradient ml-0 py-3">
        <div class="row">
            <div class="col-12 text-center">
                <h2 class="text-white py-2">Create / Edit Amenity</h2>
            </div>
        </div>
    </div>
    <div class="card-body p-4">
        <form>...</form>
    </div>
</div>
```

---

## Public Site Color System
Three runtime-configurable colors from `SiteConfiguration` table:
- **PrimaryColor** — structural backgrounds (navbar, footer, mobile sidenav)
- **AccentColor** — text & headings on white (h1/h2/h5, nav brand, nav links)
- **SecondaryColor** — interactive elements (buttons, icons, hover states)

Injected as CSS custom properties in `_Layout.cshtml`.

---

## RTL / Arabic
- `<html dir="rtl" lang="ar">` set automatically by middleware when Arabic locale is active
- `site.css` contains `[dir="rtl"]` overrides for: sidenav slide direction, close button position, navbar alignment
- When using Bootstrap directional utilities (`ms-auto`, `me-2`, `ps-3`, etc.) always test both locales

---

## Roles (SD.cs)
```csharp
SD.Role_Administrator
SD.Role_BookingCoordinator
SD.Role_Marketer
SD.Role_GeneralWorker
```

## Key Enums (SD.cs)
`BookingStatus`, `PaymentMethod`, `RefundStatus`, `BookingMode`, `BookingSource`, `CouponType`, `InspectionStatus`

---

## Background Services (registered in Program.cs)
| Service | Purpose |
|---|---|
| `BookingCleanupService` | Expires stale pending bookings |
| `BookingSyncService` | Syncs external bookings (Booking.com, Airbnb) every 5 min |
| `MessageBackgroundService` | Processes queued WhatsApp/SMS messages |

---

## New Admin Feature Checklist
- [ ] Entity in `ChaletBooking.Core/Entities/` (include `NameAr` for all visible strings)
- [ ] Repository interface in `ChaletBooking.Core/Interfaces/`
- [ ] Repository implementation in `ChaletBooking.Infrastructure/Repository/`
- [ ] Add property to `UnitOfWork.cs` and wire in constructor
- [ ] Add to `IUnitOfWork.cs` interface
- [ ] Add `DbSet<T>` to `ApplicationDbContext.cs`
- [ ] Create EF migration (`dotnet ef migrations add ...`)
- [ ] Admin controller in `Areas/Admin/Controllers/` with `[Authorize(Roles = "...")]`
- [ ] Index view (Pattern A) + JS file for DataTables
- [ ] Upsert view (Pattern B) with `asp-validation-for` spans
- [ ] Resource files: `.resx` + `.ar.resx` for every user-facing string
- [ ] Register controller in `_LayoutAdmin.cshtml` nav if needed

---

## Hard Rules — Never Do These

| Rule | Why |
|---|---|
| Never inject individual repositories | Always use `IUnitOfWork` |
| Never use `bg-success` or `bg-warning` on `.card-header` | `admin.css:418` forces `background: #fff !important`; no override exists for these — causes white-on-white text |
| Never use `TempData["Success"]` (capital S) or `TempData["Error"]` | Only lowercase keys are read by `_Notification.cshtml` |
| Never hardcode display strings | Use localizer keys; missing Arabic key = broken Arabic UI |
| Never call `_unitOfWork.Save()` before all mutations are staged | Single save per request — batch all changes first |
| Never add public admin routes without `[Authorize]` | Role-based security is enforced at controller level |
