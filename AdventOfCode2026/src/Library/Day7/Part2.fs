namespace Library.Day7

module Part2 =
    open Common

    let inferRules (rules: Map<string, Instruction array>) =
        let newRules =
            rules
            |> Seq.collect (fun pair ->
                let b = pair.Key
                pair.Value
                |> Seq.collect (fun instr ->
                    match instr with
                    | Between (a, c) -> seq { a, Left (b, c) ; c, Right (a, b) }
                    | Relative (a, x, y) -> seq { a, Relative (b, -x, -y)}
                    | _ -> Seq.empty)
                )

        newRules
        |> Seq.fold (fun acc (loc, instr) ->
            let instructions =
                Map.tryFind loc acc
                |> Option.defaultValue Array.empty

            
            Map.add loc (Array.append instructions (Array.singleton instr)) acc
        ) rules

    let rec resolve (location: string) (path: Set<string>) (locations: Map<string, (Instruction array) * ((int * int) option)>) =
        let path = Set.add location path
        // printfn "%A" path

        match Map.tryFind location locations with
            | Some (instructions, coordinates) ->
                if coordinates.IsSome then
                    locations
                else
                    let next =
                        instructions
                        |> Seq.choose (fun instruction ->
                            match instruction with
                            | Absolute (x, y) ->
                                Some (x, y)
                            | Relative (from, dx, dy) when not (Set.contains from path) ->
                                let locations =
                                    locations
                                    |> resolve from path
                                
                                locations
                                |> Map.tryFind from
                                |> Option.bind snd
                                |> Option.map (fun (x, y) -> x + dx, y + dy)
                            | Between (from, tol)
                                when not (Set.contains from path)
                                    && not (Set.contains tol path) ->
                                let locations =
                                    locations   
                                    |> resolve from path
                                    |> resolve tol path

                                let from_loc = Map.tryFind from locations |> Option.bind snd
                                let to_loc = Map.tryFind tol locations |> Option.bind snd
                                match from_loc, to_loc with
                                | Some (fx, fy), Some (tx, ty) ->
                                    Some ((fx + tx) / 2, (fy + ty) / 2)
                                | _ -> None
                            | Left (a, b)
                                when not (Set.contains a path)
                                    && not (Set.contains b path) ->
                                let locations =
                                    locations   
                                    |> resolve a path
                                    |> resolve b path

                                // C --- A --- B
                                // Cx = Ax - (Bx - Ax)
                                let aLoc = Map.tryFind a locations |> Option.bind snd
                                let bLoc = Map.tryFind b locations |> Option.bind snd
                                match aLoc, bLoc with
                                | Some (ax, ay), Some (bx, by) ->
                                    Some (2 * ax - bx , 2 * ay - by)
                                | _ -> None
                            | Right (a, b)
                                when not (Set.contains a path)
                                    && not (Set.contains b path) ->
                                let locations =
                                    locations   
                                    |> resolve a path
                                    |> resolve b path

                                // A --- B --- C
                                // Cx = Bx + (Bx - Ax)
                                let aLoc = Map.tryFind a locations |> Option.bind snd
                                let bLoc = Map.tryFind b locations |> Option.bind snd
                                match aLoc, bLoc with
                                | Some (ax, ay), Some (bx, by) ->
                                    Some (2 * bx - ax , 2 * by - ay)
                                | _ -> None
                            | _ -> None)
                            |> Seq.tryHead
                    
                    match next with
                    | Some(x, y) -> Map.add location (instructions, Some (x, y)) locations
                    | _ -> locations
            | None -> locations

    let solve (input: string): int =
        let key = "X"

        let locations: Map<string, (Instruction array) * ((int * int) option)> =
            parseInput input
            |> Map.map (fun fr inst -> (inst, None))
            |> resolve key Set.empty

        0