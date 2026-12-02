using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Maze_Search
{
    public partial class Game : Form
    {
        class Grid
        {
            public int x, y, width, height;
            public String type = "Blank";
        }
        int N = 0;
        Grid[,] Tiles;
        int XB = 20, YB = 60;     
        int cx, cy;
        int nc = 0;
        public Game()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;
            this.Paint += Game_Paint;

        }
        private void Game_Paint(object sender, PaintEventArgs e)
        {
            DrawGrid(e.Graphics);
        }
        void createGrid()
        {
            Tiles = new Grid[N, N];
            int available = Math.Min(ClientSize.Height - 2 * YB, ClientSize.Width - XB);
            cx = cy = Math.Max(10, available / N);

            int tx, ty = YB;
            for (int r = 0; r < N; r++)
            {
                tx = XB;
                for (int c = 0; c < N; c++)
                {
                    Grid g = new Grid();
                    g.x = tx;
                    g.y = ty;
                    g.width = cx;
                    g.height = cy;
                    Tiles[r, c] = g;
                    tx += cx;
                }
                ty += cy;
            }
        }

        void DrawGrid(Graphics g)
        {
            if (Tiles == null) return;
            Pen p = new Pen(Color.Black, 1);
            for(int r = 0;r<N;r++)
            {
                for(int c=0;c<N;c++)
                {
                    Grid cell = Tiles[r, c];
                    Brush b = new SolidBrush(GetColor(cell.type));
                    g.FillRectangle(b, cell.x, cell.y, cell.width, cell.height);
                    g.DrawRectangle(p, cell.x, cell.y, cell.width, cell.height);
                }
            }

            //MessageBox.Show("Grid size: " + N.ToString() + "x" + N.ToString());
        }
        Color GetColor(string type)
        {
            switch (type)
            {
                case "Start": return Color.FromArgb(30, 110, 220);
                case "Goal": return Color.FromArgb(240, 180, 0);
                case "Obstacle": return Color.FromArgb(40, 40, 40);
                case "Mud": return Color.FromArgb(139, 100, 60);
                case "Water": return Color.FromArgb(100, 170, 230);
                default: return Color.White;
            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            nc = int.Parse(textBox1.Text);
            if (nc >= 5 && nc <= 20)
            {
                N = nc;
                createGrid();
                Invalidate();
            }
            else
            {
                MessageBox.Show("Please enter a number between 5 and 12.");
            }

        }
    }
}
