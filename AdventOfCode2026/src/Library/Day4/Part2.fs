namespace Library.Day4

module Part2 =
    let solve (input: string): int =
        Part1.solve (input.Replace("\n", ""))
