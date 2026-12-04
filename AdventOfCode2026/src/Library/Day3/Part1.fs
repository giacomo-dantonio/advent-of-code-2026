namespace Library.Day3

module Part1 =
    let solve (input: string): int =
        let matrix = Common.parseInput input
        let isSquare (i, j, len) =
            matrix[i, j]
            && matrix[i, j+len]
            && matrix[i+len, j]
            && matrix[i+len, j+len]

        let m = matrix.GetLength(0) - 1
        let n = matrix.GetLength(1) - 1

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
