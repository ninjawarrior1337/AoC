module Utils

open System.IO

let readLines f =
    match f with
    | f when File.Exists f -> Some (File.ReadLines f)
    | _ -> None
