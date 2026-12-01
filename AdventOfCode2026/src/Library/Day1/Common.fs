namespace Library.Day1

module Common =
    // Count occurrences of values in the input
    let occurrences (lines: int option array) =
        let initial: Map<int, int> = Map.empty

        // Update the accumulator dictionary by counting occureces of the lement
        let update (acc: Map<int, int>) (curr: int option): Map<int, int> = 
            match curr with
            | Some(curr) -> 
                acc |> Map.change curr (fun x ->
                    match x with
                    | Some s -> Some (s + 1)
                    | None -> Some 1)
            | None -> acc

        Seq.fold update initial lines

    // Indices of the best 3 values in occurrences
    let best3 compare extract (occurrences: Map<int, int>) =
        let initial =
            occurrences.Keys
            |> Seq.take 3
            |> Seq.toArray

        let update (acc: int array) (curr: int): int array = 
            // index of the minimun value in acc
            let min = acc |> extract (fun i -> occurrences[i])
            let minIndex = acc |> Array.findIndex (fun x -> x = min)

            if compare occurrences[curr] occurrences[min] then
                Array.set acc minIndex curr
                acc
            else
                acc

        occurrences.Keys
        |> Seq.skip 3
        |> Seq.fold update initial 
