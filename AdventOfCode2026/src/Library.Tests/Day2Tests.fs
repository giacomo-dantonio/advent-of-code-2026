module Day2Tests

open NUnit.Framework
open Library.Day2

[<SetUp>]
let Setup () =
    ()

[<TestCase("obbvb", ExpectedResult = 16)>]
[<TestCase("roygbv", ExpectedResult = 11)>]
[<TestCase("vbgyor", ExpectedResult = 30)>]
[<TestCase("vvvvvv", ExpectedResult = 35)>]
let Part1Test (program: string) =
    Part1.solve program

[<TestCase("rybryb", ExpectedResult = 32)>]
[<TestCase("vrvbvg", ExpectedResult = 33)>]
[<TestCase("groovyyoyo", ExpectedResult = 55)>]
[<TestCase("roygbvroygbvroygbv", ExpectedResult = 103)>]
let Part2Test (program: string) =
    Part2.solve program
