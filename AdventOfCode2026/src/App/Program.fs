open System
open Library
open Argu


type Arguments =
    | [<Mandatory>] Day of int
    | [<Mandatory>] Part of int

    interface IArgParserTemplate with
        member s.Usage =
            match s with
            | Day _ -> "Day of the problem."
            | Part _ -> "Part 1 or 2 of the day."

[<EntryPoint>]
let main args =
    let parser = ArgumentParser.Create<Arguments>(programName = "aoc.exe")
    let results = parser.Parse(args, ignoreMissing = true, raiseOnUsage = false)

    let day = results.GetResult(Day)
    let part = results.GetResult(Part)

    let result =
        match (day, part) with
        | (1, 1) -> Some (Day1.Part1.solve Day1.Input.input)
        | (1, 2) -> Some (Day1.Part2.solve Day1.Input.input)
        | _ -> None

    printfn "day: %d, part: %d, result: %A" day part result

    0 // return an integer exit code