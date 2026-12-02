namespace Days

open System
open Utils

module D1 =
    let solver sorter x =
        x
        |> Seq.countBy id
        |> sorter snd
        |> Seq.truncate 3
        |> Seq.map fst
        |> Seq.reduce (*)

    let p1 = solver Seq.sortByDescending
    let p2 = solver Seq.sortBy

    let run () =
        let lines = Utils.readLines "inputs/d1.txt"
        let parse x = Seq.choose (tryParseInt >> Result.toOption) x

        Result.map
            (fun l ->
                let data = parse l |> Seq.toList
                p1 data, p2 data)
            lines
