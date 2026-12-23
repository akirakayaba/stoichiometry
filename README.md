# Stoichiometry

A class library and console client that validate chemical formulas and compute their molecular mass. Built by Raghav Dhawan and Rahul Krishna Vihar Anilkumar.

## Features

- Formula validation and composition breakdown
- Periodic table listing
- Batch calculation from a file

## Tech stack

C#, .NET 9, CsvHelper

## Getting started

```bash
git clone https://github.com/akirakayaba/stoichiometry.git
cd stoichiometry
cd Stoichiometry
dotnet run -- "(NH4)2SO4"
```

## Options

| Option | Action |
|---|---|
| `/?` | Help |
| `/t` | Show the periodic table |
| `/f:path` | One formula per line from a file |
