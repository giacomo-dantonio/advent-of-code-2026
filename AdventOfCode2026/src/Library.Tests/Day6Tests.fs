module Day6Tests

open NUnit.Framework
open Library.Day6

[<SetUp>]
let Setup () =
    ()

[<Test>]
let Part1Test () =
    let actual = Part1.solve Input.example
    let expected = 6
    Assert.That(actual, Is.EqualTo(expected))

[<Test>]
let Part2Test () =
    Assert.That(true, Is.True)
