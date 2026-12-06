namespace Library.Day6

module Common =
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