namespace Library.Day9

module Part1 =
    open System

    type Direction =
        | Up
        | Down
        | Left
        | Right
 
    let directions =
        seq {
            Up, [| 'F' ; '7'; '|' |]
            Down, [| 'L' ; 'J'; '|' |]
            Left, [| 'F' ; 'L'; '-' |]
            Right, [| 'J' ; '7'; '-' |]
        } |> Map.ofSeq

    let connections = Map [|
        seq { Right; Down } |> Set.ofSeq, 'F'
        seq { Left; Down } |> Set.ofSeq, '7'
        seq { Right; Up } |> Set.ofSeq, 'L'
        seq { Left; Up } |> Set.ofSeq, 'J'
        seq { Up; Down } |> Set.ofSeq, '|'
        seq { Left; Right } |> Set.ofSeq, '-'
    |]

    let parseInput (input: string) =
        let rows =
            input.Split("\n")
            |> Array.map (fun s -> s.ToCharArray())
        
        Array2D.init 
            rows.Length
            rows[0].Length
            (fun i j -> rows[i][j])

    let checkTile (i: int) (j: int) (mainboard: char[,]) = 
        let tile = mainboard[i, j]

        let neighborTile i j direction: (Direction * char) option =
            match direction with
                | Up -> if i > 0 then Some (Up, mainboard[i - 1, j]) else None
                | Down -> if i < mainboard.GetLength(0) - 1 then Some (Down, mainboard[i + 1, j]) else None
                | Left -> if j > 0 then Some (Left, mainboard[i, j - 1]) else None
                | Right -> if j < mainboard.GetLength(1) - 1 then Some (Right, mainboard[i, j + 1]) else None

        let neighbors = 
            directions.Keys
            |> Seq.choose (neighborTile i j)
            |> Seq.filter (fun (dir, c) ->
                c = '.' || Array.contains c directions[dir])

        // Case 1: exactly two neighbors with connections
        let key1 =
            neighbors
            |> Seq.filter (fun (_, c) -> c <> '.')
            |> Seq.map fst
            |> Set.ofSeq

        // Case 2: also check empy tiles
        let key2 =
            neighbors
            |> Seq.map fst
            |> Set.ofSeq

        Map.tryFind key1 connections
        |> Option.orElse (Map.tryFind key2 connections)

    let iter (mainboard: char array2d): char array2d =
        Array2D.init
            (mainboard.GetLength(0))
            (mainboard.GetLength(1))
            (fun i j ->
                let c = mainboard[i, j]
                if c <> '.' then
                    c
                else
                    checkTile i j mainboard
                    |> Option.defaultValue '.'
            )

    let rec loop (mainboard: char array2d): char array2d =
        let next = iter mainboard;

        if mainboard = next then
            mainboard
        else
            loop next

    let basePrintTime (c: char): int64 =
        match c with
        | '|' -> 2L
        | '-' -> 3L
        | 'F' -> 5L
        | '7' -> 7L
        | 'L' -> 11L
        | 'J' -> 13L
        | _ -> 0

    let computePrintTime (mainboard: char array2d): int64 =
        Seq.allPairs
            (seq { 0 .. (mainboard.GetLength(0) - 1)})
            (seq { 0 .. (mainboard.GetLength(1) - 1)})
        |> Seq.map (fun (i, j) ->
            (1L + int64 i + 1000L * int64 j) * basePrintTime mainboard[i, j]
        )
        |> Seq.sum

    let solve (input: string): int64 =
        parseInput input
        |> loop
        |> computePrintTime
        