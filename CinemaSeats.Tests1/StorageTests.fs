module Tests.StorageTests

open System
open System.IO
open CinemaSeats.Core
open Tests.TestHelpers

let run () =
    test "Storage: save then load returns identical tickets (commas, quotes, Arabic)" (fun () ->
        withTempDir (fun dir ->
            let path = Path.Combine(dir, "tickets.csv")
            let tickets =
                bookOk [] st "Smith, John \"Johnny\"" 1 1
                |> fun t -> bookOk t "20:30" "حسام الدين" 2 3

            equal (Ok()) (Storage.saveAll path tickets)
            equal (Ok tickets) (Storage.loadAll path)))

    test "Storage: saved file contains customer, showtime, seat and ticket ID" (fun () ->
        withTempDir (fun dir ->
            let path = Path.Combine(dir, "tickets.csv")
            let tickets = bookOk [] "20:30" "Hossam" 5 7
            Storage.saveAll path tickets |> ignore
            let content = File.ReadAllText path
            for expected in [ "TKT-0001"; "Hossam"; "20:30"; "5,7"; "TicketId,Customer,Showtime,Row,Col,BookedAt" ] do
                check (content.Contains expected) (sprintf "file does not contain '%s':\n%s" expected content)))

    test "Storage: missing file loads as an empty list" (fun () ->
        withTempDir (fun dir -> equal (Ok []) (Storage.loadAll (Path.Combine(dir, "nope.csv")))))

    test "Storage: save creates a missing folder" (fun () ->
        withTempDir (fun dir ->
            let path = Path.Combine(dir, "new", "folder", "tickets.csv")
            equal (Ok()) (Storage.saveAll path [])
            check (File.Exists path) "file not created"))

    test "Storage: damaged line is reported with its line number" (fun () ->
        withTempDir (fun dir ->
            let path = Path.Combine(dir, "tickets.csv")
            File.WriteAllLines(path, [ Storage.header; "TKT-0001,Ali,18:00,1,1,2026-12-01 18:30:15"; "garbage line" ])
            match Storage.loadAll path with
            | Error msg -> check (msg.Contains "line 3") msg
            | Ok _ -> failwith "expected an error"))

    test "Storage: duplicate seat in the file is reported as damaged" (fun () ->
        withTempDir (fun dir ->
            let path = Path.Combine(dir, "tickets.csv")
            File.WriteAllLines(path, [ Storage.header
                                       "TKT-0001,Ali,18:00,1,1,2026-12-01 18:30:15"
                                       "TKT-0002,Sara,18:00,1,1,2026-12-01 18:31:15" ])
            match Storage.loadAll path with
            | Error msg -> check (msg.Contains "more than once") msg
            | Ok _ -> failwith "expected an error"))

    test "Storage: unwritable path returns Error instead of throwing" (fun () ->
        withTempDir (fun dir ->
            let blocker = Path.Combine(dir, "blocker")
            File.WriteAllText(blocker, "I am a file, not a folder")
            match Storage.saveAll (Path.Combine(blocker, "sub", "tickets.csv")) [] with
            | Error msg -> check (msg <> "") "empty message"
            | Ok() -> failwith "expected an error"))

    test "Storage: splitCsvLine handles quotes, doubled quotes and empty fields" (fun () ->
        equal [ "a"; "b,c"; "d\"e"; "" ] (Storage.splitCsvLine "a,\"b,c\",\"d\"\"e\","))
