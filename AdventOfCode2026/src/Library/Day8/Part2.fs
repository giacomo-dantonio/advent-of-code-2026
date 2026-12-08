namespace Library.Day8

module Part2 =
    open System
    let getStep (input: string) (at: int64): int64 =
        // Return the number of steps necessary to
        // produce an expanded string of length at least `len`.
        // This is computed by solving the equation
        // X * (X + 1) = 2 * (len - input.Length)

        if at <= input.Length then
            0
        else
            let N = at - int64 input.Length
            (-1.0 + sqrt (1.0 + 8.0 * float N)) / 2.0
            |> ceil
            |> int64

    let rec getChar (input: string) (at: int64) =
        if at <= input.Length then
            input[int at - 1]
        else
            let step = getStep input at
            let start = int64 input.Length + step * (step - 1L) / 2L
            let offset = at - start - 1L

            getChar input (2L * step - offset - 1L)

    let solve (input: string): string =
        match Part1.parseInput input with
        | Some seed, Some start, Some len ->
            let offset = 100000000000000L

            seq { start .. (start + len - 1) }
            |> Seq.map (int64 >> (+) offset)
            |> Seq.map (getChar seed)
            |> Seq.toArray
            |> String
        | _ -> ""
