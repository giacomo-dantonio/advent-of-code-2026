namespace Library.Day2

open System
open Utils

module Part1 =
    let solve (input: string): int =
        let mutable waypoints = Seq.repeat "oygbvr"

        let mutable steps = 0

        for c in input do
            let index = 
                waypoints
                |> Seq.findIndex (fun test -> test = c)

            waypoints <- Seq.skip (index + 1) waypoints
            steps <- steps + index + 1

        steps
