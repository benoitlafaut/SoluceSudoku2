namespace SoluceSudoku
{
    public class SudokuSolver { private const int N = 9; 
        public bool Solve(int[,] grid)
        { 
            if (!FindEmptyCell(grid, out int row, out int col))
                return true;
            for (int num = 1; num <= 9; num++) 
            {
                if (IsSafe(grid, row, col, num))
                { 
                    grid[row, col] = num;
                    if (Solve(grid)) 
                        return true;
                    grid[row, col] = 0; 
                }
            } 
            return false;
        } 
        private bool FindEmptyCell(int[,] grid, out int row, out int col) 
        { 
            for (row = 0; row < N; row++) 
            { 
                for (col = 0; col < N; col++) 
                { 
                    if (grid[row, col] == 0)
                        return true;
                }
            }
            row = col = -1; 
            return false;
        } 
        private bool IsSafe(int[,] grid, int row, int col, int num)
        { 
            return !UsedInRow(grid, row, num) && !UsedInCol(grid, col, num) && !UsedInBox(grid, row - row % 3, col - col % 3, num);
        } 
        private bool UsedInRow(int[,] grid, int row, int num) 
        { 
            for (int col = 0; col < N; col++) 
                if (grid[row, col] == num)
                    return true;
            return false;
        } 
        private bool UsedInCol(int[,] grid, int col, int num) 
        { 
            for (int row = 0; row < N; row++)
                if (grid[row, col] == num)
                    return true;
            return false;
        }
        private bool UsedInBox(int[,] grid, int boxStartRow, int boxStartCol, int num) 
        { 
            for (int row = 0; row < 3; row++) 
                for (int col = 0; col < 3; col++)
                    if (grid[row + boxStartRow, col + boxStartCol] == num)
                        return true; 
            return false;
        }
    }
}