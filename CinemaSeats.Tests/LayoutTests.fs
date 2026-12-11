module Tests.LayoutTests

open System
open System.IO
open CinemaSeats.Core
open Tests.TestHelpers

let run () =
    test "Layout: initial grid is 8x10 and every seat is Available" (fun () ->
        let g = Layout.emptyGrid ()
        equal 8 (Array2D.length1 g)
        equal 10 (Array2D.length2 g)
        equal 80 (Layout.countAvailable g)
        equal 0 (Layout.countReserved g))

    test "Layout: inRange accepts the four corners" (fun () ->
        let g = Layout.emptyGrid ()
        check (Layout.inRange g 1 1 && Layout.inRange g 1 10 && Layout.inRange g 8 1 && Layout.inRange g 8 10) "corner rejected")

    test "Layout: inRange rejects 0, negative and too-large indices" (fun () ->
        let g = Layout.emptyGrid ()
        for (r, c) in [ (0, 1); (1, 0); (9, 1); (1, 11); (-1, -1); (100, 100) ] do
            check (not (Layout.inRange g r c)) (sprintf "(%d,%d) should be out of range" r c))

    test "Layout: statusAt returns None for a non-existent seat" (fun () ->
        equal None (Layout.statusAt (Layout.emptyGrid ()) 99 99))

    test "Layout: reserve marks only that seat Reserved" (fun () ->
        let g = Layout.reserve (Layout.emptyGrid ()) 3 4
        equal (Some Reserved) (Layout.statusAt g 3 4)
        equal (Some Available) (Layout.statusAt g 3 5)
        equal 1 (Layout.countReserved g))

    test "Layout: reserve is immutable (original grid is unchanged)" (fun () ->
        let original = Layout.emptyGrid ()
        let _ = Layout.reserve original 1 1
        equal (Some Available) (Layout.statusAt original 1 1))

    test "Layout: fromTickets only uses tickets of the requested showtime" (fun () ->
        let tickets = bookOk (bookOk [] "18:00" "A" 1 1) "20:30" "B" 2 2
        let g18 = Layout.fromTickets "18:00" tickets
        equal (Some Reserved) (Layout.statusAt g18 1 1)
        equal (Some Available) (Layout.statusAt g18 2 2))
