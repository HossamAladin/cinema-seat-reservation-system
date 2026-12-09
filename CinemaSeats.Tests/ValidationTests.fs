module Tests.ValidationTests

open System
open System.IO
open CinemaSeats.Core
open Tests.TestHelpers

let run () =
    test "Validation: invalid row/column indices fail safely (no exception)" (fun () ->
        for (r, c) in [ (0, 1); (1, 0); (9, 1); (1, 11); (-5, 100); (Int32.MaxValue, Int32.MinValue) ] do
            equal (Failed(InvalidSeat(r, c))) (book [] st "Hossam" r c))

    test "Validation: missing / blank / null customer name is rejected" (fun () ->
        for name in [ ""; "   "; "\t\n"; null ] do
            equal (Failed MissingName) (book [] st name 1 1))

    test "Validation: unknown or empty showtime is rejected" (fun () ->
        equal (Failed(InvalidShowtime "99:99")) (book [] "99:99" "Hossam" 1 1)
        equal (Failed(InvalidShowtime "")) (book [] "" "Hossam" 1 1))

    test "Validation: customer name is trimmed and control characters removed" (fun () ->
        match book [] st "  Ali\tHassan\n " 1 1 with
        | Booked t -> equal "Ali Hassan" t.Customer
        | Failed e -> failwithf "%A" e)

    test "Validation: every BookingError has a non-empty message" (fun () ->
        for e in [ InvalidSeat(1, 1); AlreadyReserved(1, 1); InvalidShowtime "x"; MissingName ] do
            check (Validation.describeError e <> "") "empty message")

    test "Validation: valid input passes (no error)" (fun () ->
        equal None (Validation.validate (Layout.emptyGrid ()) st "Hossam" 1 1))

    test "Validation: showtime is reported before seat and name problems" (fun () ->
        equal (Some(InvalidShowtime "x")) (Validation.validate (Layout.emptyGrid ()) "x" "" 0 0))

    test "Validation: already reserved seat is rejected" (fun () ->
        let grid = Layout.reserve (Layout.emptyGrid ()) 2 2
        equal (Some(AlreadyReserved(2, 2))) (Validation.validate grid st "Mohamed" 2 2))

    test "Validation: Arabic customer name is accepted" (fun () ->
        equal None (Validation.validate (Layout.emptyGrid ()) st "محمد جمال" 1 1))