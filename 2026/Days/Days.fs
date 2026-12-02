namespace Days

type DayError =
    | DayNotFound
    | RuntimeError of Utils.UtilsError


module Runner =
    let runDay x =
        match x with
        | 1 -> D1.run() |> Result.mapError RuntimeError
        | _ -> Error DayNotFound
