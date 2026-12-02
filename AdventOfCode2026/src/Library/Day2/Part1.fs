namespace Library.Day2

open System
open Utils

module Part1 =
    let solve (input: string): int =
        let waypoints = Seq.repeat "roygbv"

        let update (acc: int * char seq) (current: char) : int * char seq =
            let steps, waypoints = acc
            let index =
                waypoints
                |> Seq.findIndex (fun test -> test = current)
            
            steps + index + 1, Seq.skip (index + 1) waypoints

        let steps, _ =
            input
            |> Seq.fold update (0, Seq.skip 1 waypoints)

        steps
