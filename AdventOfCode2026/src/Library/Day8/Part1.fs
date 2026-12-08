namespace Library.Day8

module Part1 =
    open System
    let parseInput(input: string) =
        input.Split("\n")
        |> Seq.fold (fun acc line ->
            let (seed, start, len) = acc
            if line.StartsWith("Seed: ") then
                Some line[6..], start, len                
            elif line.StartsWith("Password start: ") then
                seed, Some (int line[16..]), len
            elif line.StartsWith("Password length: ") then
                seed, start, Some (int line[17..])
            else
                seed, start, len                
        ) (None, None, None)

    let expand (seed: string) (length: int) =
        let mutable expanded = seed

        let mutable i = 1
        while expanded.Length < length do
            let next =
                expanded.Substring(i-1, i).ToCharArray()
                |> Array.rev
                |> String
            expanded <- expanded + next
            i <- i + 1
        
        expanded

    let solve (input: string): string =
        match (parseInput input) with
        | Some seed, Some start, Some len ->
            (expand seed (start + len)).Substring(start - 1, len)
        | _ -> ""
