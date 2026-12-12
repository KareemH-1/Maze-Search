using System.Drawing;
using System.Windows.Forms;

namespace Maze_Search
{
    public class SearchResultsForm : Form
    {
        private Color backgroundColor = Color.FromArgb(20, 33, 58);
        private Color cardColor = Color.FromArgb(28, 45, 78);

        public SearchResultsForm(
            string algorithm,
            string goal,
            string path,
            string pathCost,
            string exploredNodes,
            string timeTaken)
        {
            Text = "Search results";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(900, 420);
            BackColor = backgroundColor;
            Font = new Font("Arial", 10f);

            BuildLayout(algorithm, goal, path, pathCost, exploredNodes, timeTaken);
        }

        private void BuildLayout(
            string algorithm,
            string goal,
            string path,
            string pathCost,
            string exploredNodes,
            string timeTaken)
        {
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(12);
            layout.ColumnCount = 5;
            layout.RowCount = 4;
            layout.BackColor = backgroundColor;

            for (int column = 0; column < 5; column++)
            {
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            }

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82f));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));

            Label title = new Label();
            title.Text = "Search results";
            title.Dock = DockStyle.Fill;
            title.ForeColor = Color.White;
            title.Font = new Font("Arial", 16f, FontStyle.Bold);
            title.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(title, 0, 0);
            layout.SetColumnSpan(title, 5);

            layout.Controls.Add(CreateResultCard("Algorithm used", algorithm), 0, 1);
            layout.Controls.Add(CreateResultCard("Goal reached", goal), 1, 1);
            layout.Controls.Add(CreateResultCard("Path cost", pathCost), 2, 1);
            layout.Controls.Add(CreateResultCard("Explored nodes", exploredNodes), 3, 1);
            layout.Controls.Add(CreateResultCard("Time taken", timeTaken), 4, 1);

            Panel pathCard = new Panel();
            pathCard.Dock = DockStyle.Fill;
            pathCard.Margin = new Padding(4);
            pathCard.Padding = new Padding(10, 6, 10, 6);
            pathCard.BackColor = cardColor;

            Label pathTitle = new Label();
            pathTitle.Text = "Path (in order)";
            pathTitle.Dock = DockStyle.Top;
            pathTitle.Height = 24;
            pathTitle.ForeColor = Color.FromArgb(180, 200, 230);

            System.Windows.Forms.TextBox pathValue = new System.Windows.Forms.TextBox();
            pathValue.Multiline = true;
            pathValue.ReadOnly = true;
            pathValue.ScrollBars = ScrollBars.Vertical;
            pathValue.Dock = DockStyle.Fill;
            pathValue.BorderStyle = BorderStyle.None;
            pathValue.BackColor = cardColor;
            pathValue.ForeColor = Color.White;
            pathValue.Text = path;

            pathCard.Controls.Add(pathValue);
            pathCard.Controls.Add(pathTitle);
            layout.Controls.Add(pathCard, 0, 2);
            layout.SetColumnSpan(pathCard, 5);

            Button closeButton = new Button();
            closeButton.Text = "Close";
            closeButton.AutoSize = true;
            closeButton.Anchor = AnchorStyles.Right;
            closeButton.Margin = new Padding(4, 6, 4, 4);
            closeButton.ForeColor = Color.FromArgb(200, 0, 0);
            closeButton.Click += (sender, e) => Close();
            layout.Controls.Add(closeButton, 4, 3);

            Controls.Add(layout);
            AcceptButton = closeButton;
            CancelButton = closeButton;
        }

        private Panel CreateResultCard(string title, string value)
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(4);
            card.Padding = new Padding(10, 6, 10, 4);
            card.BackColor = cardColor;

            Label caption = new Label();
            caption.Text = title;
            caption.Dock = DockStyle.Top;
            caption.Height = 24;
            caption.ForeColor = Color.FromArgb(180, 200, 230);

            Label result = new Label();
            result.Text = value;
            result.Dock = DockStyle.Fill;
            result.ForeColor = Color.White;
            result.Font = new Font("Arial", 12f, FontStyle.Bold);
            result.TextAlign = ContentAlignment.MiddleLeft;
            result.AutoEllipsis = true;

            card.Controls.Add(result);
            card.Controls.Add(caption);
            return card;
        }
    }
}
