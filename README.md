# DSA Learning Journey

A structured collection of Data Structures and Algorithms implementations and problem-solving exercises using C#. This repository documents a continuous learning journey, with practical solutions, algorithmic techniques, and ongoing progress.

## Project Overview

This repository documents my continuous learning journey in Data Structures and Algorithms using C#. The current exercises focus on array fundamentals and problem-solving practice, while the repository is structured to support future topics.

## Learning Objectives

- Improve problem-solving skills.
- Understand fundamental data structures.
- Implement algorithms using C#.
- Analyze Time and Space Complexity.
- Develop clean and structured code.
- Practice algorithmic thinking.

## Technologies Used

- C#
- .NET 10
- Git
- GitHub
- Visual Studio Code

## Repository Structure

```text
DSA-Learning-Journey/
├── ARRAY C#/
│   ├── Arrays/
│   │   └── Array.cs
│   ├── ARRAY C#.csproj
│   └── bin/                 # Generated locally; ignored by Git
├── ARRAY C#.slnx
├── README.md
└── .gitignore
```

All current Array exercises remain together in one C# source file:

```text
ARRAY C#/Arrays/Array.cs
```

Individual Array problems are intentionally not split into separate files. Future topics should be added in topic-specific folders as exercises are created.

## Topics Covered

- [x] Arrays
- [ ] Strings
- [ ] Searching
- [ ] Sorting
- [ ] Recursion
- [ ] Linked Lists
- [ ] Stacks
- [ ] Queues
- [ ] Hash Tables
- [ ] Trees
- [ ] Graphs
- [ ] Problem-Solving Patterns

Only Arrays is marked as completed because it is the topic currently represented in the repository.

## Problem-Solving Approach

1. Understand the Problem.
2. Identify the Required Logic.
3. Develop the Solution.
4. Implement Using C#.
5. Test Different Cases.
6. Analyze Time Complexity.
7. Analyze Space Complexity.

## Complexity Analysis

Time Complexity describes how the running time of a solution grows as the input size increases. Space Complexity describes the additional memory required by the solution as the input size increases.

Complexity notes are retained with solutions when they are available. For future exercises, each problem should document its approach together with its time and space complexity after the implementation has been examined and tested.

## How to Run

1. Install the .NET 10 SDK.
2. Clone this repository.
3. Open a terminal at the repository root.
4. Restore and build the solution:

```bash
dotnet build "ARRAY C#/ARRAY C#.csproj"
```

5. Run the project:

```bash
dotnet run --project "ARRAY C#/ARRAY C#.csproj"
```

The current Array file contains learning examples and commented exercises. The project is configured as a .NET executable and builds as part of the solution.

## Learning Progress

This repository is continuously updated as I study new topics, improve my understanding, and solve additional problems. New data structures, algorithms, patterns, examples, and complexity analysis will be added progressively while preserving the organization of existing work.
