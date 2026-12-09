module Day9Tests

open NUnit.Framework
open Library.Day9

[<SetUp>]
let Setup () =
    ()

[<Test>]
let TestReconstruct() =
    for input, expected in [|
        Input.example1, Input.expected1
        Input.example2, Input.expected2
    |] do
        let mainboard = Part1.parseInput input
        let reconstructed = Part1.loop mainboard
        let expected = Part1.parseInput expected

        Assert.That(reconstructed, Is.EquivalentTo(expected))

[<Test>]
let Part1Test () =
    for (input, expected) in seq {
        Input.example1, 290521L
        Input.example2, 1853455L
    } do
        let actual = Part1.solve input
        Assert.That(actual, Is.EqualTo(expected))

[<Test>]
let Part2Test () =
    Assert.That(true, Is.True)
