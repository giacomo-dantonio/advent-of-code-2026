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

    let solver = Registry.solvers.TryFind (day, part)

    let result =
        match solver with
        | Some (solver, input) -> Some (solver input)
        | _ -> None

    printfn "day: %d, part: %d, result: %A" day part result

    0 // return an integer exit code