module AoC2026.Program

open System
open System.IO
open Days

[<EntryPoint>]
let main argv =
    match argv with
    | [| day |] when Int32.Parse day > 0 ->
        let res = day |> Int32.Parse |> Days.Runner.runDay
        match res with
        | Ok v ->
            printfn "%A" v
            0
        | Error v ->
            1
    | _ -> 1
