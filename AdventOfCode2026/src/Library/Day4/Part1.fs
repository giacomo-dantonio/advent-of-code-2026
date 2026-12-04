namespace Library.Day4

module Part1 =
    open System

    let checkInstructions (barcode: string) (instructions: string): bool =
        let chunks = barcode |> Seq.chunkBySize instructions.Length

        let cmp (bar: char, instruction: char) =
            if instruction = '?' then
                Some bar
            elif bar = '?' || bar = instruction then
                Some instruction
            else
                None

        let folder (acc: string ) (instruction: char ) = acc + Char.ToString instruction

        // If the instructions can produce the chunk, replace the ? with explicit colors when necessary
        // If not the result is None
        let check (chunk: char array) (instructions: string) =
            chunk
            |> Seq.zip instructions
            |> Seq.map cmp
            |> Seq.fold (Option.map2 folder) (Some "")

        // Iteratively check if the instructions can produce the chunk
        // and replace ? with colors when needed.
        let result =
            chunks
            |> Seq.fold (fun acc chunk ->
                            acc
                            |> Option.bind (check chunk)) (Some instructions)

        result.IsSome

    let rec getPrefix (barcode: string) (index: int) =
        let instructions = barcode[..index]
        if index >= barcode.Length || checkInstructions barcode instructions then
            index
        else
            getPrefix barcode (index + 1)

    let solve (input: string): int =
        input.Split("\n")
        |> Seq.map (fun line -> getPrefix line 0 + 1)
        |> Seq.sum
