module Day5Tests

open NUnit.Framework
open Library.Day5

[<SetUp>]
let Setup () =
    ()

[<TestCase(0, "[3]", ExpectedResult=3)>]
[<TestCase(3, "[3]", ExpectedResult=33)>]
[<TestCase(0, "[*11]", ExpectedResult=0)>]
[<TestCase(123, "[*11]", ExpectedResult=1353)>]
[<TestCase(118, "[/7]", ExpectedResult=16)>]
[<TestCase(16, "[/7]", ExpectedResult=2)>]
[<TestCase(101, "[1->8]", ExpectedResult=808)>]
[<TestCase(0, "[0->8]", ExpectedResult=8)>]
[<TestCase(123, "[oct]", ExpectedResult=173)>]
[<TestCase(173, "[oct]", ExpectedResult=255)>]
[<TestCase(26, "[bksp]", ExpectedResult=2)>]
[<TestCase(2, "[bksp]", ExpectedResult=0)>]
[<TestCase(0, "[bksp]", ExpectedResult=0)>]
let TestParseKey(display: int, key: string) =
    Common.parseKey key display

[<Test>]
let StatesTest() =
    let actual = Part1.states Input.example 3
    let expected = Set.ofArray [|
        0; 1; 2; 4; 5; 8; 9; 11; 13; 36; 40; 49; 81; 89; 99; 119; 121; 143; 729; 819; 891; 999
    |]
    Assert.That(actual, Is.EquivalentTo(expected))

[<Test>]
let Part1Test () =
    let actual = Part1.solve Input.example
    let expected = 4268
    Assert.That(actual, Is.EqualTo(expected))

[<Test>]
let Part2Test () =
    let actual = Part2.solve Input.example
    let expected = 35332647
    Assert.That(actual, Is.EqualTo(expected))
