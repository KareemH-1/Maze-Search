using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Maze_Search
{
    public partial class Game : Form
    {
        class Pacman
        {
            public int pathIdx = 0;
            public char dir = 'r';
            public List<Bitmap> animation = new List<Bitmap>();
            public int currIdx = 0;
        }
        class Grid
        {
            public int x, y, width, height;
            public String type = "Blank";
            public string searchType = "";
            public bool isCurrentPopped;
            public Bitmap img;
        }

        class GridSaveData
        {
            public int N { get; set; }
            public string[][]? CellTypes { get; set; }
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

        int N = 5;
        Grid[,] Tiles;
        Grid currentPoppedCell;
        int XB = 300, YB = 10;
        int columnLabelHeight = 32;
        int columnGridGap = 6;
        int gridBottomMargin = 50;
        int gridBorderThickness = 12;
        int cx, cy;
        int nc = 0;
        String currentBlock = "None";
        int r = -1, c = -1;
        bool isMouseDown = false;
        Bitmap imgWall, imgMud, imgWater, imgEraser, imgCherry;
        Pacman pacman = new Pacman();
        List<int[]> pacmanPath = new List<int[]>();
        int[]? pacmanGoal;
        int pacmanAnimationInterval = 250;
        int pacmanCurrentInterval = 250;
        int pacmanMovementEdgeCount;
        int pacmanMovementTickIndex;
        int pacmanMovementTickTarget;
        bool isPacmanMoving;
        bool isPacmanEating;
        bool showPacmanAnimation;
        bool showGoalCherry;
        List<CellChange> undoHistory = new List<CellChange>();
        List<CellChange> redoHistory = new List<CellChange>();

        int eX = -1, eY = -1;
        int hoverX = -1, hoverY = -1;
        System.Windows.Forms.Timer animationTimer;
        Process pythonProcess;
        algorithmOutput? animationOutput;
        string animationAlgorithm = "";
        List<int[]> animationFrontier = new List<int[]>();
        int animationStepIndex;
        int animationPathIndex;
        bool isAnimating;
        bool isClosing;


        private int GetGridTop()
        {
            return YB + columnLabelHeight + columnGridGap;
        }

        void LoadImages()
        {
            string dir = GetDataFolder("assets");
            imgWall = new Bitmap(Path.Combine(dir, "Wall.png"));
            imgMud = new Bitmap(Path.Combine(dir, "mud.png"));
            imgWater = new Bitmap(Path.Combine(dir, "water.jpg"));
            imgEraser = new Bitmap(Path.Combine(dir, "Eraser.png"));
            imgCherry = new Bitmap(Path.Combine(dir, "Cherry.png"));

            string pacmanDir = Path.Combine(dir, "pacman");
            for (int frameIndex = 0; frameIndex <= 10; frameIndex++)
            {
                string framePath = Path.Combine(pacmanDir, "pacman" + frameIndex + ".png");
                pacman.animation.Add(new Bitmap(framePath));
            }
        }
        public Game()
        {
            InitializeComponent();
            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Tick += AnimationTimer_Tick;
            FormClosing += Game_FormClosing;
            FormClosed += Game_FormClosed;
            SetupTable();
            FillTestSteps();
            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.KeyDown += Game_KeyDown;
            UpdateHistoryButtons();
            this.Load += Game_Load;
            this.Paint += Game_Paint;
            this.MouseDown += Game_MouseDown;
            this.MouseMove += Game_MouseMove;
            this.MouseUp += Game_MouseUp;
            textBox1.KeyDown += textBox1_KeyDown;
            this.BackColor = Color.FromArgb(11, 19, 36);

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
            panel2.BackColor = Color.FromArgb(20, 33, 58);
            panel2.Paint += panel2_Paint;
            panel2.Location = new Point(ClientSize.Width - panel2.Width - 12, 12);
            panel2.Height = ClientSize.Height - 24;
            panel2.AutoScroll = true;
            panel1.SetBounds(12, ClientSize.Height - 250, panel2.Left - 24, 250);
            panel1.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            Pen border = new Pen(Color.FromArgb(70, 100, 150), 2);
            e.Graphics.DrawRectangle(border, 1, 1, panel2.Width - 3, panel2.Height - 3);
            border.Dispose();
        }
        private void Game_Load(object? sender, EventArgs e)
        {
            createGrid();
            textBox1.Text = 5.ToString();
            this.Invalidate();
        }

        private void Game_FormClosing(object? sender, FormClosingEventArgs e)
        {
            Process? runningProcess = pythonProcess;
            if (runningProcess != null && !runningProcess.HasExited)
            {
                try
                {
                    runningProcess.Kill(true);
                }
                catch (InvalidOperationException) when (runningProcess.HasExited)
                {
                }
                catch (InvalidOperationException ex)
                {
                    e.Cancel = true;
                    MessageBox.Show("Could not stop the search process: " + ex.Message);
                    return;
                }
                catch (System.ComponentModel.Win32Exception ex)
                {
                    e.Cancel = true;
                    MessageBox.Show("Could not stop the search process: " + ex.Message);
                    return;
                }
            }

            isClosing = true;
            animationTimer.Stop();
        }

        private void Game_FormClosed(object? sender, FormClosedEventArgs e)
        {
            animationTimer.Dispose();
            imgCherry.Dispose();
            for (int frameIndex = 0; frameIndex < pacman.animation.Count; frameIndex++)
            {
                pacman.animation[frameIndex].Dispose();
            }
            Application.Exit();
        }

        private string GetDataFolder(string name = "data")
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            DirectoryInfo? currentDir = new DirectoryInfo(baseDir);

            while (currentDir != null && currentDir.GetFiles("*.csproj").Length == 0)
            {
                currentDir = currentDir.Parent;
            }

            string rootDir = baseDir;
            if (currentDir != null)
            {
                rootDir = currentDir.FullName;
            }
            string folderPath = Path.Combine(rootDir, name);
            Directory.CreateDirectory(folderPath);
            return folderPath;
        }
        private void Game_MouseMove(object sender, MouseEventArgs e)
        {
            if (isAnimating)
            {
                r = -1;
                c = -1;
                hoverX = -1;
                hoverY = -1;
                eX = -1;
                eY = -1;
                this.Cursor = Cursors.Arrow;
                return;
            }

            int oldEX = eX, oldEY = eY;
            int oldHoverX = hoverX, oldHoverY = hoverY;
            hoverX = e.X;
            hoverY = e.Y;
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

            if (Tiles != null && e.X >= Tiles[0, 0].x && e.Y >= Tiles[0, 0].y)
            {
                c = (e.X - Tiles[0, 0].x) / cx;
                r = (e.Y - Tiles[0, 0].y) / cy;
                if (r >= N || c >= N) r = c = -1;
            }
            else
            {
                r = c = -1;
            }

            bool changed = oldR != r || oldC != c || oldEX != eX || oldEY != eY ||
                oldHoverX != hoverX || oldHoverY != hoverY;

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
            cell.searchType = "";
            UpdateHistoryButtons();
        }

        private void UndoCellChange()
        {
            if (isAnimating) return;
            if (undoHistory.Count == 0) return;

            ClearSearchStates();
            CellChange change = undoHistory[undoHistory.Count - 1];
            undoHistory.RemoveAt(undoHistory.Count - 1);
            redoHistory.Add(new CellChange(change.Cell, change.Cell.type));
            change.Cell.type = change.Type;
            UpdateHistoryButtons();
            Invalidate();
        }

        private void RedoCellChange()
        {
            if (isAnimating) return;
            if (redoHistory.Count == 0) return;

            ClearSearchStates();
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
            if (isAnimating) return false;

            Grid cell = Tiles[row, col];
            string t = currentBlock;

            if (t == "None") return false;
            if (cell.type == t) return false;

            if ((t == "Start" || t == "Goal") && !isClick) return false;

            if (t != "Blank" && (cell.type == "Start" || cell.type == "Goal")) return false;

            ClearSearchStates();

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
            //DrawTable(e.Graphics);
            DrawCursor(e.Graphics);
            DrawCellCoordinates(e.Graphics);

        }

        void SetupTable()
        {
            panel1.Visible = true;
            panel1.BringToFront();

            DataGridView t = dataGridView1;
            t.Dock = DockStyle.Fill;
            t.BorderStyle = BorderStyle.None;
            t.ColumnHeadersHeight = 36;
            t.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            t.RowHeadersVisible = false;
            t.AllowUserToAddRows = false;
            t.AllowUserToDeleteRows = false;
            t.ReadOnly = true;
            t.MultiSelect = false;
            t.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            t.BackgroundColor = Color.FromArgb(11, 19, 36);
            t.GridColor = Color.FromArgb(70, 100, 150);
            t.EnableHeadersVisualStyles = false;
            t.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            t.CellBorderStyle = DataGridViewCellBorderStyle.Single;

            t.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(28, 45, 78);
            t.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            t.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(28, 45, 78);
            t.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

            t.DefaultCellStyle.BackColor = Color.FromArgb(48, 72, 112);
            t.DefaultCellStyle.ForeColor = Color.White;
            t.DefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 125, 215);
            t.DefaultCellStyle.SelectionForeColor = Color.White;
            t.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            string[] names = { "Step", "Current Node", "Action", "G Cost", "H Cost", "F Cost", "Parent Node", "Status" };
            //int[] widths = { 150, 200, 200, 200, 200, 200, 200, 200 };

            t.Columns.Clear();
            for (int i = 0; i < names.Length; i++)
            {
                t.Columns.Add(names[i], names[i]);
                //t.Columns[i].Width = widths[i];
            }
        }

        void AddStep(int step, int[] node, string action, int g, int h, int f, int[] parent, string status)
        {
            string nodeText = "(" + node[0] + ", " + node[1] + ")";
            string parentText = "None";
            if (parent != null)
            {
                parentText = "(" + parent[0] + ", " + parent[1] + ")";
            }

            int index = dataGridView1.Rows.Add(step, nodeText, action, g, h, f, parentText, status);
            DataGridViewRow row = dataGridView1.Rows[index];

            


            dataGridView1.FirstDisplayedScrollingRowIndex = index;
        }


        void FillTestSteps()
        {
            dataGridView1.Rows.Clear();
            for (int i = 1; i <= 100; i++)
            {
                int[] node = { i % 20, i % 15 };
                int[] parent = { (i - 1) % 20, (i - 1) % 15 };
                string status = "Open";
                if (i % 3 == 0) status = "Closed";

                AddStep(i, node, "Exploring Node", i * 2, i * 3, i * 5, parent, status);
            }
        }

        /*void DrawTable(Graphics g)
        {
            int available = ClientSize.Height - GetGridTop() - gridBottomMargin - gridBorderThickness;
            int availableWidth = ClientSize.Width - XB;
            if (availableWidth < available) available = availableWidth;

            int totalH = available;
            int width = 650;

            int startX = available + XB + 50;
            int startY = GetGridTop();
            Brush headerbg = new SolidBrush(Color.DarkOrange);
            Pen p = new Pen(Color.Black, 5);
            Pen p2 = new Pen(Color.Black, 3);

            int columns = 8;
            int rows = 5;
            int headerheight = 40;

            float colwidth = width / columns;
            int bodyheight = totalH - headerheight;
            float rowheight = bodyheight / rows;

            g.FillRectangle(headerbg, startX, startY, width, headerheight);
            g.DrawLine(p, startX, startY + headerheight, startX + width, startY + headerheight);
            for (int r = 1; r < rows; r++)
            {
                float y = startY + headerheight + (r * rowheight);
                g.DrawLine(p2, startX, y, startX + width, y);
            }
            for (int i = 1; i < columns; i++)
            {
                float x = startX + (i * colwidth);
                g.DrawLine(p2, x, startY, x, startY + totalH);
            }

            g.DrawRectangle(p, new Rectangle(startX, startY, width, totalH));
        }*/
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
        void DrawCellCoordinates(Graphics g)
        {
            if (isAnimating || r == -1 || c == -1 || hoverX == -1 || hoverY == -1) return;

            string coordinates = $"({r},{c})";
            int padding = 4;
            SizeF textSize = g.MeasureString(coordinates, SystemFonts.DefaultFont);
            int width = (int)textSize.Width + padding * 2;
            int height = (int)textSize.Height + padding * 2;
            int x = hoverX + 24;
            int y = hoverY + 24;

            if (x + width > ClientSize.Width) x = hoverX - width - 8;
            if (y + height > ClientSize.Height) y = hoverY - height - 8;
            x = Math.Max(0, x);
            y = Math.Max(0, y);

            Rectangle bounds = new Rectangle(x, y, width, height);
            Brush background = new SolidBrush(Color.FromArgb(230, 30, 50, 85));
            Brush foreground = new SolidBrush(Color.White);
            g.FillRectangle(background, bounds);
            g.DrawString(coordinates, SystemFonts.DefaultFont, foreground,
                x + padding, y + padding);
            foreground.Dispose();
            background.Dispose();
        }
        void createGrid()
        {

            Tiles = new Grid[N, N];
            currentPoppedCell = null;
            int available = panel1.Top - GetGridTop() - gridBorderThickness - 8;
            int availableWidth = panel2.Left - XB - gridBorderThickness;
            if (availableWidth < available) available = availableWidth;
            int cellSize = available / N;
            if (cellSize < 10) cellSize = 10;
            cx = cy = cellSize;

            int tx, ty = GetGridTop();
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

            int available = ClientSize.Height - GetGridTop() - gridBottomMargin - gridBorderThickness;
            int availableWidth = ClientSize.Width - XB;
            if (availableWidth < available) available = availableWidth;

            int totalW = available;
            int totalH = available;

            int startX = XB;
            int startY = GetGridTop();

            if (Tiles != null)
            {
                totalW = Tiles[0, N - 1].x + Tiles[0, N - 1].width - startX;
                totalH = Tiles[N - 1, 0].y + Tiles[N - 1, 0].height - startY;

                Pen p = new Pen(Color.Black, 1);
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                Brush costBrush = new SolidBrush(Color.FromArgb(120, Color.White));
                Brush waterCostBrush = new SolidBrush(Color.FromArgb(150, Color.White));
                Font axisFont = CreateScaledCellFont(0.09f);
                Font startGoalFont = CreateScaledCellFont(0.12f);
                Font blankCostFont = CreateScaledCellFont(0.055f);
                Font terrainCostFont = CreateScaledCellFont(0.07f);

                int goalIdx = 1;
                for (int r = 0; r < N; r++)
                {
                    for (int c = 0; c < N; c++)
                    {
                        Grid cell = Tiles[r, c];
                        if (!g.IsVisible(cell.x, cell.y, cell.width, cell.height))
                        {
                            continue;
                        }

                        g.DrawString(
                            c.ToString(),
                            axisFont,
                            Brushes.White,
                            new RectangleF(
                                cell.x,
                                startY - columnGridGap - columnLabelHeight,
                                cell.width,
                                columnLabelHeight
                            ),
                            sf
                        );
                        if (c == 0)
                        {
                            g.DrawString(
                                r.ToString(),
                                axisFont,
                                Brushes.White,
                                new RectangleF(startX - 38, cell.y, 32, cell.height),
                                sf
                            );
                        }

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
                            b.Dispose();
                            if (cell.type == "Start")
                            {
                                g.DrawString(
                                    "S",
                                    startGoalFont,
                                    Brushes.White,
                                    new RectangleF(cell.x, cell.y, cell.width, cell.height),
                                    sf
                                );
                            }
                            else if (cell.type == "Goal")
                            {
                                g.DrawString(
                                    $"G{goalIdx}",
                                    startGoalFont,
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
                            if (cell.type == "Water")
                            {
                                cost = "3";
                                g.DrawString(
                                    cost,
                                    terrainCostFont,
                                    waterCostBrush,
                                    new RectangleF(cell.x, cell.y, cell.width, cell.height),
                                    sf
                                );

                            }
                            else if (cell.type == "Mud")
                            {

                                cost = "5";
                                g.DrawString(
                                    cost,
                                    terrainCostFont,
                                    costBrush,
                                    new RectangleF(cell.x, cell.y, cell.width, cell.height),
                                    sf
                                );
                            }
                            else
                            {
                                g.DrawString(
                                    cost,
                                    blankCostFont,
                                    costBrush,
                                    new RectangleF(cell.x, cell.y, cell.width, cell.height),
                                    sf
                                );
                            }

                        }
                        if (cell.searchType != "")
                        {
                            Brush searchBrush = new SolidBrush(GetSearchColor(cell.searchType));
                            g.FillRectangle(searchBrush, cell.x, cell.y, cell.width, cell.height);
                            searchBrush.Dispose();
                        }
                        g.DrawRectangle(p, cell.x, cell.y, cell.width, cell.height);
                        if (cell.isCurrentPopped)
                        {
                            int inset = 3;
                            int highlightWidth = Math.Max(1, cell.width - inset * 2);
                            int highlightHeight = Math.Max(1, cell.height - inset * 2);
                            int penWidth = Math.Max(2, Math.Min(cell.width, cell.height) / 18);
                            Pen currentNodePen = new Pen(Color.Cyan, penWidth);
                            g.DrawRectangle(
                                currentNodePen,
                                cell.x + inset,
                                cell.y + inset,
                                highlightWidth,
                                highlightHeight);
                            currentNodePen.Dispose();
                        }
                    }
                }



                Font font = new Font("system", 16f, FontStyle.Bold);
                string gridLabel = $"Grid: {N}x{N}";
                int legendX = 12;
                int legendY = YB;
                g.DrawString(gridLabel, font, Brushes.White, legendX, legendY);
                legendY += 50;
                DrawLegendItem(g, legendX, legendY, "Blank", Color.FromArgb(80, 110, 160));
                legendY += 26;
                DrawLegendItem(g, legendX, legendY, "Start", GetColor("Start"));
                legendY += 26;
                DrawLegendItem(g, legendX, legendY, "Goal", GetColor("Goal"));
                legendY += 26;
                DrawLegendItem(g, legendX, legendY, "Wall", Color.White, imgWall);
                legendY += 26;
                DrawLegendItem(g, legendX, legendY, "Mud", GetColor("Mud"), imgMud);
                legendY += 26;
                DrawLegendItem(g, legendX, legendY, "Water", GetColor("Water"), imgWater);
                legendY += 26;
                DrawLegendItem(g, legendX, legendY, "Explored", GetSearchColor("explored"));
                legendY += 26;
                DrawLegendItem(g, legendX, legendY, "Frontier", GetSearchColor("frontier"));
                legendY += 26;
                DrawLegendItem(g, legendX, legendY, "Current popped", Color.Cyan);
                legendY += 26;
                DrawLegendItem(g, legendX, legendY, "Path", GetSearchColor("path"));

                font.Dispose();
                axisFont.Dispose();
                startGoalFont.Dispose();
                blankCostFont.Dispose();
                terrainCostFont.Dispose();
                costBrush.Dispose();
                waterCostBrush.Dispose();
                sf.Dispose();
                p.Dispose();
            }
            Pen borderP = new Pen(Color.FromArgb(60, 90, 140), gridBorderThickness);
            int borderThickness = (int)borderP.Width;
            int borderOffset = borderThickness / 2;
            g.DrawRectangle(
                borderP,
                startX - borderOffset,
                startY - borderOffset,
                totalW + borderThickness,
                totalH + borderThickness
            );
            borderP.Dispose();

            DrawPacmanAndCherry(g);

        }

        private void DrawPacmanAndCherry(Graphics g)
        {
            if (!showPacmanAnimation && !showGoalCherry)
            {
                return;
            }

            if (showPacmanAnimation && pacmanPath.Count > 0 && pacman.animation.Count > 0)
            {
                int[] coordinate = pacmanPath[pacman.pathIdx];
                if (IsValidCoordinate(coordinate))
                {
                    Grid pacmanCell = Tiles[coordinate[0], coordinate[1]];
                    Bitmap frame = pacman.animation[pacman.currIdx];
                    float scale = pacmanCell.width * 2f / frame.Width;
                    float imageWidth = frame.Width * scale;
                    float imageHeight = frame.Height * scale;
                    float centerX = pacmanCell.x + pacmanCell.width / 2f;
                    float centerY = pacmanCell.y + pacmanCell.height / 2f;
                    float bodyCenterX = frame.Width * 0.2675f;
                    float bodyCenterY = frame.Height / 2f;
                    float rotation = 0f;
                    if (pacman.dir == 'l')
                    {
                        rotation = 180f;
                    }
                    else if (pacman.dir == 'u')
                    {
                        rotation = 270f;
                    }
                    else if (pacman.dir == 'd')
                    {
                        rotation = 90f;
                    }

                    g.TranslateTransform(centerX, centerY);
                    g.RotateTransform(rotation);
                    g.DrawImage(
                        frame,
                        -bodyCenterX * scale,
                        -bodyCenterY * scale,
                        imageWidth,
                        imageHeight);
                    g.RotateTransform(-rotation);
                    g.TranslateTransform(-centerX, -centerY);
                }
            }

            if (showGoalCherry && IsValidCoordinate(pacmanGoal))
            {
                Grid goalCell = Tiles[pacmanGoal[0], pacmanGoal[1]];
                int cherryWidth = goalCell.width * 2 / 3;
                int cherryHeight = goalCell.height * 2 / 3;
                Rectangle cherryBounds = new Rectangle(
                    goalCell.x + (goalCell.width - cherryWidth) / 2,
                    goalCell.y + (goalCell.height - cherryHeight) / 2,
                    cherryWidth,
                    cherryHeight);
                g.DrawImage(imgCherry, cherryBounds);
            }
        }

        private Font CreateScaledCellFont(float cellSizeRatio)
        {
            float cellSize = cx;
            if (cy < cellSize) cellSize = cy;

            float fontSize = cellSize * cellSizeRatio;
            if (fontSize < 5f) fontSize = 5f;
            if (fontSize > 36f) fontSize = 36f;
            return new Font("Arial", fontSize, FontStyle.Bold);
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

            Pen white = new Pen(Color.FromArgb(11, 19, 36), 5);
            g.DrawRectangle(white, swatch);
            white.Dispose();
            Font legendFont = SystemFonts.DefaultFont;
            g.DrawString(name, legendFont, Brushes.White, x + 26 + 5, y);
            return x + 31 + (int)g.MeasureString(name, legendFont).Width + 10;
        }

        Color GetColor(string type)
        {
            if (type == "Start") return Color.FromArgb(30, 110, 220);
            if (type == "Goal") return Color.FromArgb(240, 180, 0);
            if (type == "Obstacle") return Color.FromArgb(40, 40, 40);
            if (type == "Mud") return Color.FromArgb(139, 100, 60);
            if (type == "Water") return Color.FromArgb(100, 170, 230);
            return Color.FromArgb(80, 110, 160);
        }

        private Color GetSearchColor(string type)
        {
            if (type == "explored") return Color.FromArgb(155, Color.Red);
            if (type == "frontier") return Color.FromArgb(155, Color.Yellow);
            if (type == "path") return Color.FromArgb(155, Color.Green);
            return Color.Transparent;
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
                pictureBox1.BackColor = Color.FromArgb(80, 110, 160);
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
            if (isAnimating) return;

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
            radioButton6.Checked = false;
            comboBox1.SelectedIndex = -1;
            label4.Visible = false;
            ClearSearchStates();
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
            if (e.KeyCode == Keys.Enter && !isAnimating)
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

                ClearSearchStates();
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
            if (isPacmanMoving || isPacmanEating)
            {
                animationTimer.Interval = pacmanCurrentInterval;
            }
            else
            {
                animationTimer.Interval = trackBar1.Value;
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (isAnimating) return;

            if (Tiles == null || N <= 0)
            {
                MessageBox.Show("Set the grid size before starting the search.");
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Select an algorithm before starting the search.");
                return;
            }

            string selectedAlgorithm = comboBox1.SelectedItem.ToString();

            algorithmData input = new algorithmData();
            input.algorithm = selectedAlgorithm;
            input.n = N;

            int startRow = -1;
            int startColumn = -1;
            int startCount = 0;

            for (int row = 0; row < N; row++)
            {
                for (int column = 0; column < N; column++)
                {
                    Grid cell = Tiles[row, column];
                    if (cell.type == "Start")
                    {
                        startRow = row;
                        startColumn = column;
                        startCount++;
                    }
                    else if (cell.type == "Goal")
                    {
                        input.goals.Add(new int[] { row, column });
                    }
                    else if (cell.type == "Wall")
                    {
                        input.walls.Add(new int[] { row, column });
                    }
                    else if (cell.type == "Mud")
                    {
                        input.costs.Add(new int[] { row, column, 5 });
                    }
                    else if (cell.type == "Water")
                    {
                        input.costs.Add(new int[] { row, column, 3 });
                    }
                }
            }

            if (startCount != 1)
            {
                MessageBox.Show("Place exactly one start cell before starting the search.");
                return;
            }

            if (input.goals.Count == 0)
            {
                MessageBox.Show("Place at least one goal cell before starting the search.");
                return;
            }

            input.start = new int[] { startRow, startColumn };
            isAnimating = true;
            SetSearchControlsEnabled(false);
            ClearSearchStates();
            Invalidate();
            try
            {
                sendJson(input);
                await RunPythonScript(Path.Combine("Algorithms", "search_algorithms.py"));
                if (isClosing) return;

                algorithmOutput output = readJson();
                if (output.error != "")
                {
                    MessageBox.Show(output.error);
                    EndSearchAnimation();
                    return;
                }

                StartSearchAnimation(output, selectedAlgorithm);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
                EndSearchAnimation();
            }
            catch (IOException ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
                EndSearchAnimation();
            }
            catch (JsonException ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
                EndSearchAnimation();
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
                EndSearchAnimation();
            }
        }

        private void StartSearchAnimation(algorithmOutput output, string selectedAlgorithm)
        {
            animationOutput = output;
            animationAlgorithm = selectedAlgorithm;
            animationFrontier.Clear();
            animationStepIndex = 0;
            animationPathIndex = 0;
            pacmanPath.Clear();
            pacman.pathIdx = 0;
            pacman.currIdx = 0;
            pacman.dir = 'r';
            pacmanGoal = null;
            isPacmanMoving = false;
            isPacmanEating = false;
            showPacmanAnimation = false;
            showGoalCherry = false;
            animationTimer.Interval = trackBar1.Value;
            animationTimer.Start();
        }

        private void AnimationTimer_Tick(object? sender, EventArgs e)
        {
            if (animationOutput != null && animationOutput.steps != null &&
                animationStepIndex < animationOutput.steps.Count)
            {
                searchStep step = animationOutput.steps[animationStepIndex];
                ClearFrontierHighlights();

                if (currentPoppedCell != null)
                {
                    currentPoppedCell.isCurrentPopped = false;
                    InvalidateCell(currentPoppedCell);
                    currentPoppedCell = null;
                }

                if (IsValidCoordinate(step.explored))
                {
                    Grid exploredCell = Tiles[step.explored[0], step.explored[1]];
                    exploredCell.searchType = "explored";
                    exploredCell.isCurrentPopped = true;
                    currentPoppedCell = exploredCell;
                    InvalidateCell(exploredCell);
                }

                if (step.frontier != null)
                {
                    for (int frontierIndex = 0; frontierIndex < step.frontier.Count; frontierIndex++)
                    {
                        int[] coordinate = step.frontier[frontierIndex];
                        if (!IsValidCoordinate(coordinate))
                        {
                            continue;
                        }

                        Grid frontierCell = Tiles[coordinate[0], coordinate[1]];
                        if (frontierCell.searchType == "explored" ||
                            frontierCell.searchType == "frontier")
                        {
                            continue;
                        }

                        frontierCell.searchType = "frontier";
                        animationFrontier.Add(coordinate);
                        InvalidateCell(frontierCell);
                    }
                }

                animationStepIndex++;
                return;
            }

            if (animationOutput != null && animationOutput.path != null &&
                animationPathIndex < animationOutput.path.Count)
            {
                if (animationPathIndex == 0)
                {
                    ClearFrontierHighlights();
                    if (!StartPacmanMovement())
                    {
                        animationTimer.Stop();
                        MessageBox.Show("The search returned an invalid path.");
                        EndSearchAnimation();
                        return;
                    }
                }

                AdvancePacmanMovement();
                while (animationPathIndex < pacmanPath.Count &&
                    animationPathIndex <= pacman.pathIdx)
                {
                    int[] coordinate = pacmanPath[animationPathIndex];
                    Grid pathCell = Tiles[coordinate[0], coordinate[1]];
                    pathCell.searchType = "path";
                    InvalidateCell(pathCell);
                    animationPathIndex++;
                }

                return;
            }

            if (isPacmanEating)
            {
                if (pacman.currIdx < pacman.animation.Count - 1)
                {
                    pacman.currIdx++;
                    int[] currentCoordinate = pacmanPath[pacman.pathIdx];
                    InvalidateCell(Tiles[currentCoordinate[0], currentCoordinate[1]]);
                    return;
                }

                animationTimer.Stop();
                isPacmanEating = false;
                ShowSearchResult();
                EndSearchAnimation();
                return;
            }

            if (animationOutput != null &&
                (animationOutput.path == null || animationOutput.path.Count == 0))
            {
                ClearFrontierHighlights();
            }

            animationTimer.Stop();
            ShowSearchResult();
            EndSearchAnimation();
        }

        private void AdvancePacmanMovement()
        {
            if (!isPacmanMoving) return;

            if (pacman.pathIdx < pacmanPath.Count - 1)
            {
                int[] currentCoordinate = pacmanPath[pacman.pathIdx];
                pacmanMovementTickIndex++;
                int nextPathIndex = pacmanMovementTickIndex *
                    pacmanMovementEdgeCount / pacmanMovementTickTarget;
                if (nextPathIndex <= pacman.pathIdx)
                {
                    nextPathIndex = pacman.pathIdx + 1;
                }
                if (nextPathIndex >= pacmanPath.Count)
                {
                    nextPathIndex = pacmanPath.Count - 1;
                }

                for (int pathIndex = pacman.pathIdx + 1;
                    pathIndex <= nextPathIndex;
                    pathIndex++)
                {
                    pacman.dir = GetPacmanDirection(
                        pacmanPath[pathIndex - 1],
                        pacmanPath[pathIndex]);
                }

                pacman.pathIdx = nextPathIndex;
                int[] nextCoordinate = pacmanPath[pacman.pathIdx];
                if (pacman.pathIdx == pacmanPath.Count - 1)
                {
                    StartPacmanEating();
                }
                else
                {
                    pacman.currIdx = 0;
                }
                InvalidateCell(Tiles[currentCoordinate[0], currentCoordinate[1]]);
                InvalidateCell(Tiles[nextCoordinate[0], nextCoordinate[1]]);
                return;
            }

            StartPacmanEating();
        }

        private void ClearFrontierHighlights()
        {
            for (int frontierIndex = 0; frontierIndex < animationFrontier.Count; frontierIndex++)
            {
                int[] coordinate = animationFrontier[frontierIndex];
                if (IsValidCoordinate(coordinate))
                {
                    Grid cell = Tiles[coordinate[0], coordinate[1]];
                    if (cell.searchType == "frontier")
                    {
                        cell.searchType = "";
                        InvalidateCell(cell);
                    }
                }
            }

            animationFrontier.Clear();
        }

        private bool StartPacmanMovement()
        {
            if (animationOutput == null || animationOutput.path == null ||
                animationOutput.path.Count == 0 || pacman.animation.Count == 0)
            {
                return false;
            }

            pacmanPath.Clear();
            for (int pathIndex = 0; pathIndex < animationOutput.path.Count; pathIndex++)
            {
                int[] coordinate = animationOutput.path[pathIndex];
                if (!IsValidCoordinate(coordinate))
                {
                    pacmanPath.Clear();
                    return false;
                }

                pacmanPath.Add(coordinate);
            }

            if (pacmanPath.Count == 0)
            {
                return false;
            }

            pacman.pathIdx = 0;
            pacman.currIdx = 0;
            if (pacmanPath.Count > 1)
            {
                pacman.dir = GetPacmanDirection(pacmanPath[0], pacmanPath[1]);
            }
            pacmanGoal = animationOutput.goal_reached;
            showPacmanAnimation = true;
            showGoalCherry = IsValidCoordinate(pacmanGoal);
            isPacmanMoving = true;
            ConfigurePacmanAnimationSpeed();
            Invalidate();
            return true;
        }

        private void ConfigurePacmanAnimationSpeed()
        {
            int minimumTimerInterval = 15;
            int maximumAnimationDuration = 10000;
            int eatingTicks = pacman.animation.Count + 1;

            pacmanMovementEdgeCount = pacmanPath.Count - 1;
            pacmanMovementTickIndex = 0;
            pacmanMovementTickTarget = pacmanMovementEdgeCount;

            int totalAnimationTicks = pacmanMovementEdgeCount + eatingTicks;
            int interval = maximumAnimationDuration / totalAnimationTicks;
            if (interval > pacmanAnimationInterval)
            {
                interval = pacmanAnimationInterval;
            }

            if (interval < minimumTimerInterval)
            {
                interval = minimumTimerInterval;
                int maximumTimerTicks = maximumAnimationDuration / interval;
                int movementTickBudget = maximumTimerTicks - eatingTicks;
                if (movementTickBudget < 1)
                {
                    movementTickBudget = 1;
                }
                if (movementTickBudget < pacmanMovementTickTarget)
                {
                    pacmanMovementTickTarget = movementTickBudget;
                }
            }

            pacmanCurrentInterval = interval;
            animationTimer.Interval = pacmanCurrentInterval;
        }

        private void StartPacmanEating()
        {
            isPacmanMoving = false;
            isPacmanEating = true;
            showGoalCherry = false;
            pacman.currIdx = 0;
            int[] coordinate = pacmanPath[pacman.pathIdx];
            InvalidateCell(Tiles[coordinate[0], coordinate[1]]);
        }

        private char GetPacmanDirection(int[] currentCoordinate, int[] nextCoordinate)
        {
            if (nextCoordinate[1] > currentCoordinate[1]) return 'r';
            if (nextCoordinate[1] < currentCoordinate[1]) return 'l';
            if (nextCoordinate[0] < currentCoordinate[0]) return 'u';
            return 'd';
        }

        private void InvalidateCell(Grid cell)
        {
            Invalidate(new Rectangle(cell.x, cell.y, cell.width + 1, cell.height + 1));
        }

        private bool IsValidCoordinate(int[]? coordinate)
        {
            if (coordinate == null || coordinate.Length != 2 ||
                coordinate[0] < 0 || coordinate[0] >= N ||
                coordinate[1] < 0 || coordinate[1] >= N)
            {
                return false;
            }

            return true;
        }

        private void ShowSearchResult()
        {
            if (animationOutput == null) return;

            if (animationOutput.path == null || animationOutput.path.Count == 0)
            {
                MessageBox.Show("No path found.");
                return;
            }

            string goal = "None";
            if (animationOutput.goal_reached != null && animationOutput.goal_reached.Length == 2)
            {
                goal = FormatGoalName(animationOutput.goal_reached);
            }

            StringBuilder path = new StringBuilder();
            for (int pathIndex = 0; pathIndex < animationOutput.path.Count; pathIndex++)
            {
                if (path.Length > 0)
                {
                    path.AppendLine();
                }

                path.Append(pathIndex + 1).Append(". ");
                if (pathIndex == 0 && pathIndex == animationOutput.path.Count - 1)
                {
                    path.Append("Start / goal: ");
                }
                else if (pathIndex == 0)
                {
                    path.Append("Start: ");
                }
                else if (pathIndex == animationOutput.path.Count - 1)
                {
                    path.Append("Goal: ");
                }
                path.Append(FormatCoordinate(animationOutput.path[pathIndex]));
            }

            string pathCost = "N/A";
            if (animationOutput.path_cost.HasValue)
            {
                pathCost = animationOutput.path_cost.Value.ToString("0.##");
            }

            SearchResultsForm resultsForm = new SearchResultsForm(
                animationAlgorithm + " Search",
                goal,
                path.ToString(),
                pathCost,
                CountExpandedSearchNodes().ToString(),
                (animationOutput.time * 1000).ToString("0.##") + " ms");
            resultsForm.ShowDialog(this);
        }

        private int CountExpandedSearchNodes()
        {
            bool[,] countedCells = new bool[N, N];
            int count = 0;

            if (animationOutput == null || animationOutput.steps == null)
            {
                return count;
            }

            for (int stepIndex = 0; stepIndex < animationOutput.steps.Count; stepIndex++)
            {
                searchStep step = animationOutput.steps[stepIndex];
                if (!IsValidCoordinate(step.explored))
                {
                    continue;
                }

                int row = step.explored[0];
                int column = step.explored[1];
                if (!countedCells[row, column])
                {
                    countedCells[row, column] = true;
                    count++;
                }
            }

            return count;
        }

        private void EndSearchAnimation()
        {
            animationTimer.Stop();
            animationOutput = null;
            isAnimating = false;
            isPacmanMoving = false;
            isPacmanEating = false;
            SetSearchControlsEnabled(true);
        }

        private void ClearSearchStates()
        {
            if (Tiles == null) return;
            pacmanPath.Clear();
            pacmanGoal = null;
            isPacmanMoving = false;
            isPacmanEating = false;
            showPacmanAnimation = false;
            showGoalCherry = false;
            animationFrontier.Clear();

            for (int row = 0; row < N; row++)
            {
                for (int column = 0; column < N; column++)
                {
                    Tiles[row, column].searchType = "";
                    Tiles[row, column].isCurrentPopped = false;
                }
            }
            currentPoppedCell = null;
        }

        private void SetSearchControlsEnabled(bool enabled)
        {
            button1.Enabled = enabled;
            button2.Enabled = enabled;
            button3.Enabled = enabled && undoHistory.Count > 0;
            button4.Enabled = enabled && redoHistory.Count > 0;
            button5.Enabled = enabled;
            saveGridButton.Enabled = enabled;
            loadGridButton.Enabled = enabled;
            textBox1.Enabled = enabled;
            comboBox1.Enabled = enabled;
            radioButton1.Enabled = enabled;
            radioButton2.Enabled = enabled;
            radioButton3.Enabled = enabled;
            radioButton4.Enabled = enabled;
            radioButton5.Enabled = enabled;
            radioButton6.Enabled = enabled;
        }

        private string FormatCoordinate(int[] coordinate)
        {
            return "(" + coordinate[0] + ", " + coordinate[1] + ")";
        }

        private string FormatGoalName(int[] coordinate)
        {
            int goalIndex = 1;
            for (int row = 0; row < N; row++)
            {
                for (int column = 0; column < N; column++)
                {
                    if (Tiles[row, column].type == "Goal")
                    {
                        if (row == coordinate[0] && column == coordinate[1])
                        {
                            return "G" + goalIndex;
                        }

                        goalIndex++;
                    }
                }
            }

            return "None";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            RedoCellChange();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UndoCellChange();
        }

        private void sendJson(algorithmData data, string filename = "data.json")
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true,
                IncludeFields = true
            };
            string jsonString = JsonSerializer.Serialize(data, options);

            string filePath = Path.Combine(GetDataFolder(), filename);
            File.WriteAllText(filePath, jsonString);
        }

        private async Task RunPythonScript(string scriptRelativePath)
        {
            string projectRoot = Directory.GetParent(GetDataFolder())!.FullName;
            string scriptPath = Path.Combine(projectRoot, scriptRelativePath);

            string scriptFolder = Path.GetDirectoryName(scriptPath)!;

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "python",
                Arguments = $"\"{scriptPath}\"",
                WorkingDirectory = scriptFolder,
                UseShellExecute = false,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using Process process = new Process { StartInfo = startInfo };
            process.Start();
            pythonProcess = process;
            try
            {
                string errors = await process.StandardError.ReadToEndAsync();
                await process.WaitForExitAsync();
                if (isClosing) return;

                if (process.ExitCode != 0)
                {
                    throw new InvalidOperationException("Python error: " + errors);
                }
            }
            finally
            {
                if (ReferenceEquals(pythonProcess, process))
                {
                    pythonProcess = null;
                }
            }
        }


        private algorithmOutput readJson(string filename = "output.json")
        {
            string filePath = Path.Combine(GetDataFolder(), filename);

            if (!File.Exists(filePath))
                throw new FileNotFoundException("Python did not create an output file.", filePath);

            string jsonString = File.ReadAllText(filePath);
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                IncludeFields = true
            };
            algorithmOutput output = JsonSerializer.Deserialize<algorithmOutput>(jsonString, options);
            if (output == null)
                throw new JsonException("Python returned an empty output object.");

            return output;
        }

        private async void button5_Click(object sender, EventArgs e)
        {
            if (isAnimating) return;
            button5.Enabled = false;
            button1.Enabled = false;
            try
            {
                await RandomizeGridAsync();
            }
            finally
            {
                if (!isClosing && !IsDisposed)
                {
                    button5.Enabled = true;
                    button1.Enabled = true;
                }
            }
        }

        private void saveGridButton_Click(object sender, EventArgs e)
        {
            if (isAnimating) return;

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "Save Maze Grid";
            dialog.Filter = "Maze grid (*.maze.json)|*.maze.json|JSON files (*.json)|*.json";
            dialog.DefaultExt = "maze.json";
            dialog.AddExtension = true;
            dialog.FileName = "maze.maze.json";
            DialogResult result = dialog.ShowDialog(this);
            string fileName = dialog.FileName;
            dialog.Dispose();

            if (result != DialogResult.OK) return;

            GridSaveData savedGrid = new GridSaveData();
            savedGrid.N = N;
            savedGrid.CellTypes = new string[N][];
            for (int row = 0; row < N; row++)
            {
                savedGrid.CellTypes[row] = new string[N];
                for (int column = 0; column < N; column++)
                {
                    savedGrid.CellTypes[row][column] = Tiles[row, column].type;
                }
            }

            try
            {
                string json = JsonSerializer.Serialize(savedGrid, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(fileName, json);
                MessageBox.Show(this, "Grid saved successfully.", "Save Grid",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show(this, "Could not save the grid: " + ex.Message, "Save Grid",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, "Could not save the grid: " + ex.Message, "Save Grid",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loadGridButton_Click(object sender, EventArgs e)
        {
            if (isAnimating) return;

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Load Maze Grid";
            dialog.Filter = "Maze grid (*.maze.json)|*.maze.json|JSON files (*.json)|*.json";
            dialog.CheckFileExists = true;
            DialogResult result = dialog.ShowDialog(this);
            string fileName = dialog.FileName;
            dialog.Dispose();

            if (result != DialogResult.OK) return;

            GridSaveData? savedGrid;
            try
            {
                string json = File.ReadAllText(fileName);
                savedGrid = JsonSerializer.Deserialize<GridSaveData>(json);
            }
            catch (JsonException ex)
            {
                MessageBox.Show(this, "The selected file is not a valid grid file: " + ex.Message,
                    "Load Grid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (IOException ex)
            {
                MessageBox.Show(this, "Could not load the grid: " + ex.Message, "Load Grid",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, "Could not load the grid: " + ex.Message, "Load Grid",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (savedGrid == null || !IsValidSavedGrid(savedGrid))
            {
                MessageBox.Show(this,
                    "The grid file must contain an N between 5 and 30, an N by N cell array, and only supported cell types.",
                    "Load Grid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ClearSearchStates();
            N = savedGrid.N;
            textBox1.Text = N.ToString();
            createGrid();

            for (int row = 0; row < N; row++)
            {
                for (int column = 0; column < N; column++)
                {
                    Tiles[row, column].type = savedGrid.CellTypes[row][column];
                }
            }

            undoHistory.Clear();
            redoHistory.Clear();
            UpdateHistoryButtons();
            Invalidate();
        }

        private bool IsValidSavedGrid(GridSaveData savedGrid)
        {
            if (savedGrid.N < 5 || savedGrid.N > 30) return false;
            if (savedGrid.CellTypes == null || savedGrid.CellTypes.Length != savedGrid.N) return false;

            for (int row = 0; row < savedGrid.N; row++)
            {
                if (savedGrid.CellTypes[row] == null ||
                    savedGrid.CellTypes[row].Length != savedGrid.N) return false;

                for (int column = 0; column < savedGrid.N; column++)
                {
                    string cellType = savedGrid.CellTypes[row][column];
                    if (!IsValidCellType(cellType)) return false;
                }
            }

            return true;
        }

        private bool IsValidCellType(string? type)
        {
            if (type == "Blank") return true;
            if (type == "Start") return true;
            if (type == "Goal") return true;
            if (type == "Wall") return true;
            if (type == "Mud") return true;
            if (type == "Water") return true;
            return false;
        }

        private async Task RandomizeGridAsync()
        {
            if (Tiles == null || N <= 1) return;

            ClearSearchStates();
            Invalidate();

            Random random = new Random();
            string[,] randomizedTypes;
            bool[] goalIndices;
            int startIndex;
            bool foundPath;

            while (true)
            {
                startIndex = random.Next(N * N);
                goalIndices = new bool[N * N];
                bool hasMultipleGoals = false;
                int goalCount;
                if (random.Next(1, 3) == 1)
                {
                    hasMultipleGoals = false;
                    goalCount = 1;
                }
                else
                {
                    goalCount = random.Next(1, (N / 2) + 1);
                }
                int assignedGoals = 0;
                while (assignedGoals < goalCount)
                {
                    int goalIndex = random.Next(N * N);
                    if (goalIndex == startIndex || goalIndices[goalIndex]) continue;
                    goalIndices[goalIndex] = true;
                    assignedGoals++;
                }

                randomizedTypes = new string[N, N];
                for (int row = 0; row < N; row++)
                {
                    for (int column = 0; column < N; column++)
                    {
                        int index = row * N + column;
                        if (index == startIndex)
                        {
                            randomizedTypes[row, column] = "Start";
                        }
                        else if (goalIndices[index])
                        {
                            randomizedTypes[row, column] = "Goal";
                        }
                        else
                        {
                            int value = random.Next(100);
                            if (value < 60) randomizedTypes[row, column] = "Blank";
                            else if (value < 85) randomizedTypes[row, column] = "Wall";
                            else if (value < 93) randomizedTypes[row, column] = "Mud";
                            else randomizedTypes[row, column] = "Water";
                        }
                    }
                }

                algorithmData validationInput = new algorithmData();
                validationInput.algorithm = "BFS";
                validationInput.n = N;
                validationInput.start = new int[] { startIndex / N, startIndex % N };

                for (int row = 0; row < N; row++)
                {
                    for (int column = 0; column < N; column++)
                    {
                        int index = row * N + column;
                        if (goalIndices[index])
                        {
                            validationInput.goals.Add(new int[] { row, column });
                        }
                        else if (randomizedTypes[row, column] == "Wall")
                        {
                            validationInput.walls.Add(new int[] { row, column });
                        }
                        else if (randomizedTypes[row, column] == "Mud")
                        {
                            validationInput.costs.Add(new int[] { row, column, 5 });
                        }
                        else if (randomizedTypes[row, column] == "Water")
                        {
                            validationInput.costs.Add(new int[] { row, column, 3 });
                        }
                    }
                }

                sendJson(validationInput);
                await RunPythonScript(Path.Combine("Algorithms", "search_algorithms.py"));
                if (isClosing) return;

                algorithmOutput validationOutput = readJson();
                if (validationOutput.error != "")
                {
                    MessageBox.Show(validationOutput.error);
                    return;
                }

                foundPath = validationOutput.goal_reached != null &&
                    validationOutput.goal_reached.Length == 2;
                if (foundPath) break;
            }

            for (int row = 0; row < N; row++)
            {
                for (int column = 0; column < N; column++)
                {
                    Tiles[row, column].searchType = "";
                    ChangeCellType(Tiles[row, column], randomizedTypes[row, column]);
                }
            }

            Invalidate();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    public class algorithmData
    {
        public string algorithm = "";
        public int[] start = new int[2];
        public List<int[]> goals = new List<int[]>();
        public List<int[]> walls = new List<int[]>();
        public List<int[]> costs = new List<int[]>();
        public int n;
    }

    public class algorithmOutput
    {
        public List<int[]> explored = new List<int[]>();
        public List<searchStep> steps = new List<searchStep>();
        public List<int[]> path = new List<int[]>();
        public int[] goal_reached = new int[0];
        public float? path_cost;
        public int expanded;
        public float time;
        public string error = "";
    }

    public class searchStep
    {
        public int[] explored = new int[2];
        public List<int[]> frontier = new List<int[]>();
    }

}
