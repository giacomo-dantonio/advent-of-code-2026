module Library.Tests

open NUnit.Framework
open Library.Day1.Input
open Library.Day1.Part1

[<SetUp>]
let Setup () =
    ()

[<Test>]
let Test1 () =
    let actual = solve(inputExample)
    let expected = 186276
    Assert.That(actual, Is.EqualTo(expected))
