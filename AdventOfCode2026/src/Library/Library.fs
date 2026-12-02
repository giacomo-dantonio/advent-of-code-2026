namespace Library

module Registry =
    let solvers = Map [
        (1, 1), (Day1.Part1.solve, Day1.Input.input)
        (1, 2), (Day1.Part2.solve, Day1.Input.input)
        (2, 1), (Day2.Part1.solve, Day2.Input.input)
        (2, 2), (Day2.Part2.solve, Day2.Input.input)
        (3, 1), (Day3.Part1.solve, Day3.Input.input)
        (3, 2), (Day3.Part2.solve, Day3.Input.input)
        (4, 1), (Day4.Part1.solve, Day4.Input.input)
        (4, 2), (Day4.Part2.solve, Day4.Input.input)
        (5, 1), (Day5.Part1.solve, Day5.Input.input)
        (5, 2), (Day5.Part2.solve, Day5.Input.input)
        (6, 1), (Day6.Part1.solve, Day6.Input.input)
        (6, 2), (Day6.Part2.solve, Day6.Input.input)
        (7, 1), (Day7.Part1.solve, Day7.Input.input)
        (7, 2), (Day7.Part2.solve, Day7.Input.input)
        (8, 1), (Day8.Part1.solve, Day8.Input.input)
        (8, 2), (Day8.Part2.solve, Day8.Input.input)
        (9, 1), (Day9.Part1.solve, Day9.Input.input)
        (9, 2), (Day9.Part2.solve, Day9.Input.input)
        (10, 1), (Day10.Part1.solve, Day10.Input.input)
        (10, 2), (Day10.Part2.solve, Day10.Input.input)
        (11, 1), (Day11.Part1.solve, Day11.Input.input)
        (11, 2), (Day11.Part2.solve, Day11.Input.input)
        (12, 1), (Day12.Part1.solve, Day12.Input.input)
        (12, 2), (Day12.Part2.solve, Day12.Input.input)
    ]