using System;
using System.Collections.Generic;

namespace Sudoku_2026
{
    public class SudokuGenerator
    {
        private readonly Random _rand = new();

        // Generate a puzzle with the requested number of clues (filled cells).
        // Minimum sensible clues is 17, maximum 81.
        public int[,] GeneratePuzzle(int clues = 30)
        {
            // Delegate to the new method that can also return the full solution.
            int[,] solution;
            return GeneratePuzzleWithSolution(clues, out solution);
        }

        // New: generate puzzle and also return the full solution via out parameter.
        public int[,] GeneratePuzzleWithSolution(int clues, out int[,] solution)
        {
            if (clues < 17) clues = 17;
            if (clues > 81) clues = 81;

            int[,] board = new int[9, 9];

            // Step 1: generate a complete valid solution
            FillBoard(board);

            // store the solution (deep copy)
            solution = (int[,])board.Clone();

            // Step 2: remove cells while keeping uniqueness until desired clues remain
            var cells = new List<(int r, int c)>();
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    cells.Add((r, c));

            // shuffle cells
            for (int i = cells.Count - 1; i > 0; i--)
            {
                int j = _rand.Next(i + 1);
                var tmp = cells[i];
                cells[i] = cells[j];
                cells[j] = tmp;
            }

            int filled = 81;
            foreach (var (r, c) in cells)
            {
                if (filled <= clues) break;

                int backup = board[r, c];
                board[r, c] = 0;

                // Check uniqueness: there should be exactly 1 solution
                int solCount = CountSolutions((int[,])board.Clone(), 2);
                if (solCount != 1)
                {
                    // revert
                    board[r, c] = backup;
                }
                else
                {
                    filled--;
                }
            }

            return board;
        }

        // Fill the board with a complete valid solution using backtracking
        private bool FillBoard(int[,] board)
        {
            return FillBoardInternal(board);
        }

        private bool FillBoardInternal(int[,] board)
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (board[row, col] == 0)
                    {
                        var nums = new List<int>();
                        for (int n = 1; n <= 9; n++) nums.Add(n);
                        // shuffle numbers to create varied boards
                        for (int i = nums.Count - 1; i > 0; i--)
                        {
                            int j = _rand.Next(i + 1);
                            int t = nums[i]; nums[i] = nums[j]; nums[j] = t;
                        }

                        foreach (int num in nums)
                        {
                            if (IsSafe(board, row, col, num))
                            {
                                board[row, col] = num;
                                if (FillBoardInternal(board)) return true;
                                board[row, col] = 0;
                            }
                        }

                        return false;
                    }
                }
            }

            // no empty left -> solved
            return true;
        }

        // Count number of solutions up to the given limit. Stops early if count reaches limit.
        private int CountSolutions(int[,] board, int limit)
        {
            int count = 0;
            CountSolutionsInternal(board, ref count, limit);
            return count;
        }

        private void CountSolutionsInternal(int[,] board, ref int count, int limit)
        {
            if (count >= limit) return;

            int r = -1, c = -1;
            bool emptyFound = false;
            for (int i = 0; i < 9 && !emptyFound; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    if (board[i, j] == 0)
                    {
                        r = i; c = j; emptyFound = true; break;
                    }
                }
            }

            if (!emptyFound)
            {
                count++;
                return;
            }

            for (int num = 1; num <= 9 && count < limit; num++)
            {
                if (IsSafe(board, r, c, num))
                {
                    board[r, c] = num;
                    CountSolutionsInternal(board, ref count, limit);
                    board[r, c] = 0;
                }
            }
        }

        private bool IsSafe(int[,] board, int row, int col, int num)
        {
            for (int x = 0; x < 9; x++)
            {
                if (board[row, x] == num) return false;
                if (board[x, col] == num) return false;
            }

            int startRow = row - row % 3;
            int startCol = col - col % 3;
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    if (board[startRow + r, startCol + c] == num) return false;

            return true;
        }
    }
}
