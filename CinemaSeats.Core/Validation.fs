module CinemaSeats.Core.Validation

open System

let normalizeName (name: string) =
    if isNull name then
        ""
    else
        (name |> String.map (fun c -> if Char.IsControl c then ' ' else c)).Trim()

let private showtimeCheck showtime () =
    if List.contains showtime Layout.showtimes then None else Some(InvalidShowtime showtime)

let private seatCheck grid row col () =
    match Layout.statusAt grid row col with
    | None -> Some(InvalidSeat(row, col))
    | Some Reserved -> Some(AlreadyReserved(row, col))
    | Some Available -> None

let private nameCheck name () =
    if normalizeName name = "" then Some MissingName else None

let validate (grid: SeatGrid) showtime customer row col : BookingError option =
    let checks = [ showtimeCheck showtime; seatCheck grid row col; nameCheck customer ]
    List.tryPick (fun check -> check ()) checks

let describeError error =
    match error with
    | InvalidSeat(r, c) ->
        sprintf "Seat row %d, column %d does not exist. Rows are 1-%d and columns are 1-%d." r c Layout.rows Layout.cols
    | AlreadyReserved(r, c) ->
        sprintf "Seat row %d, column %d is already reserved for this showtime. Please choose another seat." r c
    | InvalidShowtime s -> sprintf "'%s' is not a valid showtime." s
    | MissingName -> "Please enter the customer name."
