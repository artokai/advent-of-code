# Advent of code

[Advent of Code](https://adventofcode.com) is a yearly Advent calendar of small programming puzzles.
This repository contains my solutions to the puzzles I've solved so far. The repository does not contain the actual inputs for the puzzles as those should be kept secret and can vary between users.

## Year 2026

| Day | Title | Part 1 | Part 2 |
| --: | :---- | :----- | :----- |
| 1 | [Dusty Shed](https://adventofcode.com/2026/day/1) | [Part 1](Puzzles/Y2026/D01/PartA.cs) | [Part 2](Puzzles/Y2026/D01/PartB.cs) |
| 2 | [Fulminating Farmland](https://adventofcode.com/2026/day/2) | [Part 1](Puzzles/Y2026/D02/PartA.cs) | [Part 2](Puzzles/Y2026/D02/PartB.cs) |
| 3 | [Foggy Forest](https://adventofcode.com/2026/day/3) | [Part 1](Puzzles/Y2026/D03/PartA.cs) | [Part 2](Puzzles/Y2026/D03/PartB.cs) |
| 4 | [Perilous Pier](https://adventofcode.com/2026/day/4) | [Part 1](Puzzles/Y2026/D04/PartA.cs) | [Part 2](Puzzles/Y2026/D04/PartB.cs) |
| 5 | [Rhythmic Factory](https://adventofcode.com/2026/day/5) | [Part 1](Puzzles/Y2026/D05/PartA.cs) | [Part 2](Puzzles/Y2026/D05/PartB.cs) |
| 6 | [Obscured Airfield](https://adventofcode.com/2026/day/6) | [Part 1](Puzzles/Y2026/D06/PartA.cs) | [Part 2](Puzzles/Y2026/D06/PartB.cs) |
| 7 | [Lava Flows](https://adventofcode.com/2026/day/7) | [Part 1](Puzzles/Y2026/D07/PartA.cs) | [Part 2](Puzzles/Y2026/D07/PartB.cs) |
| 8 | [Word Pass](https://adventofcode.com/2026/day/8) | [Part 1](Puzzles/Y2026/D08/PartA.cs) | [Part 2](Puzzles/Y2026/D08/PartB.cs) |
| 9 | [Peaceful Parlor](https://adventofcode.com/2026/day/9) | [Part 1](Puzzles/Y2026/D09/PartA.cs) | [Part 2](Puzzles/Y2026/D09/PartB.cs) |
| 10 | [Icy Expanse](https://adventofcode.com/2026/day/10) | [Part 1](Puzzles/Y2026/D10/PartA.cs) | [Part 2](Puzzles/Y2026/D10/PartB.cs) |
| 11 | [Sprawling Warehouse](https://adventofcode.com/2026/day/11) | [Part 1](Puzzles/Y2026/D11/PartA.cs) | [Part 2](Puzzles/Y2026/D11/PartB.cs) |
| 12 | [Unfathomable Workshop](https://adventofcode.com/2026/day/12) | [Part 1](Puzzles/Y2026/D12/PartA.cs) |  |

## All years

- [2026](Puzzles/Y2026/README.md) (12 / 12)
- [2025](Puzzles/Y2025/README.md) (12 / 12)
- [2024](Puzzles/Y2024/README.md) (20 / 25)
- [2018](Puzzles/Y2018/README.md) (14 / 25)
- [2017](Puzzles/Y2017/README.md) (25 / 25)
- [2016](Puzzles/Y2016/README.md) (25 / 25)
- [2015](Puzzles/Y2015/README.md) (25 / 25)

## Preparing local NuGet packages

Before restoring projects that use the local NuGet feed (for example Z3), initialize the repository once:

```
cd CliTool
dotnet run -- setup
```

This downloads the required packages from GitHub Releases to `LocalNugetPackages/`. Run the command again when package versions change; add new release packages to [LocalNugetPackages/packages.json](LocalNugetPackages/packages.json).

## Solving a puzzle

The solution includes a runner, which can be used to solve a puzzle for a certain day.
It will also automatically fetch the `input.txt` from adventofcode.com if it is missing and you have copied your session cookie to `appsettings.development.json`

```
cd CliTool
dotnet run -- solve --year <year> --day <day>
```

Another way to run a puzzle solver is to run the daily solver directly.
This is useful when you're still developing the answer to the puzzle or need to debug it.
This approach does not automatically fetch the `input.txt`, so you may need
to fetch it either manually or by using the clitool's `fetch` command. 

```
cd Puzzles/Y2015/D01
dotnet run
```

## Generating a new solution

When solving new puzzles, you can automatically generate a solution template for it using the
provided runner. This will generate a blank project for you in the correct directory and also
fetch the `input.txt` from adventofcode.com.

You can omit the year and day parameters, if you're working with current date's puzzle.

```
cd CliTool
dotnet run -- init --year <year> --day <day>
```

## Fetching missing input

The runner can also be used to fetch only the `input.txt` for existing solutions.

```
cd CliTool
dotnet run -- fetch --year <year> --day <day>
```

## Updating documentation

The runner can automatically update the README files for puzzle solutions.
By default it scans all puzzles for all years. To speed it up, pass `--year <year>` to scan only that year's puzzles (data for all other years remain unchanged)

```
cd CliTool
dotnet run -- updatedocs --year 2026
```

## Cleaning build artifacts

The runner can clean build artifacts (bin, obj, publish, etc...) from
all puzzle solution directories.

```
cd CliTool
dotnet run -- clean
```
