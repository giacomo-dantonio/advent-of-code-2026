namespace Library.Day3

module Common =
    open Utils

    let parseInput (input: string) =
        let mapLine (line: string) =
            line
            |> Seq.map (fun c -> c = '#')
            |> Seq.toArray

        let arr =
            input.Split("\n")
            |> Array.map mapLine
        
        Array2D.init
            arr.Length
            arr[0].Length
            (fun i j -> arr[i][j])
