namespace Library.Day5

module Part1 =
    open System

    let parseKey (key: string): (int -> int) =
#nowarn 25
        let key = key[1..key.Length-2]

        if key = "oct" then
            fun display -> Int32.Parse(Convert.ToString(display, 8))
        elif key = "bksp" then
            fun display -> display / 10
        elif key.Contains("->") then
            let [|a; b|] = key.Split("->")
            fun display ->
                Convert.ToString(display).Replace(a, b)
                |> Int32.Parse
        elif key[0] = '/' then
            let den = Int32.Parse(key[1..])
            fun display -> display / den
        elif key[0] = '*' then
            let factor = Int32.Parse(key[1..])
            (*) factor
        else
            fun display ->
                if display = 0 then
                    key
                else
                    sprintf "%d%s" display key
                |> Int32.Parse

    let states (input: string) (depth: int) =
        let updaters =
            input.Split(" ")
            |> Array.map parseKey

        let states =
            seq { 1 .. depth }
            |> Seq.fold (
                fun visited i ->
                    Seq.allPairs visited updaters
                    |> Seq.map (fun (display, updater) -> (updater display))
                    |> Set.ofSeq 
                    |> Set.union visited
            ) (Set.singleton 0)

        states

    let solve (input: string): int =
        states input 3
        |> Seq.sum
