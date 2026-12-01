namespace Library.Day1

module Common =
    open Utils
    // Count occurrences of values in the input
    let occurrences (lines: int option array) =
        let initial: Map<int, int> = Map.empty

        // Update the accumulator dictionary by counting occurrences
        let update (acc: Map<int, int>) (curr: int option): Map<int, int> = 
            match curr with
            | Some(curr) -> 
                acc |> Map.change curr (fun x ->
                    match x with
                    | Some s -> Some (s + 1)
                    | None -> Some 1)
            | None -> acc

        Seq.fold update initial lines

    let sortedKeys (input: string) =
        let occurrences =
            input.Split('\n')
            |> Array.map toInt
            |> occurrences

        occurrences.Keys
        |> Seq.sortBy (fun key -> occurrences[key])
        |> Seq.toArray
