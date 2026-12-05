namespace Library.Day5

module Part1 =
    let states (input: string) (depth: int) =
        let updaters =
            input.Split(" ")
            |> Array.map Common.parseKey

        let iter (updaters: (int -> int) array) (visited: Set<int>) =
            Seq.allPairs visited updaters
                |> Seq.map (fun (display, updater) -> (updater display))
                |> Set.ofSeq 
                |> Set.union visited

        seq { 1 .. depth }
        |> Seq.fold
            (fun visited _ -> iter updaters visited)
            (Set.singleton 0)

    let solve (input: string): int =
        states input 3
        |> Seq.sum
