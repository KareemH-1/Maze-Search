using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.IO;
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
            public Bitmap img;
        }

        class CellChange
        {
            public Grid Cell;
            public string Type;

            public CellChange(Grid cell, string type)
            {
                Cell = cell;
                Type = type;
            }
        }

        int N = 0;
        Grid[,] Tiles;
        int XB = 20, YB = 60;
        int cx, cy;
        int nc = 0;
        String currentBlock = "None";
        int r = -1, c = -1;
        bool isMouseDown = false;
        Bitmap imgWall, imgMud, imgWater, imgEraser;
        List<CellChange> undoHistory = new List<CellChange>();
        List<CellChange> redoHistory = new List<CellChange>();

        int eX = -1, eY = -1;
        void LoadImages()
        {
            string dir = GetDataFolder("assets");
            imgWall = new Bitmap(Path.Combine(dir, "Wall.png"));
            imgMud = new Bitmap(Path.Combine(dir, "mud.png"));
            imgWater = new Bitmap(Path.Combine(dir, "water.jpg"));
            imgEraser = new Bitmap(Path.Combine(dir, "Eraser.png"));
        }
        public Game()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.KeyDown += Game_KeyDown;
            UpdateHistoryButtons();
            this.Paint += Game_Paint;
            this.MouseDown += Game_MouseDown;
            this.MouseMove += Game_MouseMove;
            this.MouseUp += Game_MouseUp;
            textBox1.KeyDown += textBox1_KeyDown;
            comboBox1.Items.AddRange(new string[]
            {
                    "BFS",
                    "DFS",
                    "UCS",
                    "A*",
                    "Best First",
                    "Compare Mode"
            }
            );
            pictureBox1.Visible = false;
            label4.Visible = false;
            LoadImages();
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }
        private string GetDataFolder(string name = "data")
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            DirectoryInfo? currentDir = new DirectoryInfo(baseDir);

            while (currentDir != null && currentDir.GetFiles("*.csproj").Length == 0)
            {
                currentDir = currentDir.Parent;
            }

            string rootDir = currentDir != null ? currentDir.FullName : baseDir;
            string folderPath = Path.Combine(rootDir, name);
            Directory.CreateDirectory(folderPath);
            return folderPath;
        }
        private void Game_MouseMove(object sender, MouseEventArgs e)
        {
            int oldEX = eX, oldEY = eY;
            if (Tiles != null && Tiles.Length > 0 && currentBlock != "None")
            {
                int x = Tiles[0, 0].x;
                int y = Tiles[0, 0].y;
                int WH = Tiles[0, 0].width * N;

                if (e.X >= x && e.X <= x + WH &&
                    e.Y >= y && e.Y <= y + WH)
                {
                    this.Cursor = Cursors.Cross;
                    eX = e.X;
                    eY = e.Y;
                }
                else
                {
                    this.Cursor = Cursors.Arrow;
                    eX = -1;
                    eY = -1;
                }
            }
            else
            {
                this.Cursor = Cursors.Arrow;
                eX = -1;
                eY = -1;
            }

            int oldR = r, oldC = c;

            if (Tiles != null && e.X >= XB && e.Y >= YB)
            {
                c = (e.X - XB) / cx;
                r = (e.Y - YB) / cy;
                if (r >= N || c >= N) r = c = -1;
            }
            else
            {
                r = c = -1;
            }

            bool changed = oldR != r || oldC != c || oldEX != eX || oldEY != eY;

            if ((isMouseDown && r != -1 && c != -1) && (PlaceBlock(r, c, false))) changed = true;

            if (changed) Invalidate();
        }
        private void Game_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            isMouseDown = true;
            if ((r != -1 && c != -1) && PlaceBlock(r, c, true)) Invalidate();
        }

        private void Game_MouseUp(object sender, MouseEventArgs e)
        {
            isMouseDown = false;
            r = c = -1;
            Invalidate();
        }

        private void ChangeCellType(Grid cell, string type)
        {
            if (cell.type == type) return;

            undoHistory.Add(new CellChange(cell, cell.type));
            redoHistory.Clear();
            cell.type = type;
            UpdateHistoryButtons();
        }

        private void UndoCellChange()
        {
            if (undoHistory.Count == 0) return;

            CellChange change = undoHistory[undoHistory.Count - 1];
            undoHistory.RemoveAt(undoHistory.Count - 1);
            redoHistory.Add(new CellChange(change.Cell, change.Cell.type));
            change.Cell.type = change.Type;
            UpdateHistoryButtons();
            Invalidate();
        }

        private void RedoCellChange()
        {
            if (redoHistory.Count == 0) return;

            CellChange change = redoHistory[redoHistory.Count - 1];
            redoHistory.RemoveAt(redoHistory.Count - 1);
            undoHistory.Add(new CellChange(change.Cell, change.Cell.type));
            change.Cell.type = change.Type;
            UpdateHistoryButtons();
            Invalidate();
        }

        private void UpdateHistoryButtons()
        {
            if (undoHistory.Count > 0)
            {
                button3.Enabled = true;
            }
            else
            {
                button3.Enabled = false;
            }

            if (redoHistory.Count > 0)
            {
                button4.Enabled = true;
            }
            else
            {
                button4.Enabled = false;
            }
        }

        private void Game_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Z)
            {
                UndoCellChange();
            }
            else if (e.Control && e.KeyCode == Keys.Y)
            {
                RedoCellChange();
            }
        }

        bool PlaceBlock(int row, int col, bool isClick)
        {
            Grid cell = Tiles[row, col];
            string t = currentBlock;

            if (t == "None") return false;
            if (cell.type == t) return false;

            if ((t == "Start" || t == "Goal") && !isClick) return false;

            if (t != "Blank" && (cell.type == "Start" || cell.type == "Goal")) return false;

            if (t == "Start")
            {
                for (int r = 0; r < N; r++)
                {
                    for (int c = 0; c < N; c++)
                    {
                        if (Tiles[r, c].type == "Start")
                        {
                            ChangeCellType(Tiles[r, c], "Blank");
                            break;
                        }
                    }
                }
            }
            ChangeCellType(cell, t);
            return true;
        }
        private void Game_Paint(object sender, PaintEventArgs e)
        {
            DrawGrid(e.Graphics);
            DrawCursor(e.Graphics);
        }

        void DrawCursor(Graphics g)
        {
            if (eX == -1 || eY == -1) return;

            int previewSize = 24;
            Rectangle preview = new Rectangle(eX + 2, eY + 2, previewSize, previewSize);
            Bitmap previewImage = null;
            if (currentBlock == "Blank") previewImage = imgEraser;
            else if (currentBlock == "Wall") previewImage = imgWall;
            else if (currentBlock == "Mud") previewImage = imgMud;
            else if (currentBlock == "Water") previewImage = imgWater;

            if (previewImage != null)
            {
                g.DrawImage(previewImage, preview);
                Brush overlay = new SolidBrush(Color.FromArgb(70, Color.White));
                g.FillRectangle(overlay, preview);
                overlay.Dispose();
            }
            else
            {
                Brush brush = new SolidBrush(Color.FromArgb(150, GetColor(currentBlock)));
                g.FillRectangle(brush, preview);
                brush.Dispose();
            }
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
                    g.type = "Blank";
                }
                ty += cy;
            }
        }

        void DrawGrid(Graphics g)
        {
            if (Tiles == null) return;

            Pen p = new Pen(Color.Black, 1);
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            Brush costBrush = new SolidBrush(Color.FromArgb(120, Color.Gray));
            Font costFont = new Font("Arial", 6, FontStyle.Bold);

            int goalIdx = 1;
            for (int r = 0; r < N; r++)
            {
                for (int c = 0; c < N; c++)
                {
                    Grid cell = Tiles[r, c];
                    Bitmap img;
                    if (cell.type == "Wall")
                    {
                        img = imgWall;
                    }
                    else if (cell.type == "Mud")
                    {
                        img = imgMud;
                    }
                    else if (cell.type == "Water")
                    {
                        img = imgWater;
                    }
                    else
                    {
                        img = null;
                    }

                    if (img != null)
                    {
                        g.DrawImage(img, cell.x, cell.y, cell.width, cell.height);


                    }
                    else
                    {
                        Brush b = new SolidBrush(GetColor(cell.type));
                        g.FillRectangle(b, cell.x, cell.y, cell.width, cell.height);
                        Font labelFont = new Font("Arial", 14, FontStyle.Bold);
                        if (cell.type == "Start")
                        {
                            g.DrawString(
                                "S",
                                labelFont,
                                Brushes.White,
                                new RectangleF(cell.x, cell.y, cell.width, cell.height),
                                sf
                            );
                        }
                        else if (cell.type == "Goal")
                        {
                            g.DrawString(
                                $"G{goalIdx}",
                                labelFont,
                                Brushes.White,
                                new RectangleF(cell.x, cell.y, cell.width, cell.height),
                                sf
                            );

                            goalIdx++;
                        }
                    }
                    if (cell.type == "Blank" || cell.type == "Water" || cell.type == "Mud")
                    {
                        string cost = "1";
                        Font WaterMudFont = new Font("Arial", 8, FontStyle.Bold);

                        if (cell.type == "Water")
                        {
                            cost = "3";
                            Brush watercostbsh = new SolidBrush(Color.FromArgb(120, Color.White));
                            g.DrawString(
                                cost,
                                WaterMudFont,
                                watercostbsh,
                                new RectangleF(cell.x, cell.y, cell.width, cell.height),
                                sf
                            );

                        }
                        else if (cell.type == "Mud")
                        {

                            cost = "5";
                            g.DrawString(
                                cost,
                                WaterMudFont,
                                costBrush,
                                new RectangleF(cell.x, cell.y, cell.width, cell.height),
                                sf
                            );
                        }
                        else
                        {
                            g.DrawString(
                                cost,
                                costFont,
                                costBrush,
                                new RectangleF(cell.x, cell.y, cell.width, cell.height),
                                sf
                            );
                        }

                    }
                    g.DrawRectangle(p, cell.x, cell.y, cell.width, cell.height);
                }
            }

            int totalW = (N) * Tiles[0, 0].width;
            int totalH = (N) * Tiles[0, 0].height;

            int startX = Tiles[0, 0].x;
            int startY = Tiles[0, 0].y;

            Font font = new Font("system", 16f, FontStyle.Bold);
            string gridLabel = $"Grid: {N}x{N}";
            g.DrawString(gridLabel, font, Brushes.Black, startX, startY - 50);

            int legendX = startX + (int)g.MeasureString(gridLabel, font).Width + 16;
            int legendY = startY - 44;
            legendX = DrawLegendItem(g, legendX, legendY, "Blank", Color.White);
            legendX = DrawLegendItem(g, legendX, legendY, "Start", GetColor("Start"));
            legendX = DrawLegendItem(g, legendX, legendY, "Goal", GetColor("Goal"));
            legendX = DrawLegendItem(g, legendX, legendY, "Wall", Color.White, imgWall);
            legendX = DrawLegendItem(g, legendX, legendY, "Mud", GetColor("Mud"), imgMud);
            DrawLegendItem(g, legendX, legendY, "Water", GetColor("Water"), imgWater);

            int padding = 4;
            Pen borderP = new Pen(Color.Black, 12);

            g.DrawLine(borderP, startX - padding, startY, startX + totalW + padding, startY);
            g.DrawLine(borderP, startX - padding, startY + totalH, startX + totalW + padding, startY + totalH);

            g.DrawLine(borderP, startX, startY - padding, startX, startY + totalH + padding);
            g.DrawLine(borderP, startX + totalW, startY - padding, startX + totalW, startY + totalH + padding);

        }

        private int DrawLegendItem(Graphics g, int x, int y, string name, Color color, Bitmap image = null)
        {
            Rectangle swatch = new Rectangle(x, y, 26, 16);
            if (image == null)
            {
                Brush brush = new SolidBrush(color);
                g.FillRectangle(brush, swatch);
                brush.Dispose();
            }
            else
            {
                g.DrawImage(image, swatch);
            }

            Pen white = new Pen(Color.White, 5);
            g.DrawRectangle(white, swatch);
            white.Dispose();
            Font legendFont = SystemFonts.DefaultFont;
            g.DrawString(name, legendFont, Brushes.Black, x + 26 + 5, y);
            return x + 31 + (int)g.MeasureString(name, legendFont).Width + 10;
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

        void radiocheck()
        {
            pictureBox1.Image = null;
            pictureBox1.BackColor = Color.Transparent;
            label4.Visible = false;
            if (radioButton1.Checked)
            {
                pictureBox1.Visible = true;
                label4.Visible = true;
                label4.Text = "Blank";
                pictureBox1.BackColor = Color.White;
                currentBlock = "Blank";
            }
            else if (radioButton2.Checked)
            {
                pictureBox1.Visible = true;
                label4.Visible = true;
                label4.Text = "Start";
                pictureBox1.BackColor = Color.Blue;
                currentBlock = "Start";
            }
            else if (radioButton3.Checked)
            {
                pictureBox1.Visible = true;
                label4.Visible = true;
                label4.Text = "Goal";
                pictureBox1.BackColor = Color.Gold;
                currentBlock = "Goal";
            }
            else if (radioButton4.Checked)
            {
                pictureBox1.Visible = true;
                label4.Visible = true;
                label4.Text = "Wall";
                pictureBox1.Image = imgWall;
                currentBlock = "Wall";
            }
            else if (radioButton5.Checked)
            {
                pictureBox1.Visible = true;
                label4.Visible = true;
                label4.Text = "Mud";
                pictureBox1.Image = imgMud;
                currentBlock = "Mud";
            }
            else if (radioButton6.Checked)
            {
                pictureBox1.Visible = true;
                label4.Visible = true;
                label4.Text = "Water";
                pictureBox1.Image = imgWater;
                currentBlock = "Water";
            }
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            radiocheck();
        }
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            radiocheck();
        }
        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            radiocheck();
        }
        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            radiocheck();
        }
        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            radiocheck();
        }
        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            radiocheck();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
            radioButton6.Checked = false;
            comboBox1.SelectedIndex = -1;
            label4.Visible = false;
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    ChangeCellType(Tiles[i, j], "Blank");
                }
            }
            Invalidate();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                string text = textBox1.Text.Trim();

                if (text == "")
                {
                    MessageBox.Show("Please enter a number.");
                    return;
                }

                int nc;
                if (!int.TryParse(text, out nc))
                {
                    MessageBox.Show("Please enter a number, not text.");
                    return;
                }

                if (nc < 5 || nc > 30)
                {
                    MessageBox.Show("Please enter a number between 5 and 30.");
                    return;
                }

                N = nc;
                createGrid();
                undoHistory.Clear();
                redoHistory.Clear();
                UpdateHistoryButtons();
                Invalidate();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            label6.Text = trackBar1.Value.ToString() + "ms";
            //animationTimer.Interval = trackBar1.Value;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            RedoCellChange();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UndoCellChange();
        }
    }
}
