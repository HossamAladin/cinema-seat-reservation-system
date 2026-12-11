module CinemaSeats.Core.Tickets

open System

let private numberOf (id: string) =
    match id.Split('-') with
    | [| "TKT"; digits |] ->
        (match Int32.TryParse digits with
         | true, n -> Some n
         | _ -> None)
    | _ -> None

let nextId (existing: Ticket list) =
    let highest =
        existing
        |> List.choose (fun t -> numberOf t.Id)
        |> List.fold max 0

    sprintf "TKT-%04d" (highest + 1)
