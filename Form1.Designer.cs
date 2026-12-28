namespace MyWord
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
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnHighlightColor = new System.Windows.Forms.Button();
            this.cmbChangeCase = new System.Windows.Forms.ComboBox();
            this.btnFont = new System.Windows.Forms.Button();
            this.btnUnderline = new System.Windows.Forms.Button();
            this.plAcolor = new System.Windows.Forms.Panel();
            this.btnAcolor = new System.Windows.Forms.Button();
            this.btnItalicTxt = new System.Windows.Forms.Button();
            this.btnBold = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnDecrease = new System.Windows.Forms.Button();
            this.btnIncrease = new System.Windows.Forms.Button();
            this.btnBullets = new System.Windows.Forms.Button();
            this.btnRight = new System.Windows.Forms.Button();
            this.btnCenter = new System.Windows.Forms.Button();
            this.btnAlignLeft = new System.Windows.Forms.Button();
            this.btnRedo = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lbWordCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbCharCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbLineCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.exiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pastToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.selectAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // richTextBox1
            // 
            this.richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox1.Location = new System.Drawing.Point(1, 167);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(1057, 487);
            this.richTextBox1.TabIndex = 1;
            this.richTextBox1.Text = "";
            this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox1.Controls.Add(this.btnHighlightColor);
            this.groupBox1.Controls.Add(this.cmbChangeCase);
            this.groupBox1.Controls.Add(this.btnFont);
            this.groupBox1.Controls.Add(this.btnUnderline);
            this.groupBox1.Controls.Add(this.plAcolor);
            this.groupBox1.Controls.Add(this.btnAcolor);
            this.groupBox1.Controls.Add(this.btnItalicTxt);
            this.groupBox1.Controls.Add(this.btnBold);
            this.groupBox1.Location = new System.Drawing.Point(1, 54);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(261, 117);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "        Font";
            // 
            // btnHighlightColor
            // 
            this.btnHighlightColor.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnHighlightColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHighlightColor.Image = global::MyWord.Properties.Resources.Highlight_Color;
            this.btnHighlightColor.Location = new System.Drawing.Point(139, 75);
            this.btnHighlightColor.Name = "btnHighlightColor";
            this.btnHighlightColor.Size = new System.Drawing.Size(35, 33);
            this.btnHighlightColor.TabIndex = 9;
            this.btnHighlightColor.UseVisualStyleBackColor = false;
            this.btnHighlightColor.Click += new System.EventHandler(this.btnHighlightColor_Click);
            // 
            // cmbChangeCase
            // 
            this.cmbChangeCase.DropDownWidth = 180;
            this.cmbChangeCase.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbChangeCase.FormattingEnabled = true;
            this.cmbChangeCase.Items.AddRange(new object[] {
            "Sentence case",
            "UPPERCASE",
            "lowercase",
            "Capitalize Each Word",
            "tOGGLE cASE"});
            this.cmbChangeCase.Location = new System.Drawing.Point(0, 32);
            this.cmbChangeCase.Name = "cmbChangeCase";
            this.cmbChangeCase.Size = new System.Drawing.Size(147, 37);
            this.cmbChangeCase.TabIndex = 5;
            this.cmbChangeCase.Text = "Aa";
            this.cmbChangeCase.SelectedIndexChanged += new System.EventHandler(this.cmbChangeCase_SelectedIndexChanged);
            // 
            // btnFont
            // 
            this.btnFont.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnFont.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFont.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFont.Location = new System.Drawing.Point(180, 75);
            this.btnFont.Name = "btnFont";
            this.btnFont.Size = new System.Drawing.Size(78, 33);
            this.btnFont.TabIndex = 8;
            this.btnFont.Text = "Font...";
            this.btnFont.UseVisualStyleBackColor = false;
            this.btnFont.Click += new System.EventHandler(this.btnFont_Click);
            // 
            // btnUnderline
            // 
            this.btnUnderline.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnUnderline.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnderline.Image = global::MyWord.Properties.Resources.Underline_txt;
            this.btnUnderline.Location = new System.Drawing.Point(98, 75);
            this.btnUnderline.Name = "btnUnderline";
            this.btnUnderline.Size = new System.Drawing.Size(35, 33);
            this.btnUnderline.TabIndex = 7;
            this.btnUnderline.UseVisualStyleBackColor = false;
            this.btnUnderline.Click += new System.EventHandler(this.btnUnderline_Click);
            // 
            // plAcolor
            // 
            this.plAcolor.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.plAcolor.Location = new System.Drawing.Point(70, 95);
            this.plAcolor.Name = "plAcolor";
            this.plAcolor.Size = new System.Drawing.Size(26, 10);
            this.plAcolor.TabIndex = 4;
            // 
            // btnAcolor
            // 
            this.btnAcolor.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAcolor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAcolor.Image = global::MyWord.Properties.Resources.AColor_txt16;
            this.btnAcolor.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAcolor.Location = new System.Drawing.Point(66, 75);
            this.btnAcolor.Name = "btnAcolor";
            this.btnAcolor.Size = new System.Drawing.Size(35, 33);
            this.btnAcolor.TabIndex = 6;
            this.btnAcolor.UseVisualStyleBackColor = false;
            this.btnAcolor.Click += new System.EventHandler(this.btnAcolor_Click);
            // 
            // btnItalicTxt
            // 
            this.btnItalicTxt.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnItalicTxt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnItalicTxt.Image = global::MyWord.Properties.Resources.Italic_txt16;
            this.btnItalicTxt.Location = new System.Drawing.Point(33, 75);
            this.btnItalicTxt.Name = "btnItalicTxt";
            this.btnItalicTxt.Size = new System.Drawing.Size(35, 33);
            this.btnItalicTxt.TabIndex = 5;
            this.btnItalicTxt.UseVisualStyleBackColor = false;
            this.btnItalicTxt.Click += new System.EventHandler(this.btnItalicTxt_Click);
            // 
            // btnBold
            // 
            this.btnBold.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnBold.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBold.Image = global::MyWord.Properties.Resources.bold_txt16;
            this.btnBold.Location = new System.Drawing.Point(2, 75);
            this.btnBold.Name = "btnBold";
            this.btnBold.Size = new System.Drawing.Size(35, 33);
            this.btnBold.TabIndex = 4;
            this.btnBold.UseVisualStyleBackColor = false;
            this.btnBold.Click += new System.EventHandler(this.btnBold_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox2.Controls.Add(this.btnDecrease);
            this.groupBox2.Controls.Add(this.btnIncrease);
            this.groupBox2.Controls.Add(this.btnBullets);
            this.groupBox2.Controls.Add(this.btnRight);
            this.groupBox2.Controls.Add(this.btnCenter);
            this.groupBox2.Controls.Add(this.btnAlignLeft);
            this.groupBox2.Controls.Add(this.btnRedo);
            this.groupBox2.Controls.Add(this.btnUndo);
            this.groupBox2.Location = new System.Drawing.Point(317, 54);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(245, 117);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Paragraph";
            // 
            // btnDecrease
            // 
            this.btnDecrease.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDecrease.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDecrease.Image = global::MyWord.Properties.Resources.Decrease1;
            this.btnDecrease.Location = new System.Drawing.Point(153, 36);
            this.btnDecrease.Name = "btnDecrease";
            this.btnDecrease.Size = new System.Drawing.Size(35, 33);
            this.btnDecrease.TabIndex = 26;
            this.btnDecrease.UseVisualStyleBackColor = false;
            this.btnDecrease.Click += new System.EventHandler(this.btnDecrease_Click);
            // 
            // btnIncrease
            // 
            this.btnIncrease.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnIncrease.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIncrease.Image = global::MyWord.Properties.Resources.Increase;
            this.btnIncrease.Location = new System.Drawing.Point(112, 36);
            this.btnIncrease.Name = "btnIncrease";
            this.btnIncrease.Size = new System.Drawing.Size(35, 33);
            this.btnIncrease.TabIndex = 25;
            this.btnIncrease.UseVisualStyleBackColor = false;
            this.btnIncrease.Click += new System.EventHandler(this.btnIncrease_Click);
            // 
            // btnBullets
            // 
            this.btnBullets.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnBullets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBullets.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBullets.Image = global::MyWord.Properties.Resources.Bullets;
            this.btnBullets.Location = new System.Drawing.Point(194, 36);
            this.btnBullets.Name = "btnBullets";
            this.btnBullets.Size = new System.Drawing.Size(35, 33);
            this.btnBullets.TabIndex = 24;
            this.btnBullets.UseVisualStyleBackColor = false;
            this.btnBullets.Click += new System.EventHandler(this.btnBullets_Click);
            // 
            // btnRight
            // 
            this.btnRight.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRight.Image = global::MyWord.Properties.Resources.right_alignment;
            this.btnRight.Location = new System.Drawing.Point(194, 75);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(35, 33);
            this.btnRight.TabIndex = 23;
            this.btnRight.UseVisualStyleBackColor = false;
            this.btnRight.Click += new System.EventHandler(this.btnRight_Click);
            // 
            // btnCenter
            // 
            this.btnCenter.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCenter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCenter.Image = global::MyWord.Properties.Resources.center;
            this.btnCenter.Location = new System.Drawing.Point(153, 75);
            this.btnCenter.Name = "btnCenter";
            this.btnCenter.Size = new System.Drawing.Size(35, 33);
            this.btnCenter.TabIndex = 22;
            this.btnCenter.UseVisualStyleBackColor = false;
            this.btnCenter.Click += new System.EventHandler(this.btnCenter_Click);
            // 
            // btnAlignLeft
            // 
            this.btnAlignLeft.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAlignLeft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlignLeft.Image = global::MyWord.Properties.Resources.align_left__1_;
            this.btnAlignLeft.Location = new System.Drawing.Point(112, 75);
            this.btnAlignLeft.Name = "btnAlignLeft";
            this.btnAlignLeft.Size = new System.Drawing.Size(35, 33);
            this.btnAlignLeft.TabIndex = 21;
            this.btnAlignLeft.UseVisualStyleBackColor = false;
            this.btnAlignLeft.Click += new System.EventHandler(this.btnAlignLeft_Click);
            // 
            // btnRedo
            // 
            this.btnRedo.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRedo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRedo.Image = global::MyWord.Properties.Resources.Redo;
            this.btnRedo.Location = new System.Drawing.Point(41, 75);
            this.btnRedo.Name = "btnRedo";
            this.btnRedo.Size = new System.Drawing.Size(35, 33);
            this.btnRedo.TabIndex = 20;
            this.btnRedo.UseVisualStyleBackColor = false;
            this.btnRedo.Click += new System.EventHandler(this.btnRedo_Click);
            // 
            // btnUndo
            // 
            this.btnUndo.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnUndo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUndo.Image = global::MyWord.Properties.Resources.Undo;
            this.btnUndo.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnUndo.Location = new System.Drawing.Point(9, 75);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(35, 33);
            this.btnUndo.TabIndex = 19;
            this.btnUndo.UseVisualStyleBackColor = false;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            // 
            // colorDialog1
            // 
            this.colorDialog1.HelpRequest += new System.EventHandler(this.btnHighlightColor_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lbWordCount,
            this.lbCharCount,
            this.lbLineCount});
            this.statusStrip1.Location = new System.Drawing.Point(0, 522);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1056, 39);
            this.statusStrip1.TabIndex = 10;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lbWordCount
            // 
            this.lbWordCount.Name = "lbWordCount";
            this.lbWordCount.Size = new System.Drawing.Size(110, 32);
            this.lbWordCount.Text = "Word : 0 ";
            // 
            // lbCharCount
            // 
            this.lbCharCount.Name = "lbCharCount";
            this.lbCharCount.Size = new System.Drawing.Size(147, 32);
            this.lbCharCount.Text = "Character : 0";
            // 
            // lbLineCount
            // 
            this.lbLineCount.Name = "lbLineCount";
            this.lbLineCount.Size = new System.Drawing.Size(100, 32);
            this.lbLineCount.Text = "Lines : 0";
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.editToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1056, 33);
            this.menuStrip1.TabIndex = 11;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.openToolStripMenuItem,
            this.toolStripSeparator1,
            this.exiToolStripMenuItem});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(54, 29);
            this.toolStripMenuItem1.Text = "File";
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.newToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.newToolStripMenuItem.Text = "New";
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clearToolStripMenuItem,
            this.cutToolStripMenuItem,
            this.copyToolStripMenuItem,
            this.pastToolStripMenuItem,
            this.toolStripSeparator2,
            this.selectAllToolStripMenuItem});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(58, 29);
            this.editToolStripMenuItem.Text = "Edit";
            // 
            // clearToolStripMenuItem
            // 
            this.clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            this.clearToolStripMenuItem.Size = new System.Drawing.Size(153, 34);
            this.clearToolStripMenuItem.Text = "Clear";
            this.clearToolStripMenuItem.Click += new System.EventHandler(this.clearToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.saveToolStripMenuItem.Text = "Save";
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.saveAsToolStripMenuItem.Text = "Save As";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.openToolStripMenuItem.Text = "Open";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(267, 6);
            // 
            // exiToolStripMenuItem
            // 
            this.exiToolStripMenuItem.Name = "exiToolStripMenuItem";
            this.exiToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.exiToolStripMenuItem.Text = "Exit";
            // 
            // cutToolStripMenuItem
            // 
            this.cutToolStripMenuItem.Name = "cutToolStripMenuItem";
            this.cutToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.cutToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.cutToolStripMenuItem.Text = "Cut";
            this.cutToolStripMenuItem.Click += new System.EventHandler(this.cutToolStripMenuItem_Click);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.copyToolStripMenuItem.Text = "Copy";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // pastToolStripMenuItem
            // 
            this.pastToolStripMenuItem.Name = "pastToolStripMenuItem";
            this.pastToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.pastToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.pastToolStripMenuItem.Text = "Past";
            this.pastToolStripMenuItem.Click += new System.EventHandler(this.pastToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(267, 6);
            // 
            // selectAllToolStripMenuItem
            // 
            this.selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
            this.selectAllToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.selectAllToolStripMenuItem.Text = "Select All";
            this.selectAllToolStripMenuItem.Click += new System.EventHandler(this.selectAllToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1056, 561);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.richTextBox1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Word App";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnItalicTxt;
        private System.Windows.Forms.Button btnBold;
        private System.Windows.Forms.Panel plAcolor;
        private System.Windows.Forms.Button btnAcolor;
        private System.Windows.Forms.Button btnUnderline;
        private System.Windows.Forms.Button btnFont;
        private System.Windows.Forms.ComboBox cmbChangeCase;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnRight;
        private System.Windows.Forms.Button btnCenter;
        private System.Windows.Forms.Button btnAlignLeft;
        private System.Windows.Forms.Button btnRedo;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnHighlightColor;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lbWordCount;
        private System.Windows.Forms.ToolStripStatusLabel lbCharCount;
        private System.Windows.Forms.ToolStripStatusLabel lbLineCount;
        private System.Windows.Forms.Button btnBullets;
        private System.Windows.Forms.Button btnIncrease;
        private System.Windows.Forms.Button btnDecrease;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem exiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pastToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem selectAllToolStripMenuItem;
    }
}

