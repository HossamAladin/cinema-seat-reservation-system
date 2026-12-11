module CinemaSeats.App.Gui

open System
open System.Drawing
open System.IO
open System.Windows.Forms
open CinemaSeats.Core

let ticketsPath = Path.Combine(AppContext.BaseDirectory, "data", "tickets.csv")

let private appearance status =
    match status with
    | Available -> Color.FromArgb(198, 239, 206), Color.FromArgb(0, 80, 0), "Available"
    | Reserved -> Color.FromArgb(192, 57, 43), Color.White, "RESERVED"

let private tryParseInt (text: string) =
    match Int32.TryParse(text.Trim()) with
    | true, n -> Some n
    | _ -> None

let private title = "Cinema Seat Reservation"

let private info (text: string) =
    MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Information) |> ignore

let private warn (text: string) =
    MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore

let createForm () : Form =
    let initialTickets, loadError =
        match Storage.loadAll ticketsPath with
        | Ok tickets -> tickets, None
        | Error message -> [], Some message

    let tickets = ref initialTickets

    let form =
        new Form(
            Text = title,
            ClientSize = Size(900, 720),
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedSingle,
            MaximizeBox = false,
            Font = new Font("Segoe UI", 9.0f)
        )

    let add (control: Control) = form.Controls.Add control

    add (new Label(Text = "Showtime:", Location = Point(20, 18), AutoSize = true))

    let showtimeBox =
        new ComboBox(Location = Point(90, 14), Width = 90, DropDownStyle = ComboBoxStyle.DropDownList)

    showtimeBox.Items.AddRange(Layout.showtimes |> List.map box |> Array.ofList)
    showtimeBox.SelectedIndex <- 0
    add showtimeBox

    let legendLabel (text: string) (status: SeatStatus) (x: int) =
        let back, fore, _ = appearance status
        new Label(
            Text = text,
            Location = Point(x, 14),
            Size = Size(90, 26),
            BackColor = back,
            ForeColor = fore,
            TextAlign = ContentAlignment.MiddleCenter,
            BorderStyle = BorderStyle.FixedSingle
        )

    add (legendLabel "Available" Available 230)
    add (legendLabel "Reserved" Reserved 330)

    let countLabel = new Label(Location = Point(450, 18), Size = Size(430, 20))
    add countLabel

    add (
        new Label(
            Text = "S C R E E N",
            Location = Point(20, 50),
            Size = Size(860, 26),
            BackColor = Color.DimGray,
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter
        )
    )

    let seatPanel = new Panel(Location = Point(20, 84), Size = Size(860, 400))
    add seatPanel

    let seatButtons: Button[,] =
        Array2D.init Layout.rows Layout.cols (fun r c ->
            let button =
                new Button(
                    Location = Point(c * 86, r * 50),
                    Size = Size(84, 46),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8.0f)
                )

            seatPanel.Controls.Add button
            button)

    add (new Label(Text = "Row:", Location = Point(20, 507), AutoSize = true))
    let rowBox = new TextBox(Location = Point(55, 503), Width = 45)
    add rowBox
    add (new Label(Text = "Column:", Location = Point(115, 507), AutoSize = true))
    let colBox = new TextBox(Location = Point(170, 503), Width = 45)
    add colBox
    add (new Label(Text = "Customer name:", Location = Point(240, 507), AutoSize = true))
    let nameBox = new TextBox(Location = Point(340, 503), Width = 320, MaxLength = 60)
    add nameBox

    let bookButton =
        new Button(
            Text = "Book seat",
            Location = Point(680, 498),
            Size = Size(200, 34),
            Font = new Font("Segoe UI", 10.0f, FontStyle.Bold)
        )

    add bookButton
    form.AcceptButton <- (bookButton :> IButtonControl)

    let statusLabel =
        new Label(
            Location = Point(20, 548),
            Size = Size(860, 44),
            Font = new Font("Segoe UI", 10.0f, FontStyle.Bold)
        )

    add statusLabel

    let ticketBox =
        new TextBox(
            Location = Point(20, 598),
            Size = Size(860, 96),
            Multiline = true,
            ReadOnly = true,
            Font = new Font("Consolas", 9.5f),
            Text = "Last ticket: (none yet)"
        )

    add ticketBox

    let fileLabel =
        new Label(Text = "Tickets file: " + ticketsPath, Location = Point(20, 700), Size = Size(700, 18))

    add fileLabel

    let folderButton =
        new Button(Text = "Show file in folder", Location = Point(730, 695), Size = Size(150, 24))

    add folderButton

    let okColor = Color.FromArgb(0, 100, 0)
    let errorColor = Color.FromArgb(170, 20, 20)

    let setStatus (color: Color) (text: string) =
        statusLabel.ForeColor <- color
        statusLabel.Text <- text

    let currentShowtime () = string showtimeBox.SelectedItem

    let refresh () =
        let grid = Layout.fromTickets (currentShowtime ()) tickets.Value
        let selectedRow = tryParseInt rowBox.Text
        let selectedCol = tryParseInt colBox.Text

        seatButtons
        |> Array2D.iteri (fun r c button ->
            let back, fore, label = appearance grid.[r, c]
            let selected = (selectedRow = Some(r + 1) && selectedCol = Some(c + 1))
            button.BackColor <- back
            button.ForeColor <- fore
            button.Text <- sprintf "R%d-C%d%s%s" (r + 1) (c + 1) Environment.NewLine label
            button.FlatAppearance.BorderSize <- (if selected then 4 else 1)
            button.FlatAppearance.BorderColor <- (if selected then Color.Navy else Color.DimGray))

        countLabel.Text <-
            sprintf "Showtime %s    Available: %d    Reserved: %d" (currentShowtime ()) (Layout.countAvailable grid) (Layout.countReserved grid)

    seatButtons
    |> Array2D.iteri (fun r c button ->
        button.Click.Add(fun _ ->
            rowBox.Text <- string (r + 1)
            colBox.Text <- string (c + 1)
            let grid = Layout.fromTickets (currentShowtime ()) tickets.Value

            match grid.[r, c] with
            | Available ->
                setStatus okColor (sprintf "Seat row %d, column %d is available. Enter the customer name and press Book." (r + 1) (c + 1))
            | Reserved ->
                setStatus errorColor (sprintf "Seat row %d, column %d is already reserved for this showtime." (r + 1) (c + 1))))

    rowBox.TextChanged.Add(fun _ -> refresh ())
    colBox.TextChanged.Add(fun _ -> refresh ())

    showtimeBox.SelectedIndexChanged.Add(fun _ ->
        refresh ()
        setStatus okColor (sprintf "Showing the seat map for the %s show." (currentShowtime ())))

    bookButton.Click.Add(fun _ ->
        match tryParseInt rowBox.Text, tryParseInt colBox.Text with
        | Some row, Some col ->
            let outcome =
                Service.bookAndSave ticketsPath tickets.Value DateTime.Now (currentShowtime ()) nameBox.Text row col

            match outcome with
            | Service.Confirmed(ticket, updated) ->
                tickets.Value <- updated

                ticketBox.Lines <-
                    [| sprintf "Ticket ID : %s" ticket.Id
                       sprintf "Customer  : %s" ticket.Customer
                       sprintf "Showtime  : %s" ticket.Showtime
                       sprintf "Seat      : Row %d, Column %d" ticket.Row ticket.Col
                       sprintf "Booked at : %s" (ticket.BookedAt.ToString "yyyy-MM-dd HH:mm:ss")
                       sprintf "Saved to  : %s" ticketsPath |]

                nameBox.Clear()
                refresh ()
                setStatus okColor (sprintf "Booking confirmed. Ticket %s saved (row %d, column %d, %s)." ticket.Id ticket.Row ticket.Col ticket.Showtime)
                info (sprintf "Booking confirmed!%sTicket ID: %s%sSeat: row %d, column %d at %s%sCustomer: %s" Environment.NewLine ticket.Id Environment.NewLine ticket.Row ticket.Col ticket.Showtime Environment.NewLine ticket.Customer)
            | Service.Rejected error ->
                let message = Validation.describeError error
                setStatus errorColor ("Not booked: " + message)
                warn message
            | Service.SaveFailed message ->
                setStatus errorColor "Not booked: the ticket could not be saved."
                warn ("The booking was NOT completed because saving failed." + Environment.NewLine + message)
        | _ ->
            let message = "Row and column must be whole numbers."
            setStatus errorColor ("Not booked: " + message)
            warn message)

    folderButton.Click.Add(fun _ ->
        let folder = Path.GetDirectoryName ticketsPath

        if not (Directory.Exists folder) then
            info "No tickets have been saved yet, so the folder does not exist."
        else
            try
                let args =
                    if File.Exists ticketsPath then sprintf "/select,\"%s\"" ticketsPath else sprintf "\"%s\"" folder

                Diagnostics.Process.Start("explorer.exe", args) |> ignore
            with ex ->
                warn ("Could not open the folder: " + ex.Message))

    refresh ()

    match loadError with
    | None -> setStatus okColor (sprintf "Ready. %d ticket(s) loaded. Click a seat, or type a row and column." tickets.Value.Length)
    | Some message ->
        bookButton.Enabled <- false
        setStatus errorColor "Booking is disabled because the tickets file could not be read."
        form.Shown.Add(fun _ -> warn (message + Environment.NewLine + Environment.NewLine + "Booking is disabled so the file is not overwritten. Fix or move the file and restart."))

    form
