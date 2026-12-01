namespace Library

module Registry =
    let solvers = Map [
        (1, 1), (Day1.Part1.solve, Day1.Input.input)
        (1, 2), (Day1.Part2.solve, Day1.Input.input)
    ]