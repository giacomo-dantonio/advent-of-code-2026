namespace Library.Day2

open System
open Utils

module Part1 =
    let solve (input: string): int =
        let waypoints = "roygbv"
        let dlWaypoints = waypoints + waypoints

        let update (acc: int * int) (current: char) : int * int =
            let totalSteps, waypoint_index = acc
            let index = dlWaypoints.IndexOf(current, waypoint_index)
            let steps = index - waypoint_index + 1
            
            totalSteps + steps, (waypoint_index + steps) % waypoints.Length

        let steps, _ =
            input
            |> Seq.fold update (0, 1)

        steps
