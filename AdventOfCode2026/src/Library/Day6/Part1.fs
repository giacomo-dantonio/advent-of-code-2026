namespace Library.Day6

module Part1 =
    open System

    let computeCornerDistances (input: string) =
        let adjacencies =
            input
            |> Common.parseRules
            |> Common.adjacencyMatrix

        let corners =
            adjacencies
            |> Seq.indexed
            |> Seq.filter (snd >> (fun s -> Set.count s = 2))
            |> Seq.map (fst >> (+) 1)
            |> Seq.toArray

        let distances: (Set<int> * int) array = Array.create adjacencies.Length (Set.empty, Int32.MaxValue)
        let rec loop (frontier: Set<int> array) (distance: int) =
            if Array.forall Set.isEmpty frontier then
                frontier
            else
                let nextFrontier = Array.create frontier.Length Set.empty

                for corner_index, nodes in Seq.indexed frontier do
                    for node in nodes do
                        let corners, prevDistance = distances[node - 1]
                        if distance < prevDistance then
                            distances[node - 1] <- Set.singleton corner_index, distance 
                        elif distance = prevDistance then
                            distances[node - 1] <- corners.Add corner_index, distance
                        
                        if distance <= prevDistance then
                            nextFrontier[corner_index] <-
                                nextFrontier[corner_index]
                                |> Set.union (Array.get adjacencies (node - 1))

                loop nextFrontier (distance + 1)

        let frontier =
            corners
            |> Array.map (fun c -> Array.get adjacencies (c - 1))

        loop frontier 1 |> ignore

        distances

    let solve (input: string): int =
        input
        |> computeCornerDistances
        |> Array.findIndex (fst >> Set.count >> (=) 4)
        |> (+) 1
