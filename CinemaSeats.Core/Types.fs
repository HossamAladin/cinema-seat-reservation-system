namespace CinemaSeats.Core

open System

type SeatStatus =
    | Available
    | Reserved

type SeatGrid = SeatStatus[,]

type Ticket =
    { Id: string
      Customer: string
      Showtime: string
      Row: int
      Col: int
      BookedAt: DateTime }

type BookingError =
    | InvalidSeat of row: int * col: int
    | AlreadyReserved of row: int * col: int
    | InvalidShowtime of string
    | MissingName

type BookingResult =
    | Booked of Ticket
    | Failed of BookingError
