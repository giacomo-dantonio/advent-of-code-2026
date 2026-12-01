namespace Library.Day1

module Part1 =
    open Utils
    open System

    let solve (input: string): int =
        let lines =
            input.Split('\n')
            |> Array.map toInt

        // Count occurrences of values in the input
        let occurences =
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

        // Indices of the max 3 values in occurrences
        let max3 =
            let initial =
                occurences.Keys
                |> Seq.take 3
                |> Seq.toArray

            let update (acc: int array) (curr: int): int array = 
                // index of the minimun value in acc
                let min = acc |> Array.minBy (fun i -> occurences[i])
                let minIndex = acc |> Array.findIndex (fun x -> x = min)

                if occurences[curr] > occurences[min] then
                    Array.set acc minIndex curr
                    acc
                else
                    acc

            occurences.Keys
            |> Seq.skip 3
            |> Seq.fold update initial 

        Seq.fold (fun (acc:int) (curr: int) -> acc * curr) 1 max3
