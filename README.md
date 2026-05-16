# Sudoku 2026

A small WPF Sudoku application targeting .NET 10.  
Classic single-player Sudoku with configurable display options, persistent stats, save/load, and a retro victory screen.

## Background

Back in 2014–2017, when I studied computer science, one of our assignments was to build a Sudoku application. We had about two weeks to complete it, and like most students at the time, a lot of the work involved digging through documentation and Stack Overflow to piece together a working solution.

Revisiting the same idea in 2026 felt like a good way to reflect on how both my own skills and the development landscape have evolved. This version was built over a few focused evening sessions using modern tools such as Visual Studio and GitHub Copilot.

The goal wasn’t just to recreate the assignment, but to build a more complete and polished application with proper structure, persistence, and a better user experience.

It’s interesting to see how the process has changed. What used to take weeks of searching and trial-and-error can now be accelerated significantly. The important part, however, is still the same: understanding the code, shaping the architecture, and turning ideas into a working product.

---

## Features
- Generate playable Sudoku puzzles with solution.
- Editable 9x9 grid with highlighting for rule violations.
- Hint system that fills a correct value.
- Victory dialog with elapsed time and "Play Again".
- Persistent settings (font family, font size, sudoku margin) stored in AppData.
- Persistent stats (completed puzzles, last win) stored in AppData.
- Save/Load puzzles to JSON, print to PDF.
- Custom icon .ico file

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

## Screenshots

| Main Board | Validation |
|-----------|-----------|
| ![](screenshots/main-board.png) | ![](screenshots/validation.png) |

| Victory Screen | Settings |
|---------------|----------|
| ![](screenshots/victory.png) | ![](screenshots/settings.png) |

| Stats | Tab |
|---------------|----------|
| ![](screenshots/stats.png) | ![](screenshots/tab-features.png) |

