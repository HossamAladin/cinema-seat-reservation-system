module CinemaSeats.Core.Storage

open System
open System.IO
open System.Globalization
open System.Text

let header = "TicketId,Customer,Showtime,Row,Col,BookedAt"
let private dateFormat = "yyyy-MM-dd HH:mm:ss"

let private quote (field: string) =
    if field.IndexOfAny [| ','; '"'; '\n'; '\r' |] >= 0 then
        "\"" + field.Replace("\"", "\"\"") + "\""
    else
        field

let formatTicket (t: Ticket) =
    [ quote t.Id
      quote t.Customer
      quote t.Showtime
      string t.Row
      string t.Col
      t.BookedAt.ToString(dateFormat, CultureInfo.InvariantCulture) ]
    |> String.concat ","

let saveAll (path: string) (tickets: Ticket list) : Result<unit, string> =
    try
        let fullPath = Path.GetFullPath path
        Directory.CreateDirectory(Path.GetDirectoryName fullPath) |> ignore
        let temp = fullPath + ".tmp"
        let lines = header :: List.map formatTicket tickets
        File.WriteAllLines(temp, lines, UTF8Encoding(true))
        File.Move(temp, fullPath, true)
        Ok()
    with ex ->
        Error(sprintf "Could not save tickets to '%s': %s" path ex.Message)

let private text (chars: char list) = String(Array.ofList (List.rev chars))

let splitCsvLine (line: string) : string list =
    let rec go (chars: char list) (current: char list) (fields: string list) inQuotes =
        match chars, inQuotes with
        | [], _ -> List.rev (text current :: fields)
        | '"' :: '"' :: rest, true -> go rest ('"' :: current) fields true
        | '"' :: rest, true -> go rest current fields false
        | c :: rest, true -> go rest (c :: current) fields true
        | '"' :: rest, false -> go rest current fields true
        | ',' :: rest, false -> go rest [] (text current :: fields) false
        | c :: rest, false -> go rest (c :: current) fields false

    go (List.ofSeq line) [] [] false

let private tryInt (s: string) =
    match Int32.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture) with
    | true, n -> Some n
    | _ -> None

let private tryDate (s: string) =
    match DateTime.TryParseExact(s, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None) with
    | true, d -> Some d
    | _ -> None

let parseTicket (line: string) : Result<Ticket, string> =
    match splitCsvLine line with
    | [ id; customer; showtime; row; col; booked ] ->
        (match tryInt row, tryInt col, tryDate booked with
         | Some r, Some c, Some d ->
             Ok
                 { Id = id
                   Customer = customer
                   Showtime = showtime
                   Row = r
                   Col = c
                   BookedAt = d }
         | _ -> Error "row, column or date is not valid")
    | fields -> Error(sprintf "expected 6 fields but found %d" fields.Length)

let private collect (results: Result<'a, string> list) : Result<'a list, string> =
    List.foldBack
        (fun r acc ->
            match r, acc with
            | Ok x, Ok xs -> Ok(x :: xs)
            | Error e, _ -> Error e
            | _, Error e -> Error e)
        results
        (Ok [])

let private checkNoDuplicates (tickets: Ticket list) =
    let dupIds = tickets |> List.countBy (fun t -> t.Id) |> List.filter (fun (_, n) -> n > 1)
    let dupSeats = tickets |> List.countBy (fun t -> t.Showtime, t.Row, t.Col) |> List.filter (fun (_, n) -> n > 1)

    match dupIds, dupSeats with
    | (id, _) :: _, _ -> Error(sprintf "ticket ID %s appears more than once" id)
    | _, ((showtime, r, c), _) :: _ -> Error(sprintf "seat row %d, column %d at %s is booked more than once" r c showtime)
    | [], [] -> Ok tickets

let loadAll (path: string) : Result<Ticket list, string> =
    try
        if not (File.Exists path) then
            Ok []
        else
            File.ReadAllLines path
            |> Array.toList
            |> List.mapi (fun i line -> i + 1, line)
            |> List.filter (fun (_, line) -> line.Trim() <> "" && line.Trim() <> header)
            |> List.map (fun (n, line) -> parseTicket line |> Result.mapError (sprintf "line %d: %s" n))
            |> collect
            |> Result.bind checkNoDuplicates
            |> Result.mapError (sprintf "Tickets file '%s' is damaged (%s)" path)
    with ex ->
        Error(sprintf "Could not read '%s': %s" path ex.Message)
