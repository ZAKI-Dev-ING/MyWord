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

        private void btnBold_Click(object sender, EventArgs e)
        {

            Font currentFont = richTextBox1.SelectionFont;

            if (currentFont == null)
                return;

            FontStyle newStyle = currentFont.Bold
                ? currentFont.Style & ~FontStyle.Bold
                : currentFont.Style | FontStyle.Bold;

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);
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
        }

        private void btnAcolor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionColor = colorDialog.Color;
                plAcolor.BackColor = colorDialog.Color;
            }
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
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();

            fontDialog.Font = richTextBox1.SelectionFont ?? richTextBox1.Font;

            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fontDialog.Font;
            }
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
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            if (richTextBox1.CanRedo)
            {
                richTextBox1.Redo();
            }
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

       
    }
}
