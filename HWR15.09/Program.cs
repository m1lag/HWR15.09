using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TextAnalyzerApp
{
    public partial class MainForm : Form
    {
        private CancellationTokenSource cancellationTokenSource;

        private Button btnStart;
        private Button btnCancel;
        private TextBox txtInput;
        private TextBox txtReport;
        private CheckBox chkSaveToFile;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.btnStart = new Button();
            this.btnCancel = new Button();
            this.txtInput = new TextBox();
            this.txtReport = new TextBox();
            this.chkSaveToFile = new CheckBox();

            this.btnStart.Text = "Start";
            this.btnStart.Location = new Point(10, 10);
            this.btnStart.Size = new Size(100, 30);
            this.btnStart.Click += new EventHandler(btnStart_Click);

            this.btnCancel.Text = "Cancel";
            this.btnCancel.Location = new Point(120, 10);
            this.btnCancel.Size = new Size(100, 30);
            this.btnCancel.Click += new EventHandler(btnCancel_Click);
            this.btnCancel.Enabled = false;

            this.txtInput.Multiline = true;
            this.txtInput.Location = new Point(10, 50);
            this.txtInput.Size = new Size(360, 100);

            this.chkSaveToFile.Text = "Save to file";
            this.chkSaveToFile.Location = new Point(10, 160);
            this.chkSaveToFile.Size = new Size(150, 20);

            this.txtReport.Multiline = true;
            this.txtReport.Location = new Point(10, 190);
            this.txtReport.Size = new Size(360, 120);
            this.txtReport.ReadOnly = true;

            this.Text = "Text Analyzer";
            this.Size = new Size(400, 370);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.chkSaveToFile);
            this.Controls.Add(this.txtReport);
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = false;
            btnCancel.Enabled = true;
            cancellationTokenSource = new CancellationTokenSource();
            string inputText = txtInput.Text;

            try
            {
                string report = await Task.Run(() => AnalyzeText(inputText, cancellationTokenSource.Token));

                if (chkSaveToFile.Checked)
                {
                    System.IO.File.WriteAllText("TextReport.txt", report);
                    MessageBox.Show("Report saved to TextReport.txt");
                }
                else
                {
                    txtReport.Text = report;
                }
            }
            catch (OperationCanceledException)
            {
                txtReport.Text = "Analysis was cancelled.";
            }
            finally
            {
                btnStart.Enabled = true;
                btnCancel.Enabled = false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            cancellationTokenSource?.Cancel();
        }

        private string AnalyzeText(string text, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            int sentenceCount = text.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries).Length;
            token.ThrowIfCancellationRequested();

            int charCount = text.Length;
            token.ThrowIfCancellationRequested();

            int wordCount = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
            token.ThrowIfCancellationRequested();

            int questionCount = text.Split('?').Length - 1;
            token.ThrowIfCancellationRequested();

            int exclamationCount = text.Split('!').Length - 1;

            return $"Analysis Report:\n" +
                   $"- Sentences: {sentenceCount}\n" +
                   $"- Characters: {charCount}\n" +
                   $"- Words: {wordCount}\n" +
                   $"- Questions: {questionCount}\n" +
                   $"- Exclamations: {exclamationCount}";
        }
    }
}