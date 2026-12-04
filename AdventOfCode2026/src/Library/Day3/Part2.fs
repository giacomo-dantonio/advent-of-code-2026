namespace Library.Day3

module Part2 =
    let solve (input: string): int =
        let matrix = Common.parseInput input
        let m = matrix.GetLength(0) - 1
        let n = matrix.GetLength(1) - 1

        let isSquare ((x1, y1 ), (x2, y2)) =
            let dx3 = x1 + x2 + y1 - y2
            let dy3 = y1 + y2 - x1 + x2
            let dx4 = x1 + x2 - y1 + y2
            let dy4 = y1 + y2 + x1 - x2

            if dx3 % 2 > 0 || dy3 % 2 > 0 || dx4 % 2 > 0 || dy4 % 2 > 0 then
                false
            else
                let x3, y3 = dx3 / 2, dy3 / 2
                let x4, y4 = dx4 / 2, dy4 / 2
                
                x3 >= 0 && x3 <= m && y3 >= 0 && y3 <= n
                && x4 >= 0 && x4 <= m && y4 >= 0 && y4 <= n
                && matrix[x1, y1]
                && matrix[x2, y2]
                && matrix[x3, y3]
                && matrix[x4, y4]

        let pairs =
            let indices = seq {
                for i in 0..m do
                    for j in 0..n -> i, j
            }
            let cmp ((i, j), (k, l)) =
                k > i || (k = i && l > j)

            Seq.allPairs indices indices
            |> Seq.filter cmp

        let dCount = 
            pairs
            |> Seq.map isSquare
            |> Seq.filter id
            |> Seq.length

        dCount / 2