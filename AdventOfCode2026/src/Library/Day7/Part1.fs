namespace Library.Day7

module Part1 =
#nowarn 25
    open Common

    let rec resolve (location: string) (locations: Map<string, Instruction * ((int * int) option)>) =
        match Map.tryFind location locations with
            | Some (instruction, coordinates) ->
                if coordinates.IsSome then
                    locations
                else
                    match instruction with
                    | Absolute (x, y) ->
                        Map.add location (instruction, Some (x, y)) locations
                    | Relative (from, dx, dy) ->
                        let locations =
                            locations
                            |> resolve from
                        
                        let _, Some (x, y) = locations[from]
                        Map.add location (instruction, Some (x + dx, y + dy)) locations
                    | Between (from, tol) ->
                        let locations =
                            locations   
                            |> resolve from
                            |> resolve tol

                        let _, Some (fx, fy) = locations[from]
                        let _, Some (tx, ty) = locations[tol]
                        Map.add location (instruction, Some ((fx + tx) / 2, (fy + ty) / 2)) locations
            | None -> locations

    let solve (input: string): int * int =
        let key = "SHOVEL"

        let locations: Map<string, Instruction * ((int * int) option)> =
            parseInput input
            |> Map.map (fun fr inst -> (inst[0], None))
            |> resolve key

        let _, Some (x, y) = locations[key]
        x, y
