namespace Library.Day1

module Part2 =
    let solve (input: string): int =
        let min3 =
            let keys = Common.sortedKeys input

            keys
            |> Array.take 3

        Seq.fold (fun (acc:int) (curr: int) -> acc * curr) 1 min3
