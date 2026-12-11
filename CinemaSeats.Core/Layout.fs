module CinemaSeats.Core.Layout

let rows = 8
let cols = 10

let showtimes = [ "18:00"; "20:30"; "22:45" ]

let emptyGrid () : SeatGrid = Array2D.create rows cols Available

let inRange (grid: SeatGrid) row col =
    row >= 1 && row <= Array2D.length1 grid && col >= 1 && col <= Array2D.length2 grid

let statusAt (grid: SeatGrid) row col : SeatStatus option =
    if inRange grid row col then Some grid.[row - 1, col - 1] else None

let reserve (grid: SeatGrid) row col : SeatGrid =
    grid
    |> Array2D.mapi (fun r c status ->
        if r = row - 1 && c = col - 1 then Reserved else status)

let fromTickets showtime (tickets: Ticket list) : SeatGrid =
    tickets
    |> List.filter (fun t -> t.Showtime = showtime)
    |> List.fold (fun grid t -> reserve grid t.Row t.Col) (emptyGrid ())

let countBy (predicate: SeatStatus -> bool) (grid: SeatGrid) =
    grid |> Seq.cast<SeatStatus> |> Seq.filter predicate |> Seq.length

let countAvailable grid = countBy (fun s -> s = Available) grid
let countReserved grid = countBy (fun s -> s = Reserved) grid
