namespace Library.Day1

module Part1 =
    let solve (input: string): int =
        let max3 =
            let keys = Common.sortedKeys input

            keys
            |> Array.skip (keys.Length - 3)

        Seq.fold (fun (acc:int) (curr: int) -> acc * curr) 1 max3
