namespace Labor3
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.Home = new System.Windows.Forms.ToolStripButton();
            this.GoForward = new System.Windows.Forms.ToolStripButton();
            this.GoBack = new System.Windows.Forms.ToolStripButton();
            this.Navigate = new System.Windows.Forms.ToolStripButton();
            this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripTextBoxNewKeyword = new System.Windows.Forms.ToolStripTextBox();
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.toolStripButtonAddKeyWord = new System.Windows.Forms.ToolStripButton();
            this.toolStripComboBoxKeywords = new System.Windows.Forms.ToolStripComboBox();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Home,
            this.GoForward,
            this.GoBack,
            this.Navigate,
            this.toolStripTextBox1,
            this.toolStripTextBoxNewKeyword,
            this.toolStripButtonAddKeyWord,
            this.toolStripComboBoxKeywords});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 25);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.toolStrip1_ItemClicked);
            // 
            // Home
            // 
            this.Home.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Home.Image = ((System.Drawing.Image)(resources.GetObject("Home.Image")));
            this.Home.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Home.Name = "Home";
            this.Home.Size = new System.Drawing.Size(23, 22);
            this.Home.Text = "toolStripButton1";
            this.Home.ToolTipText = "Home";
            this.Home.Click += new System.EventHandler(this.Home_Click);
            // 
            // GoForward
            // 
            this.GoForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.GoForward.Image = ((System.Drawing.Image)(resources.GetObject("GoForward.Image")));
            this.GoForward.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.GoForward.Name = "GoForward";
            this.GoForward.Size = new System.Drawing.Size(23, 22);
            this.GoForward.Text = "toolStripButton2";
            this.GoForward.ToolTipText = "Go forward";
            this.GoForward.Click += new System.EventHandler(this.GoForward_Click);
            // 
            // GoBack
            // 
            this.GoBack.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.GoBack.Image = ((System.Drawing.Image)(resources.GetObject("GoBack.Image")));
            this.GoBack.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.GoBack.Name = "GoBack";
            this.GoBack.Size = new System.Drawing.Size(23, 22);
            this.GoBack.Text = "toolStripButton3";
            this.GoBack.ToolTipText = "GoBack";
            this.GoBack.Click += new System.EventHandler(this.GoBack_Click);
            // 
            // Navigate
            // 
            this.Navigate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Navigate.Image = ((System.Drawing.Image)(resources.GetObject("Navigate.Image")));
            this.Navigate.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Navigate.Name = "Navigate";
            this.Navigate.Size = new System.Drawing.Size(23, 22);
            this.Navigate.Text = "toolStripButton4";
            this.Navigate.ToolTipText = "Navigate";
            this.Navigate.Click += new System.EventHandler(this.Navigate_Click);
            // 
            // toolStripTextBox1
            // 
            this.toolStripTextBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripTextBox1.Name = "toolStripTextBox1";
            this.toolStripTextBox1.Size = new System.Drawing.Size(100, 25);
            this.toolStripTextBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.toolStripTextBox1_KeyDown);
            this.toolStripTextBox1.Click += new System.EventHandler(this.toolStripTextBox1_Click);
            // 
            // toolStripTextBoxNewKeyword
            // 
            this.toolStripTextBoxNewKeyword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripTextBoxNewKeyword.Name = "toolStripTextBoxNewKeyword";
            this.toolStripTextBoxNewKeyword.Size = new System.Drawing.Size(100, 25);
            this.toolStripTextBoxNewKeyword.Click += new System.EventHandler(this.toolStripTextBoxNewKeyword_Click);
            // 
            // webBrowser1
            // 
            this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBrowser1.Location = new System.Drawing.Point(0, 25);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(800, 425);
            this.webBrowser1.TabIndex = 1;
            this.webBrowser1.Navigating += new System.Windows.Forms.WebBrowserNavigatingEventHandler(this.webBrowser1_Navigating);
            // 
            // toolStripButtonAddKeyWord
            // 
            this.toolStripButtonAddKeyWord.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonAddKeyWord.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonAddKeyWord.Image")));
            this.toolStripButtonAddKeyWord.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonAddKeyWord.Name = "toolStripButtonAddKeyWord";
            this.toolStripButtonAddKeyWord.Size = new System.Drawing.Size(23, 22);
            this.toolStripButtonAddKeyWord.Text = "toolStripButton1";
            this.toolStripButtonAddKeyWord.Click += new System.EventHandler(this.toolStripButtonAddKeyWord_Click);
            // 
            // toolStripComboBoxKeywords
            // 
            this.toolStripComboBoxKeywords.Name = "toolStripComboBoxKeywords";
            this.toolStripComboBoxKeywords.Size = new System.Drawing.Size(121, 25);
            this.toolStripComboBoxKeywords.Click += new System.EventHandler(this.toolStripComboBoxKeywords_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.webBrowser1);
            this.Controls.Add(this.toolStrip1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton Home;
        private System.Windows.Forms.ToolStripButton GoForward;
        private System.Windows.Forms.ToolStripButton GoBack;
        private System.Windows.Forms.ToolStripButton Navigate;
        private System.Windows.Forms.WebBrowser webBrowser1;
        private System.Windows.Forms.ToolStripTextBox toolStripTextBox1;
        private System.Windows.Forms.ToolStripTextBox toolStripTextBoxNewKeyword;
        private System.Windows.Forms.ToolStripButton toolStripButtonAddKeyWord;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBoxKeywords;
    }
}

