namespace Library.Day6

module Part1 =
    let solve (input: string): int =
        input
        |> Common.computeCornerDistances
        |> Array.findIndex (Set.ofArray >> Set.count >> (=) 1)
        |> (+) 1

