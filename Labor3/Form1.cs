using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Labor3
{
    public partial class Form1 : Form
    {
        private List<string> blockedWords = new List<string> { "facebook", "instagram", "netflix", "pornhub" };
        public Form1()
        {
            InitializeComponent();
            // Ez letiltja a JavaScript hibaüzeneteket
            webBrowser1.ScriptErrorsSuppressed = true;
            string logFilePath= "app_log.txt";
            TraceListener fileLog = new TextWriterTraceListener(logFilePath);
            Trace.Listeners.Add(fileLog);
            Trace.AutoFlush = true;

           UpdateKeywordsComboBox();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void Home_Click(object sender, EventArgs e)
        {
            webBrowser1.GoHome();
            await LogUrlAsync("GoHome to: " + webBrowser1.Url);
        }

        private async void GoForward_Click(object sender, EventArgs e)
        {
            webBrowser1.GoForward();
            await LogUrlAsync("GoForward to: " + webBrowser1.Url);
        }

        private async void GoBack_Click(object sender, EventArgs e)
        {
            webBrowser1.GoBack();
            await LogUrlAsync("GoBack to: " + webBrowser1.Url);
        }

        private async void Navigate_Click(object sender, EventArgs e)
        {
            webBrowser1.Navigate(toolStripTextBox1.Text);
            await LogUrlAsync("Navigate: " + toolStripTextBox1.Text);
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                webBrowser1.Navigate(toolStripTextBox1.Text);
            }
        }

        private void webBrowser1_Navigating(object sender, WebBrowserNavigatingEventArgs e)
        {

            string currentUrl = e.Url.ToString().ToLower();
              foreach (string blockedWord in blockedWords)
              {
                  if (currentUrl.Contains(blockedWord))
                  {
                      MessageBox.Show("Access to this website is blocked.");
                      e.Cancel = true;
                      return;
                  }
              }
        }

        private string SearchBlockedKeyWord(String url)
        {
            var query = from word in blockedWords
                        where url.Contains(word)
                        select word;

             return query.FirstOrDefault();
        }

        private Task<string> FindBlockedKeyWordAsync(string url)
        {
            return Task.Run(
                delegate {                  
                    return SearchBlockedKeyWord(url);
                });
        }

        private Task LogUrlAsync(string url)
        {
            return Task.Run(
                delegate {
                    string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    Trace.WriteLine($"{timestamp} - Attempted to navigate to: {url}");
                });
        }

        private void toolStripTextBoxNewKeyword_Click(object sender, EventArgs e)
        {
            string newKeyword = toolStripTextBoxNewKeyword.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(newKeyword))
            {
                MessageBox.Show("Kérem, adjon meg egy kulcsszót.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var query = from word in blockedWords
                        where word == newKeyword
                        select word;

            string foundDuplicate = query.FirstOrDefault();

            if (foundDuplicate != null)
            {
                MessageBox.Show($"The'{newKeyword}' keyword already in the list", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            blockedWords.Add(newKeyword);
            UpdateKeywordsComboBox();

            // 3. Visszajelzés
            toolStripTextBoxNewKeyword.Clear();
            MessageBox.Show($"The '{newKeyword}' succesfully added to the list ", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateKeywordsComboBox()
        {
            // Toroljuk a ComboBox regi elemeit
            toolStripComboBoxKeywords.Items.Clear();

            // Adjuk hozza a blockedWords lista elemeit
            foreach (string keyword in blockedWords)
            {
                toolStripComboBoxKeywords.Items.Add(keyword);
            }
        }

        private void toolStripButtonAddKeyWord_Click(object sender, EventArgs e)
        {

        }

        private void toolStripComboBoxKeywords_Click(object sender, EventArgs e)
        {

        }
    }
}
