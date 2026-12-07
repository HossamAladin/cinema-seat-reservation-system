module Tests.TestHelpers

open System
open System.IO
open CinemaSeats.Core

let results = ResizeArray<string * string option>()

let test (name: string) (body: unit -> unit) =
    try
        body ()
        results.Add((name, None))
    with ex ->
        results.Add((name, Some ex.Message))

let check (condition: bool) (message: string) =
    if not condition then failwith message

let equal expected actual =
    if expected <> actual then failwithf "expected %A but got %A" expected actual

let now = DateTime(2026, 12, 1, 18, 30, 15, 750)

let withTempDir (body: string -> unit) =
    let dir = Path.Combine(Path.GetTempPath(), "cinema-tests-" + Guid.NewGuid().ToString("N"))
    Directory.CreateDirectory dir |> ignore

    try
        body dir
    finally
        Directory.Delete(dir, true)

let book tickets showtime name row col = Booking.book tickets now showtime name row col

let bookOk tickets showtime name row col =
    match book tickets showtime name row col with
    | Booked t -> tickets @ [ t ]
    | Failed e -> failwithf "unexpected failure: %A" e

let st = List.head Layout.showtimes

let report () =
    for (name, failure) in results do
        match failure with
        | None -> printfn "PASS  %s" name
        | Some message -> printfn "FAIL  %s\n      %s" name message

    let failed = results |> Seq.filter (fun (_, f) -> f.IsSome) |> Seq.length
    printfn "\n%d tests: %d passed, %d failed" results.Count (results.Count - failed) failed
    if failed = 0 then 0 else 1
