module Tests.ServiceTests

open System
open System.IO
open CinemaSeats.Core
open Tests.TestHelpers

let run () =
    test "Service: confirmed booking is saved to the file" (fun () ->
        withTempDir (fun dir ->
            let path = Path.Combine(dir, "tickets.csv")
            match Service.bookAndSave path [] now st "Hossam" 2 2 with
            | Service.Confirmed(t, updated) ->
                equal 1 updated.Length
                equal (Ok [ t ]) (Storage.loadAll path)
            | other -> failwithf "unexpected %A" other))

    test "Service: duplicate is rejected and the file is NOT changed" (fun () ->
        withTempDir (fun dir ->
            let path = Path.Combine(dir, "tickets.csv")
            match Service.bookAndSave path [] now st "Hossam" 2 2 with
            | Service.Confirmed(_, tickets) ->
                let before = File.ReadAllText path
                equal (Service.Rejected(AlreadyReserved(2, 2))) (Service.bookAndSave path tickets now st "Other" 2 2)
                equal before (File.ReadAllText path)
            | other -> failwithf "unexpected %A" other))

    test "Service: invalid input is rejected and creates no file" (fun () ->
        withTempDir (fun dir ->
            let path = Path.Combine(dir, "tickets.csv")
            equal (Service.Rejected MissingName) (Service.bookAndSave path [] now st "" 1 1)
            equal (Service.Rejected(InvalidSeat(0, 0))) (Service.bookAndSave path [] now st "Ali" 0 0)
            check (not (File.Exists path)) "file should not exist"))

    test "Service: failed save reports SaveFailed (no ticket is produced)" (fun () ->
        withTempDir (fun dir ->
            let blocker = Path.Combine(dir, "blocker")
            File.WriteAllText(blocker, "file")
            match Service.bookAndSave (Path.Combine(blocker, "x", "t.csv")) [] now st "Ali" 1 1 with
            | Service.SaveFailed msg -> check (msg <> "") "empty message"
            | other -> failwithf "unexpected %A" other))

    test "Service: several bookings work and reserved seats survive a 'restart'" (fun () ->
        withTempDir (fun dir ->
            let path = Path.Combine(dir, "tickets.csv")
            let seats = [ (1, 1); (1, 2); (4, 5); (8, 10); (3, 3) ]

            let final =
                seats
                |> List.fold
                    (fun tickets (r, c) ->
                        match Service.bookAndSave path tickets now st "Ali" r c with
                        | Service.Confirmed(_, updated) -> updated
                        | other -> failwithf "unexpected %A" other)
                    []

            equal 5 (final |> List.map (fun t -> t.Id) |> List.distinct |> List.length)
            match Storage.loadAll path with
            | Ok reloaded ->
                equal final reloaded
                let grid = Layout.fromTickets st reloaded
                for (r, c) in seats do
                    equal (Some Reserved) (Layout.statusAt grid r c)
                equal 5 (Layout.countReserved grid)
                match Service.bookAndSave path reloaded now st "Sara" 6 6 with
                | Service.Confirmed(t, _) -> equal "TKT-0006" t.Id
                | other -> failwithf "unexpected %A" other
            | Error e -> failwith e))
