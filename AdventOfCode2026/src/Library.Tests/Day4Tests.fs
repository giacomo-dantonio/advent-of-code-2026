module Day4Tests

open NUnit.Framework
open Library.Day4

open System

[<SetUp>]
let Setup () =
    ()

[<TestCase("rgbrgbrgbr", "rgb", ExpectedResult=true)>]
[<TestCase("rgbrgbrgbr", "?gb", ExpectedResult=true)>]
[<TestCase("rgbrgbrgbr", "?g?", ExpectedResult=true)>]
[<TestCase("?rv", "orv", ExpectedResult=true)>]
[<TestCase("?rv", "??v", ExpectedResult=true)>]
[<TestCase("?rv", "vr", ExpectedResult=true)>]
[<TestCase("?rv", "ovr", ExpectedResult=false)>]
[<TestCase("??b?????", "b", ExpectedResult=true)>]
[<TestCase("??b?????", "bc", ExpectedResult=true)>]
[<TestCase("??b?????", "cb", ExpectedResult=false)>]
let TestCheckInstructions(barcode: string, instructions: string) =
    Part1.checkInstructions barcode instructions

[<TestCase("rgbrgbrgbr", ExpectedResult=3)>]
[<TestCase("?rv", ExpectedResult=2)>]
[<TestCase("o??v???y", ExpectedResult=5)>]
[<TestCase("??bg?v??", ExpectedResult=4)>]
[<TestCase("??b?????", ExpectedResult=1)>]
[<TestCase("???", ExpectedResult=1)>]
let TestGetInstructions(barcode: string) =
    Part1.getPrefix barcode 0 + 1

[<Test>]
let Part1Test () =
    let actual = Part1.solve Input.examplePart1
    let expected = 16
    Assert.That(actual, Is.EqualTo(expected))

[<Test>]
let Part2Test () =
    let actual = Part2.solve Input.examplePart2
    let expected = 16
    Assert.That(actual, Is.EqualTo(expected))
