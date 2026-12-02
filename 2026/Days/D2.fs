namespace Days

type D2Error = InvalidWaypointIdx

module D2 =
    let waypointMapper i =
        match i % 6 with
        | 0 -> Ok 'r'
        | 1 -> Ok 'o'
        | 2 -> Ok 'y'
        | 3 -> Ok 'g'
        | 4 -> Ok 'b'
        | 5 -> Ok 'v'
        | _ -> Error InvalidWaypointIdx

    let waypointSeq =
        Seq.initInfinite id
        |> Seq.choose (fun idx -> Option.map (fun v -> idx, v) (waypointMapper idx |> Result.toOption))

    let run: Run =
        let program = Utils.readFirstLine "inputs/d2.txt"

        let step (pos: int) c =
            waypointSeq |> Seq.skip (pos + 1) |> Seq.find (fun (_, w) -> w = c) |> fst

        let p1 = Seq.fold step 0

        let rearrangeProgram program =
            let rec go pos (remaining: char list) (acc: char list) =
                match remaining with
                | [] -> List.rev acc
                | _ ->
                    let best = remaining |> List.distinct |> List.maxBy (step pos)
                    let rest = remaining |> List.removeAt (List.findIndex ((=) best) remaining)
                    go (step pos best) rest (best :: acc)

            go 0 program []

        let p2 = rearrangeProgram >> p1

        program |> Result.map Seq.toList |> Result.map (fun p -> p1 p, p2 p)
