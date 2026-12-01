namespace Days

open System

module D1 =
    type SolveType =
        | Most
        | Least

    let solver (t: SolveType) x =
        let fn =
            match t with
            | Most -> Seq.rev
            | Least -> id
        x
        |> Seq.countBy id
        |> Seq.sortBy snd
        |> fn
        |> Seq.take 3
        |> Seq.map fst
        |> Seq.reduce (*)

    let p1 = solver Most
    let p2 = solver Least

    let run =
        let lines = Utils.readLines "inputs/d1.txt"
        let solve fn a = a |> Seq.map Int32.Parse |> fn

        Option.map (fun l -> solve p1 l, solve p2 l) lines
