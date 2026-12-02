namespace Library

module Registry =
    let solvers = Map [
        (1, 1), (Day1.Part1.solve, Day1.Input.input)
        (1, 2), (Day1.Part2.solve, Day1.Input.input)
        (2, 1), (Day2.Part1.solve, Day2.Input.input)
        (2, 2), (Day2.Part2.solve, Day2.Input.input)
    ]