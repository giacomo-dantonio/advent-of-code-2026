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
[<Ignore("Not implemented yet")>]
let Part2Test () =
    let coordinates =
        [|
            1, 11, 20
            2, 10, 22
            3, 12, 20
            7, 12, 22
        |]
    let actual =
        Part2.getNodeCoordinates Input.example coordinates 7
    let expected = 12, 22

    Assert.That(actual, Is.EqualTo(expected))
