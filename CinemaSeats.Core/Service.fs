module CinemaSeats.Core.Service

open System

type BookOutcome =
    | Confirmed of Ticket * Ticket list
    | Rejected of BookingError
    | SaveFailed of string

let bookAndSave path (tickets: Ticket list) (now: DateTime) showtime customer row col : BookOutcome =
    match Booking.book tickets now showtime customer row col with
    | Failed error -> Rejected error
    | Booked ticket ->
        let updated = tickets @ [ ticket ]

        match Storage.saveAll path updated with
        | Ok() -> Confirmed(ticket, updated)
        | Error message -> SaveFailed message
