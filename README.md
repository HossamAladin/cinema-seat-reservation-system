# Cinema Seat Reservation System (PL-3, 2026-2027)

A cinema seat booking application written in F# with a Windows Forms GUI.
The core logic is a separate library with no GUI code, so it can be tested without a window.

## Features
- 8 x 10 seat layout (2D array), one seat map per showtime
- Select a seat by row and column, double-booking is prevented
- Unique ticket ID per booking (TKT-0001, TKT-0002, ...)
- Ticket details (ID, customer, showtime, seat, time) saved to data/tickets.csv
- Reserved seats are restored when the application restarts

## How to run
Requires the .NET 8 SDK on Windows.

    dotnet run --project CinemaSeats.App       (the GUI)
    dotnet run --project CinemaSeats.Tests     (the automated tests)

## Project structure and owners
| Part | Files | Owner |
|---|---|---|
| 1. Seat layout and state | CinemaSeats.Core/Layout.fs | Mohab7771 |
| 2. Selection and validation | CinemaSeats.Core/Validation.fs | Mohamed-gamal005 |
| 3. Booking and duplicate prevention | CinemaSeats.Core/Booking.fs, Service.fs | mohammedmaher212006 |
| 4. Ticket model and unique ID | CinemaSeats.Core/Tickets.fs | omarrostom |
| 5. File storage and loading | CinemaSeats.Core/Storage.fs | shironico-21 |
| 6. GUI, setup and integration | CinemaSeats.App/ | HossamAladin |

Shared types: CinemaSeats.Core/Types.fs. Each part is explained in the docs folder.
