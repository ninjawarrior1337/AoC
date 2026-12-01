namespace Days

open D1

module Runner =
    let runDay x =
        match x with
        | 1 -> Some D1.run
        | _ -> None
