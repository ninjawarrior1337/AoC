module Utils

open System
open System.IO

type UtilsError =
    | TryParseError
    | ReadLinesError

let readLines f =
    match f with
    | f when File.Exists f -> Ok (File.ReadLines f)
    | _ -> Error ReadLinesError

let readFirstLine f =
    readLines f |> Result.map Seq.head

let tryParseInt (x: string) =
    match Int32.TryParse x with
    | true, n -> Ok n
    | _ -> Error TryParseError
