module Tests.TicketsTests

open System
open System.IO
open CinemaSeats.Core
open Tests.TestHelpers

let run () =
    test "Tickets: first ID is TKT-0001" (fun () -> equal "TKT-0001" (Tickets.nextId []))

    test "Tickets: 80 bookings (a full hall) get 80 distinct IDs" (fun () ->
        let all =
            [ for r in 1 .. Layout.rows do
                  for c in 1 .. Layout.cols -> (r, c) ]
            |> List.fold (fun acc (r, c) -> bookOk acc st "Customer" r c) []

        equal 80 all.Length
        equal 80 (all |> List.map (fun t -> t.Id) |> List.distinct |> List.length)
        equal 80 (Layout.countReserved (Layout.fromTickets st all)))

    test "Tickets: nextId continues after the highest existing ID and ignores junk IDs" (fun () ->
        let mk id = { Id = id; Customer = "x"; Showtime = st; Row = 1; Col = 1; BookedAt = now }
        equal "TKT-0008" (Tickets.nextId [ mk "TKT-0003"; mk "TKT-0007"; mk "junk"; mk "TKT-abc" ]))
