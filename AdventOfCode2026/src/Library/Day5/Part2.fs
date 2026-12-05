namespace Library.Day5

module Part2 =
    let solve (input: string): int =
        let updaters =
            input.Split(" ")
            |> Array.map Common.parseKey

        let rec loop (visited: Set<int>) =
            let next =
                Seq.allPairs visited updaters
                |> Seq.map (fun (display, updater) -> updater display)
                |> Seq.filter ((>) 10000)
                |> Set.ofSeq
                |> Set.union visited

            if visited.Count = next.Count then 
                visited
            else
                loop next

        loop (Set.singleton 0)
        |> Seq.sum