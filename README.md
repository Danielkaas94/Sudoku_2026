# Sudoku 2026

A small WPF Sudoku application targeting .NET 10.  
Classic single-player Sudoku with configurable display options, persistent stats, save/load, and a retro victory screen.

## Features
- Generate playable Sudoku puzzles with solution.
- Editable 9x9 grid with highlighting for rule violations.
- Hint system that fills a correct value.
- Victory dialog with elapsed time and "Play Again".
- Persistent settings (font family, font size, sudoku margin) stored in AppData.
- Persistent stats (completed puzzles, last win) stored in AppData.
- Save/Load puzzles to JSON, print to PDF.

## Requirements
- Windows
- .NET 10 (desktop workload)
- Visual Studio 2022/2026 or later (WPF desktop) OR .NET SDK with Windows desktop support

## Build & run
From Visual Studio:
1. Open `Sudoku_2026.sln` and run.



## Settings & Stats storage
- Settings file: `%AppData%\Sudoku_2026\settings.json`  
  (contains font family, font size, and sudoku margin)
- Stats file: `%AppData%\Sudoku_2026\stats.json`  
  (contains completed puzzles count and last win timestamp)

## Shortcuts & UI
- New: Ctrl+N
- Load: Ctrl+O
- Save: Ctrl+S
- Print: Ctrl+P
- Hint: Ctrl+H
- Exit: Ctrl+Q

Options are available under File → Options... to change font and margin.
