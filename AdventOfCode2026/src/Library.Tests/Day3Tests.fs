module Day3Tests

open NUnit.Framework
open Library.Day3

[<SetUp>]
let Setup () =
    ()

[<Test>]
let Part1Test () =
    for example in Input.examples do
        let input, expected = example
        let actual = Part1.solve input

        Assert.That(actual, Is.EqualTo(expected))

[<Test>]
let Part2Test () =
    Assert.That(true, Is.True)
