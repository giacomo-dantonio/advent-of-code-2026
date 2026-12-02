namespace Library.Day2

open System

module Part2 =
    let solve (input: string): int =
        let waypoints = "rvbgyo"

        let counts =
            input
            |> Seq.countBy id
            |> Map.ofSeq

        let rearrangedInput =
            waypoints
            |> Seq.map (fun c ->
                let count = counts.TryFind c |> Option.defaultValue 0
                String(c, count))
            |> String.Concat
        
        Part1.solve rearrangedInput
