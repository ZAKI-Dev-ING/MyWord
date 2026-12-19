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
            this.btnRight = new System.Windows.Forms.Button();
            this.btnCenter = new System.Windows.Forms.Button();
            this.btnAlignLeft = new System.Windows.Forms.Button();
            this.btnRedo = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.cmbChangeCase = new System.Windows.Forms.ComboBox();
            this.btnFont = new System.Windows.Forms.Button();
            this.btnUnderline = new System.Windows.Forms.Button();
            this.plAcolor = new System.Windows.Forms.Panel();
            this.btnAcolor = new System.Windows.Forms.Button();
            this.btnItalicTxt = new System.Windows.Forms.Button();
            this.btnBold = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // richTextBox1
            // 
            this.richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox1.Location = new System.Drawing.Point(1, 150);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(1155, 504);
            this.richTextBox1.TabIndex = 1;
            this.richTextBox1.Text = "";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox1.Controls.Add(this.btnRight);
            this.groupBox1.Controls.Add(this.btnCenter);
            this.groupBox1.Controls.Add(this.btnAlignLeft);
            this.groupBox1.Controls.Add(this.btnRedo);
            this.groupBox1.Controls.Add(this.btnUndo);
            this.groupBox1.Controls.Add(this.cmbChangeCase);
            this.groupBox1.Controls.Add(this.btnFont);
            this.groupBox1.Controls.Add(this.btnUnderline);
            this.groupBox1.Controls.Add(this.plAcolor);
            this.groupBox1.Controls.Add(this.btnAcolor);
            this.groupBox1.Controls.Add(this.btnItalicTxt);
            this.groupBox1.Controls.Add(this.btnBold);
            this.groupBox1.Location = new System.Drawing.Point(12, 47);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(766, 97);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "        Font";
            // 
            // btnRight
            // 
            this.btnRight.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRight.Image = global::MyWord.Properties.Resources.right_alignment;
            this.btnRight.Location = new System.Drawing.Point(459, 58);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(35, 33);
            this.btnRight.TabIndex = 13;
            this.btnRight.UseVisualStyleBackColor = false;
            this.btnRight.Click += new System.EventHandler(this.btnRight_Click);
            // 
            // btnCenter
            // 
            this.btnCenter.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCenter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCenter.Image = global::MyWord.Properties.Resources.center;
            this.btnCenter.Location = new System.Drawing.Point(418, 58);
            this.btnCenter.Name = "btnCenter";
            this.btnCenter.Size = new System.Drawing.Size(35, 33);
            this.btnCenter.TabIndex = 12;
            this.btnCenter.UseVisualStyleBackColor = false;
            this.btnCenter.Click += new System.EventHandler(this.btnCenter_Click);
            // 
            // btnAlignLeft
            // 
            this.btnAlignLeft.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAlignLeft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlignLeft.Image = global::MyWord.Properties.Resources.align_left__1_;
            this.btnAlignLeft.Location = new System.Drawing.Point(377, 58);
            this.btnAlignLeft.Name = "btnAlignLeft";
            this.btnAlignLeft.Size = new System.Drawing.Size(35, 33);
            this.btnAlignLeft.TabIndex = 11;
            this.btnAlignLeft.UseVisualStyleBackColor = false;
            this.btnAlignLeft.Click += new System.EventHandler(this.btnAlignLeft_Click);
            // 
            // btnRedo
            // 
            this.btnRedo.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRedo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRedo.Image = global::MyWord.Properties.Resources.Redo;
            this.btnRedo.Location = new System.Drawing.Point(306, 58);
            this.btnRedo.Name = "btnRedo";
            this.btnRedo.Size = new System.Drawing.Size(35, 33);
            this.btnRedo.TabIndex = 10;
            this.btnRedo.UseVisualStyleBackColor = false;
            this.btnRedo.Click += new System.EventHandler(this.btnRedo_Click);
            // 
            // btnUndo
            // 
            this.btnUndo.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnUndo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUndo.Image = global::MyWord.Properties.Resources.Undo;
            this.btnUndo.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnUndo.Location = new System.Drawing.Point(274, 58);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(35, 33);
            this.btnUndo.TabIndex = 9;
            this.btnUndo.UseVisualStyleBackColor = false;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            // 
            // cmbChangeCase
            // 
            this.cmbChangeCase.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbChangeCase.FormattingEnabled = true;
            this.cmbChangeCase.Items.AddRange(new object[] {
            "Sentence case",
            "UPPERCASE",
            "lowercase",
            "Capitalize Each Word",
            "tOGGLE cASE"});
            this.cmbChangeCase.Location = new System.Drawing.Point(210, 57);
            this.cmbChangeCase.Name = "cmbChangeCase";
            this.cmbChangeCase.Size = new System.Drawing.Size(58, 33);
            this.cmbChangeCase.TabIndex = 5;
            this.cmbChangeCase.Text = "Aa";
            this.cmbChangeCase.SelectedIndexChanged += new System.EventHandler(this.cmbChangeCase_SelectedIndexChanged);
            // 
            // btnFont
            // 
            this.btnFont.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnFont.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFont.Location = new System.Drawing.Point(138, 57);
            this.btnFont.Name = "btnFont";
            this.btnFont.Size = new System.Drawing.Size(66, 33);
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
            this.btnUnderline.Location = new System.Drawing.Point(97, 58);
            this.btnUnderline.Name = "btnUnderline";
            this.btnUnderline.Size = new System.Drawing.Size(35, 33);
            this.btnUnderline.TabIndex = 7;
            this.btnUnderline.UseVisualStyleBackColor = false;
            this.btnUnderline.Click += new System.EventHandler(this.btnUnderline_Click);
            // 
            // plAcolor
            // 
            this.plAcolor.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.plAcolor.Location = new System.Drawing.Point(69, 78);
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
            this.btnAcolor.Location = new System.Drawing.Point(65, 58);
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
            this.btnItalicTxt.Location = new System.Drawing.Point(32, 58);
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
            this.btnBold.Location = new System.Drawing.Point(1, 58);
            this.btnBold.Name = "btnBold";
            this.btnBold.Size = new System.Drawing.Size(35, 33);
            this.btnBold.TabIndex = 4;
            this.btnBold.UseVisualStyleBackColor = false;
            this.btnBold.Click += new System.EventHandler(this.btnBold_Click);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1157, 654);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.richTextBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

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
        private System.Windows.Forms.Button btnRedo;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnAlignLeft;
        private System.Windows.Forms.Button btnCenter;
        private System.Windows.Forms.Button btnRight;
    }
}

