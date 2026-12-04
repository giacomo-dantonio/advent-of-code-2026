module Day3Tests

open NUnit.Framework
open Library.Day3

[<SetUp>]
let Setup () =
    ()

[<Test>]
let Part1Test () =
    for example in Input.examplesPart1 do
        let input, expected = example
        let actual = Part1.solve input

        Assert.That(actual, Is.EqualTo(expected))

[<Test>]
let Part2Test () =
    for example in Input.examplesPart2 do
        let input, expected = example
        let actual = Part2.solve input

        // printfn "%s\n" input
        // printfn "%d\t%d" actual expected

        Assert.That(actual, Is.EqualTo(expected))
