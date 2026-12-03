namespace Library.Day3

module Part1 =
    let solve (input: string): int =
        let matrix =
            let mapLine (line: string) =
                line
                |> Seq.map (fun c -> c = '#')
                |> Seq.toArray

            input.Split("\n")
            |> Array.map mapLine
        
        let isSquare (i, j, len) =
            matrix[i][j]
            && matrix[i][j+len]
            && matrix[i+len][j]
            && matrix[i+len][j+len]

        let m = matrix.Length - 1
        let n = matrix[0].Length - 1

        let indices = seq {
            for i in 0..m do
                for j in 0..n do
                    for len in 1..(min (m - i) (n - j)) ->
                        i, j, len
        }

        indices
        |> Seq.map isSquare
        |> Seq.filter(id)
        |> Seq.length
