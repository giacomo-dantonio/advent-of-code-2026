# Advent of Code 2026

My solutions to [Advent of Code 2026](https://adventofcode.com/2026).

I'm using [F#](https://fsharp.org/) for the solutions.
I have no previous knowledge of the language.

## Inputs

Each day needs the inputs in a `Input.fs` file
in the corresponding namespace
(e.g. `src/Library/Day1/Input.fs`).
These are gitignored [as requested](https://adventofcode.com/2026/about#faq_copying)
by the creator of Advent of code.

The input files need to have the following format:

```fsharp
namespace Library.Day1

module Input =
    let inputExample = """xxx
xxx
xxx"""

    let input = """xxx
xxx
xxx"""
```

You should copy the input values from the AoC website.

## Usage

To build the project run the following command
from the solution folder [AdventOfCode2026](AdventOfCode2026/):

```bash
dotnet build
```

To compute a solution use:

```bash
dotnet run --project src/App --day N --part M
```

There are unit tests which check the solutions
of the example inputs. You can run them with the
command:

```bash
dotnet test
```
