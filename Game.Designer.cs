namespace Maze_Search
{
    partial class Game
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Game));
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton4 = new RadioButton();
            radioButton5 = new RadioButton();
            radioButton6 = new RadioButton();
            comboBox1 = new ComboBox();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            trackBar1 = new TrackBar();
            label5 = new Label();
            label6 = new Label();
            button5 = new Button();
            saveGridButton = new Button();
            loadGridButton = new Button();
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(41, 282);
            label1.Name = "label1";
            label1.Size = new Size(161, 20);
            label1.TabIndex = 0;
            label1.Text = "Number Of Cells (NxN)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(46, 37);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 1;
            label2.Text = "Blocks";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(41, 317);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.ForeColor = SystemColors.ButtonHighlight;
            radioButton1.Location = new Point(41, 65);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(70, 24);
            radioButton1.TabIndex = 3;
            radioButton1.TabStop = true;
            radioButton1.Text = "Eraser";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.ForeColor = SystemColors.ButtonHighlight;
            radioButton2.Location = new Point(41, 95);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(61, 24);
            radioButton2.TabIndex = 4;
            radioButton2.TabStop = true;
            radioButton2.Text = "Start";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.ForeColor = SystemColors.ButtonHighlight;
            radioButton3.Location = new Point(41, 125);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(61, 24);
            radioButton3.TabIndex = 5;
            radioButton3.TabStop = true;
            radioButton3.Text = "Goal";
            radioButton3.UseVisualStyleBackColor = true;
            radioButton3.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.ForeColor = SystemColors.ButtonHighlight;
            radioButton4.Location = new Point(41, 155);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(88, 24);
            radioButton4.TabIndex = 6;
            radioButton4.TabStop = true;
            radioButton4.Text = "Obstacle";
            radioButton4.UseVisualStyleBackColor = true;
            radioButton4.CheckedChanged += radioButton4_CheckedChanged;
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.ForeColor = SystemColors.ButtonHighlight;
            radioButton5.Location = new Point(41, 185);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(123, 24);
            radioButton5.TabIndex = 7;
            radioButton5.TabStop = true;
            radioButton5.Text = "Mud (+5 cost)";
            radioButton5.UseVisualStyleBackColor = true;
            radioButton5.CheckedChanged += radioButton5_CheckedChanged;
            // 
            // radioButton6
            // 
            radioButton6.AutoSize = true;
            radioButton6.ForeColor = SystemColors.ButtonHighlight;
            radioButton6.Location = new Point(41, 216);
            radioButton6.Name = "radioButton6";
            radioButton6.Size = new Size(132, 24);
            radioButton6.TabIndex = 8;
            radioButton6.TabStop = true;
            radioButton6.Text = "Water (+3 cost)";
            radioButton6.UseVisualStyleBackColor = true;
            radioButton6.CheckedChanged += radioButton6_CheckedChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(41, 380);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 9;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(41, 357);
            label3.Name = "label3";
            label3.Size = new Size(82, 20);
            label3.TabIndex = 10;
            label3.Text = "Algorithms";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(166, 65);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 99);
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(166, 65);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 12;
            // 
            // button1
            // 
            button1.BackColor = Color.Green;
            button1.Location = new Point(42, 765);
            button1.Name = "button1";
            button1.Size = new Size(249, 46);
            button1.TabIndex = 13;
            button1.Text = "Run";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Location = new Point(197, 584);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 14;
            button2.Text = "Clear";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(42, 535);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 15;
            button3.Text = "Undo";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(197, 535);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 16;
            button4.Text = "Redo";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // trackBar1
            // 
            trackBar1.LargeChange = 50;
            trackBar1.Location = new Point(42, 443);
            trackBar1.Maximum = 300;
            trackBar1.Minimum = 50;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(249, 56);
            trackBar1.SmallChange = 10;
            trackBar1.TabIndex = 17;
            trackBar1.TickFrequency = 50;
            trackBar1.Value = 100;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(42, 420);
            label5.Name = "label5";
            label5.Size = new Size(126, 20);
            label5.TabIndex = 10;
            label5.Text = "Speed Delay (ms)";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(50, 479);
            label6.Name = "label6";
            label6.Size = new Size(52, 20);
            label6.TabIndex = 18;
            label6.Text = "100ms";
            label6.Click += label6_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Yellow;
            button5.ForeColor = SystemColors.ActiveCaptionText;
            button5.Location = new Point(43, 584);
            button5.Name = "button5";
            button5.Size = new Size(93, 29);
            button5.TabIndex = 19;
            button5.Text = "Randomize";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // saveGridButton
            // 
            saveGridButton.Location = new Point(43, 624);
            saveGridButton.Name = "saveGridButton";
            saveGridButton.Size = new Size(110, 29);
            saveGridButton.TabIndex = 20;
            saveGridButton.Text = "Save Grid";
            saveGridButton.UseVisualStyleBackColor = true;
            saveGridButton.Click += saveGridButton_Click;
            // 
            // loadGridButton
            // 
            loadGridButton.Location = new Point(181, 624);
            loadGridButton.Name = "loadGridButton";
            loadGridButton.Size = new Size(110, 29);
            loadGridButton.TabIndex = 21;
            loadGridButton.Text = "Load Grid";
            loadGridButton.UseVisualStyleBackColor = true;
            loadGridButton.Click += loadGridButton_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(dataGridView1);
            panel1.Location = new Point(12, 806);
            panel1.Name = "panel1";
            panel1.Size = new Size(1558, 237);
            panel1.TabIndex = 20;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1558, 237);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel2
            // 
            panel2.Controls.Add(label2);
            panel2.Controls.Add(radioButton1);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(saveGridButton);
            panel2.Controls.Add(loadGridButton);
            panel2.Controls.Add(radioButton2);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(radioButton3);
            panel2.Controls.Add(trackBar1);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(radioButton4);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(radioButton5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(radioButton6);
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(1590, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(322, 1031);
            panel2.TabIndex = 21;
            // 
            // Game
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1055);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Game";
            Text = "Game";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private RadioButton radioButton5;
        private RadioButton radioButton6;
        private ComboBox comboBox1;
        private Label label3;
        private PictureBox pictureBox1;
        private Label label4;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private TrackBar trackBar1;
        private Label label5;
        private Label label6;
        private Button button5;
        private Button saveGridButton;
        private Button loadGridButton;
        private Panel panel1;
        private DataGridView dataGridView1;
        private Panel panel2;
    }
}