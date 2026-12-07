module Tests.Program

open Tests.TestHelpers

[<EntryPoint>]
let main _ =
    LayoutTests.run ()
    ValidationTests.run ()
    BookingTests.run ()
    TicketsTests.run ()
    StorageTests.run ()
    ServiceTests.run ()
    report ()
