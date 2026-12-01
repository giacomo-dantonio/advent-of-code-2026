module Library.Tests

open NUnit.Framework
open Library.Day1

[<SetUp>]
let Setup () =
    ()

[<Test>]
let Part1Test () =
    let actual = Part1.solve(Input.inputExample)
    let expected = 186276
    Assert.That(actual, Is.EqualTo(expected))

[<Test>]
let Part2Test () =
    let actual = Part2.solve(Input.inputExample)
    let expected = 193050
    Assert.That(actual, Is.EqualTo(expected))
