module CinemaSeats.App.Program

open System
open System.Windows.Forms

[<EntryPoint; STAThread>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault false
    Application.Run(Gui.createForm ())
    0
