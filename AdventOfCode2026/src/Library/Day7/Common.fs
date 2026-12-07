namespace Library.Day7

module Common =
#nowarn 25
    open System.Text.RegularExpressions

    type Instruction =
        | Absolute of int * int
        | Relative of string * int * int
        | Between of string * string
        | Left of string * string
        | Right of string * string


    let absoluteExp = Regex(@"(?<location>.+) is at (?<X>\d+),(?<Y>\d+)")
    let relativeExp = Regex(@"(?<location>.+) is (?<X>[+-]\d+),(?<Y>[+-]\d+) from (?<from>.+)")
    let betweenExp = Regex(@"(?<location>.+) is between (?<from>.+) and (?<to>.+)")

    let parseLine (line: string) =
        if absoluteExp.IsMatch(line) then
            let m = absoluteExp.Match(line)
            Some (m.Groups["location"].Value, Absolute (int m.Groups["X"].Value, int m.Groups["Y"].Value))
        elif relativeExp.IsMatch(line) then
            let m = relativeExp.Match(line)
            Some (m.Groups["location"].Value, Relative (m.Groups["from"].Value, int m.Groups["X"].Value, int m.Groups["Y"].Value))
        elif betweenExp.IsMatch(line) then
            let m = betweenExp.Match(line)
            Some (m.Groups["location"].Value, Between (m.Groups["from"].Value, m.Groups["to"].Value))
        else
            None

    let parseInput (input: string): Map<string, Instruction array> = 
        input.Split("\n")
        |> Seq.choose parseLine
        |> Seq.fold (fun acc (loc, instr) ->
            let instructions =
                acc
                |> Map.tryFind loc
                |> Option.defaultValue Array.empty

            acc
            |> Map.add loc (Array.append instructions (Array.singleton instr))
        ) Map.empty