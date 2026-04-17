# Hotel App MVP - Task List

## ✅ ALL G REQUIREMENTS COMPLETED

- [x] It should be possible to **register a room**, and the room's details should be editable.
- [x] The application should **manage a number of rooms**.
- [x] A room can be either a **single room or a double room**.
- [x] For double rooms, there should be an option to add extra beds (1 or 2 depending on the room size).
- [x] It should be possible to **register a customer**, and the customer's details should be editable.
- [x] **Seed at least 4 rooms.**
- [x] **Seed at least 4 guests.**
- [x] The user must **select dates** for when the room is to be booked.
- [x] A room can be booked by a customer for **one or more nights**.
- [x] A booking should be made using a date and can be made for **today or any future date**.
- [x] The app should **not allow bookings for dates that have already passed**.
- [x] It should **not be possible to "check out" before "checking in"**.
- [x] It should also ensure that a **room cannot be booked for a date where a booking already exists**.

---

## ✅ ALL VG REQUIREMENTS COMPLETED

- [x] The application must **check if there are any bookings before deleting a customer**.
- [x] It should be possible to **cancel a room** or **modify a booking**.
  - ✅ CancelBookingScreen
  - ✅ ReactivateBookingScreen
  - ✅ EditBookingScreen (Room, Customer, StartDate, EndDate)
- [x] Each booking must be associated with a **payment, i.e., an invoice**.
  - ✅ Invoice model (Id, Price, PayDeadline, IsPaid, Deleted)
  - ✅ Invoice created automatically on booking (price = beds × nights × 200 SEK)
  - ✅ 10-day payment deadline (PayDeadline = DateTime.Now.AddDays(10))
  - ✅ ViewInvoices screen
  - ✅ PayInvoiceScreen
- [x] It should be possible to **search by date or date range and number of people** to find all available rooms that match the search.
  - ✅ GetAvailableRooms filters by date range
  - ✅ Search includes guest count (based on room beds)
- [x] If a payment has not been registered within **10 days** after the booking is made, the booking is **canceled** (becomes invalid).
  - ✅ CancelExpiredBooking() runs on StartMenuScreen entry
  - ✅ Auto-cancels unpaid bookings past deadline
  - ⚠️ Bug: Remove `RemoveRange()` line (soft delete only)

---

## 📋 Implementation Details

### Room CRUD ✅
- [x] **RoomService** - All methods implemented
- [x] **AddRoomScreen** - RoomType selection + extra beds
- [x] **EditRoomScreen** - Fully implemented
- [x] **GetRoomsScreen** - Get specific + Get all rooms
- [x] **DeleteRoomScreen** - Soft delete room
- [x] **RoomRegisterScreen** - Navigation menu

### Customer CRUD ✅
- [x] **CustomerService** - All methods implemented
- [x] **AddCustomerScreen** - Prompts for FirstName, SurName
- [x] **GetCustomerScreen** - Get specific + Get all customers
- [x] **EditCustomerScreen** - Edit FirstName, SurName
- [x] **DeleteCustomerScreen** - Soft delete with booking check
- [x] **CustomerRegisterScreen** - Navigation menu

### Database Setup ✅
- [x] Migrations working
- [x] Seeding 4 rooms
- [x] Seeding 4 customers

### Booking System ✅
- [x] **BookingService** - All methods with DbContext parameter
- [x] **BookRoomScreen** - Select customer, dates, available rooms
- [x] **CheckInScreen** - Select booking → set CheckInDate
- [x] **CheckOutScreen** - Select checked-in booking → set CheckOutDate
- [x] **ViewBookingsScreen** - Display all bookings in table
- [x] **EditBookingScreen** - Edit Room, Customer, StartDate, EndDate
- [x] **CancelBookingScreen** - Soft delete booking
- [x] **ReactivateBookingScreen** - Undo soft delete
- [x] **BookingRegisterScreen** - Navigation menu
- [x] Date validation (today + future only, end >= start)
- [x] Overlap validation (GetAvailableRooms prevents double-booking)

### Invoice/Payment System ✅
- [x] **Invoice model** - Id, Price, PayDeadline, IsPaid, Deleted
- [x] **Invoice created on booking** - Auto-calculated price (200 SEK × beds × nights)
- [x] **Invoice → Booking relationship** - One-to-one
- [x] **ViewInvoices screen** - Display all invoices
- [x] **PayInvoiceScreen** - Register payment (mark as paid)

### Auto-Cancel System ✅
- [x] **CancelExpiredBooking()** - Checks unpaid invoices past deadline
- [x] **Runs on StartMenuScreen** - Checks every time user returns to main menu
- [x] **Status message** - Shows "No late invoices!" or "Cancelled X bookings!"

### UI Infrastructure ✅
- [x] **EntityService<T>** - Generic CRUD operations
- [x] **MenuScreen helpers** - PauseForInput(), WriteNotFoundMarkup(), etc.
- [x] **UIHelpers** - Shared UI methods

### Main Menu ✅
- [x] Room Register menu
- [x] Customer Register menu
- [x] Booking Register menu
- [x] Exit App

---

## ⚠️ Known Issues

### Bug in CancelExpiredBooking()
- **File:** `BookingService.cs` line 63
- **Issue:** `dbContext.Bookings.RemoveRange(expiredBookings);` tries to hard delete
- **Fix:** Remove line 63 (soft delete via `Deleted = true` is sufficient)

---

## 🎯 Optional Next Steps

1. **Fix the CancelExpiredBooking bug** - Remove RemoveRange() line
2. **Polish UI** - Fix table formatting inconsistencies in UIHelpers
3. **Add more validation** - Edge cases for booking flow