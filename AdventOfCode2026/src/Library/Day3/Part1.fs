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
        
        let m = matrix.Length - 1
        let n = matrix[0].Length - 1

        let mutable counter = 0
        for i = 0 to m do
            for j = 0 to n do
                for k = 1 to (min (m - i) (n - j)) do
                    let square =
                        matrix[i][j]
                        && matrix[i][j+k]
                        && matrix[i+k][j]
                        && matrix[i+k][j+k]

                    if square then
                        counter <- counter + 1
        
        counter