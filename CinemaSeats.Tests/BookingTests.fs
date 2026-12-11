module Tests.BookingTests

open System
open System.IO
open CinemaSeats.Core
open Tests.TestHelpers

let run () =
    test "Booking: valid seat is booked with correct details" (fun () ->
        match book [] st "Hossam" 3 4 with
        | Booked t ->
            equal "TKT-0001" t.Id
            equal "Hossam" t.Customer
            equal st t.Showtime
            equal (3, 4) (t.Row, t.Col)
        | Failed e -> failwithf "expected success, got %A" e)

    test "Booking: seat becomes Reserved after booking" (fun () ->
        let tickets = bookOk [] st "Hossam" 3 4
        equal (Some Reserved) (Layout.statusAt (Layout.fromTickets st tickets) 3 4))

    test "Booking: booking the same seat again is rejected (double-booking)" (fun () ->
        let tickets = bookOk [] st "Hossam" 3 4
        equal (Failed(AlreadyReserved(3, 4))) (book tickets st "Someone Else" 3 4))

    test "Booking: same seat at a different showtime is allowed" (fun () ->
        let tickets = bookOk [] "18:00" "A" 3 4
        match book tickets "20:30" "B" 3 4 with
        | Booked _ -> ()
        | Failed e -> failwithf "should be allowed, got %A" e)
