module CinemaSeats.Core.Booking

open System

let book (tickets: Ticket list) (now: DateTime) showtime customer row col : BookingResult =
    let grid = Layout.fromTickets showtime tickets

    match Validation.validate grid showtime customer row col with
    | Some error -> Failed error
    | None ->
        Booked
            { Id = Tickets.nextId tickets
              Customer = Validation.normalizeName customer
              Showtime = showtime
              Row = row
              Col = col
              BookedAt = DateTime(now.Ticks - now.Ticks % TimeSpan.TicksPerSecond) }
