namespace Library.Day6

module Common =
    open System
    let parseRules (input: string) =
        let indices =
            input.Split([|'\n'; '-'; ','|])
            |> Set.ofArray
            |> Set.map int

        let parseLine (line: string) =
#nowarn 25
            let [| a; bs |] = line.Split("-")
            let bs = bs.Split(",")
            
            int a, Array.map int bs

        let update (acc: Set<int> array) ((a , bs): int * (int array)) =
            acc[a - 1] <- Set.union acc[a - 1] (Set.ofArray bs)
            acc

        input.Split("\n")
        |> Seq.map parseLine
        |> Seq.fold update (Array.create indices.MaximumElement Set.empty)

    let adjacencyMatrix (rules: array<Set<int>>) =
        let initial = Array.create rules.Length Set.empty

        let update (acc: array<Set<int>>) (a: int, bs: Set<int>) =
            for b in bs do
                acc[a - 1] <- acc[a - 1].Add(b)
                acc[b - 1] <- acc[b - 1].Add(a)
            acc

        Seq.zip (seq { 1 .. rules.Length }) rules
        |> Seq.fold update initial

    let computeCornerDistances (input: string) =
        let adjacencies =
            input
            |> parseRules
            |> adjacencyMatrix

        let corners =
            adjacencies
            |> Seq.indexed
            |> Seq.filter (snd >> (fun s -> Set.count s = 2))
            |> Seq.map (fst >> (+) 1)
            |> Seq.toArray

        let distances: (int array) array =
            Seq.init adjacencies.Length (fun _ -> Array.create 4 Int32.MaxValue)
            |> Seq.toArray
        for corner_index, corner in Seq.indexed corners do
            distances[corner - 1][corner_index] <- 0

        let rec loop (frontier: Set<int> array) (distance: int) =
            if Array.forall Set.isEmpty frontier then
                frontier
            else
                let nextFrontier = Array.create frontier.Length Set.empty

                for corner_index, nodes in Seq.indexed frontier do
                    for node in nodes do
                        let prevDistance = distances[node - 1][corner_index]

                        if distance < prevDistance then
                            distances[node - 1][corner_index] <- distance 
                        
                            nextFrontier[corner_index] <-
                                nextFrontier[corner_index]
                                |> Set.union (Array.get adjacencies (node - 1))

                loop nextFrontier (distance + 1)

        let frontier =
            corners
            |> Array.map (fun c -> Array.get adjacencies (c - 1))

        loop frontier 1 |> ignore

        distances