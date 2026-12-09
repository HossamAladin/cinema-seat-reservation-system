# Part 2 — Seat Selection and Validation

## Overview
`CinemaSeats.Core/Validation.fs` checks whether a requested booking is valid before creating any ticket. Keeping validation inside `CinemaSeats.Core` rather than the GUI keeps the logic pure and easy to test.

## Functions
- `normalizeName name`: Returns `""` for `null`; otherwise replaces control characters (tabs and newlines) with spaces so they cannot break the one-line CSV format, then trims leading and trailing spaces.
- `showtimeCheck` (private): Verifies that the showtime is listed in `Layout.showtimes`, otherwise returns `Some (InvalidShowtime showtime)`.
- `seatCheck` (private): Matches `Layout.statusAt grid row col`:
  - `None` -> `Some (InvalidSeat (row, col))`
  - `Some Reserved` -> `Some (AlreadyReserved (row, col))`
  - `Some Available` -> `None`
- `nameCheck` (private): Returns `Some MissingName` if the cleaned customer name is empty.
- `validate grid showtime customer row col`: Runs `[ showtimeCheck; seatCheck; nameCheck ]` in order with `List.tryPick`, returning the first `Some error` or `None` if everything is valid.
- `describeError error`: Pattern-matches every `BookingError` case and returns a clear message for the GUI.