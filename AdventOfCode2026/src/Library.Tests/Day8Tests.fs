module Day8Tests

open NUnit.Framework
open Library.Day8

[<SetUp>]
let Setup () =
    ()

[<Test>]
let Part1Test () =
    let expected = "dceacbed"
    let actual = Part1.solve Input.example
    Assert.That(actual, Is.EqualTo(expected))

[<Test>]
let Part2Test () =
    let expected = "edebcaac"
    let actual = Part2.solve Input.example
    Assert.That(actual, Is.EqualTo(expected))
