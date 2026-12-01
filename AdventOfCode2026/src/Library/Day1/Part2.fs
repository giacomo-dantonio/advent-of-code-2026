namespace Library.Day1

module Part2 =
    open Utils

    let solve (input: string): int =
        let occurrences =
            input.Split('\n')
            |> Array.map toInt
            |> Common.occurrences

        let compare (a: int) (b: int) = a < b
        let extract = Array.maxBy

        let max3 = 
            occurrences
            |> Common.best3 compare extract

        Seq.fold (fun (acc:int) (curr: int) -> acc * curr) 1 max3
