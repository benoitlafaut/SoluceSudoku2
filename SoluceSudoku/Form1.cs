namespace SoluceSudoku
{
    public partial class Form1 : Form
    {
        private TextBox[,] cells = new TextBox[9, 9]; 
        private SudokuSolver solver = new SudokuSolver();
        public Form1()
        {
            InitializeComponent();
            CreateGrid();
        }
        private void CreateGrid()
        {
            int size = 40; 
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    var tb = new TextBox(); 
                    tb.Width = size;
                    tb.Height = size; 
                    tb.Font = new Font("Segoe UI", 16);
                    tb.TextAlign = HorizontalAlignment.Center;
                    tb.MaxLength = 1; 
                    tb.Location = new Point(col * size, row * size);
                    // Coloration des blocs 3x3
                    if ((row / 3 + col / 3) % 2 == 0)
                        tb.BackColor = Color.LightGray;
                    Controls.Add(tb); 
                    cells[row, col] = tb; 
                }
            }
            // Bouton Résoudre
            var btn = new Button();
            btn.Text = "Résoudre";
            btn.Width = 100;
            btn.Height = 50;
            btn.Left = 500;
            btn.Font = new Font("Segoe UI", 14);
            btn.Location = new Point(0, 9 * size + 10);
            btn.Click += SolveSudoku; 
            Controls.Add(btn); 
        } 
        private void SolveSudoku(object sender, EventArgs e)
        {
            int[,] grid = new int[9, 9]; 
            // Lire la grille
            for (int row = 0; row < 9; row++)
            { 
                for (int col = 0; col < 9; col++)
                { 
                    if (int.TryParse(cells[row, col].Text, out int val))
                        grid[row, col] = val; 
                    else grid[row, col] = 0; 
                } 
            }
            if (solver.Solve(grid)) 
            { 
                // Afficher la solution
                for (int row = 0; row < 9; row++) 
                { 
                    for (int col = 0; col < 9; col++)
                    { 
                        cells[row, col].Text = grid[row, col].ToString();
                    } 
                }
            }
            else 
            { 
                MessageBox.Show("Aucune solution trouvée."); } }
               
        }
}
