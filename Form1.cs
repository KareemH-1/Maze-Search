using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace Maze_Search
{   
        
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        void playExploreSound()
        {
            SoundPlayer explorePlayer = new SoundPlayer(GetDataFolder("assets") + "\\Visited_pop.wav");
            explorePlayer.Play();
        }
        void playPathSound()
        {
            SoundPlayer pathSound = new SoundPlayer(GetDataFolder("assets") + "\\Path_highlight.wav");
            pathSound.Play();
        }
        void playReachedSound()
        {
            SoundPlayer ReachedSound = new SoundPlayer(GetDataFolder("assets") + "\\Path_Reached.wav");
            ReachedSound.Play();
        }
        private void Form1_Load(object? sender, EventArgs e)
        {
            label1.Visible = false;

        }
        
        private string GetDataFolder(string name ="data")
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

        private void sendJson(algorithmData data, string filename = "data.json")
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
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

            string errors = await process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                throw new Exception($"Python error: {errors}");
            }
        }


        private algorithmOutput readJson(string filename = "output.json")
        {
            string filePath = Path.Combine(GetDataFolder(), filename);

            if (!File.Exists(filePath))
                return null;

            string jsonString = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<algorithmOutput>(jsonString);
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            playExploreSound();
            if (textBox1.Text.Length > 0)
            {
                textBox1.BackColor = Color.White;
                button1.Enabled = false;

                try
                {
                    algorithmData data = new algorithmData { name = textBox1.Text };
                    sendJson(data);

                    await RunPythonScript(@"algorithms\search_algorithms.py");

                    algorithmOutput? result = readJson("output.json");
                    if (result != null)
                    {
                        label1.Text = result.output;
                        label1.Visible = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    button1.Enabled = true;
                }
            }
            else
            {
                textBox1.BackColor = Color.Red;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.BackColor = Color.White;
        }
    }

    public class algorithmData
    {
        public string name { get; set; } = string.Empty;
    }

    public class algorithmOutput
    {
        public string output { get; set; } = string.Empty;
    }
}
