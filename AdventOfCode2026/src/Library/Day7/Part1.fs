namespace Library.Day7

module Part1 =
    open System.Text.RegularExpressions

    type Instruction =
        | Absolute of int * int
        | Relative of string * int * int
        | Between of string * string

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

    let parseInput (input: string): Map<string, Instruction> = 
        input.Split("\n")
        |> Seq.choose parseLine
        |> Map.ofSeq

    let rec resolve (location: string) (locations: Map<string, Instruction * ((int * int) option)>) =
#nowarn 25
        match Map.tryFind location locations with
            | Some (instruction, coordinates) ->
                if coordinates.IsSome then
                    locations
                else
                    match instruction with
                    | Absolute (x, y) ->
                        Map.add location (instruction, Some (x, y)) locations
                    | Relative (from, dx, dy) ->
                        let locations =
                            locations
                            |> resolve from
                        
                        let _, Some (x, y) = locations[from]
                        Map.add location (instruction, Some (x + dx, y + dy)) locations
                    | Between (from, tol) ->
                        let locations =
                            locations   
                            |> resolve from
                            |> resolve tol

                        let _, Some (fx, fy) = locations[from]
                        let _, Some (tx, ty) = locations[tol]
                        Map.add location (instruction, Some ((fx + tx) / 2, (fy + ty) / 2)) locations
            | None -> locations

    let solve (input: string): int * int =
        let key = "SHOVEL"

        let locations: Map<string, Instruction * ((int * int) option)> =
            parseInput input
            |> Map.map (fun fr inst -> (inst, None))
            |> resolve key

        let _, Some (x, y) = locations[key]
        x, y
