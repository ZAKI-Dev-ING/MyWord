using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MyWord
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void UpdateLineCount()
        {
            int lineCount = richTextBox1.Lines.Length;

            // إذا كان مربع النص فارغاً تماماً، نعتبره سطراً واحداً (1) أو صفراً (0) حسب رغبتك
            if (string.IsNullOrEmpty(richTextBox1.Text))
            {
                lineCount = 1;
            }

            lbLineCount.Text = $"Lines: {lineCount} |";
        }
        private void UpdateCharCount()
        {
            string text = richTextBox1.Text;

            // 1. جميع الأحرف بما فيها المسافات والأسطر الجديدة
            int totalChars = text.Length;

            // 2. الأحرف فقط بدون مسافات أو فراغات
            int charsNoSpaces = text.Count(c => !char.IsWhiteSpace(c));

            lbCharCount.Text = $"Character: {totalChars}( no space: {charsNoSpaces}) |";
        }
        private void UpdateWordCount()
        {
            string text = richTextBox1.Text;

            int wordCount = text.Split(
                new char[] { ' ', '\t', '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries).Length;

            lbWordCount.Text = $"words : {wordCount} |";
        }
        private void btnBold_Click(object sender, EventArgs e)
        {

            Font currentFont = richTextBox1.SelectionFont;

            if (currentFont == null)
                return;

            FontStyle newStyle = currentFont.Bold
                ? currentFont.Style & ~FontStyle.Bold
                : currentFont.Style | FontStyle.Bold;

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);
            richTextBox1.Focus();
        }

        private void btnItalicTxt_Click(object sender, EventArgs e)
        {
            Font currentFont = richTextBox1.SelectionFont;

            if (currentFont == null)
                return;

            FontStyle newStyle = currentFont.Italic
                ? currentFont.Style & ~FontStyle.Italic
                : currentFont.Style | FontStyle.Italic;

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);
            richTextBox1.Focus();
        }

        private void btnAcolor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionColor = colorDialog.Color;
                plAcolor.BackColor = colorDialog.Color;
            }
            richTextBox1.Focus();
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            Font currentFont = richTextBox1.SelectionFont;

            if (currentFont == null)
                return;

            FontStyle newStyle = currentFont.Underline
                ? currentFont.Style & ~FontStyle.Underline
                : currentFont.Style | FontStyle.Underline;

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);
            richTextBox1.Focus();
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();

            fontDialog.Font = richTextBox1.SelectionFont ?? richTextBox1.Font;

            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fontDialog.Font;
            }
            richTextBox1.Focus();
        }

        private void cmbChangeCase_SelectedIndexChanged(object sender, EventArgs e)
        {
            string text = richTextBox1.SelectedText;

            if (text.Length == 0)
                return;

            switch (cmbChangeCase.SelectedIndex)
            {
                case 0: // Sentence case
                    text = text.ToLower();
                    bool start = true;
                    string sentence = "";

                    foreach (char c in text)
                    {
                        if (char.IsLetter(c))
                        {
                            sentence += start ? char.ToUpper(c) : c;
                            start = false;
                        }
                        else
                        {
                            sentence += c;
                            if (c == '.' || c == '?' || c == '!')
                              start = true;
                        }
                    }
                    text = sentence;
                    break;

                case 1: // UPPERCASE
                    text = text.ToUpper();
                    break;

                case 2: // lowercase
                    text = text.ToLower();
                    break;

                case 3: // Capitalize Each Word
                    text = System.Globalization.CultureInfo.CurrentCulture
                        .TextInfo.ToTitleCase(text.ToLower());
                    break;

                case 4: // tOGGLE cASE
                    text = new string(text.Select(c =>
                        char.IsUpper(c) ? char.ToLower(c) :
                        char.IsLower(c) ? char.ToUpper(c) : c
                    ).ToArray());
                    break;
            }

            richTextBox1.SelectedText = text;
            richTextBox1.Focus();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if(richTextBox1.CanUndo)
            {
                richTextBox1.Undo();
            }
            richTextBox1.Focus();
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            if (richTextBox1.CanRedo)
            {
                richTextBox1.Redo();
            }
            richTextBox1.Focus();
        }

        private void btnAlignLeft_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
            richTextBox1.Focus();
        }

        private void btnCenter_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Center;
            richTextBox1.Focus();
        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Right;
            richTextBox1.Focus();
        }

        private void btnHighlightColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionBackColor = colorDialog1.Color;
                
            }
            richTextBox1.Focus();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            UpdateWordCount();
            UpdateCharCount();
            UpdateLineCount();
        }

        private void btnBullets_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionBullet = !richTextBox1.SelectionBullet;
            richTextBox1.Focus();
        }

        private void btnIncrease_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionIndent += 20;
            richTextBox1.Focus();
        }

        private void btnDecrease_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionIndent >= 20)
                richTextBox1.SelectionIndent -= 20;
            else
                richTextBox1.SelectionIndent = 0;

            richTextBox1.Focus();
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();

        }

        private void pastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectAll();
            richTextBox1.Focus();
        }
    }
}
