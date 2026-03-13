using System;
using System.IO;
using System.Windows.Forms;

namespace UI_LAB1
{
    public partial class Form1 : Form
    {
        private string currentFilePath = null; // Path to the currently open file
        private bool isModified = false;         // Tracks whether the document has unsaved changes

        public Form1()
        {
            InitializeComponent();
        }

        // Initialize form controls and wire up event handlers
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Text Editor";
            richTextBox.Clear();
            richTextBox.Text = "";

            newToolStripMenuItem.Click += NewToolStripMenuItem_Click;
            openToolStripMenuItem.Click += OpenToolStripMenuItem_Click;
            saveToolStripMenuItem.Click += SaveToolStripMenuItem_Click;
            saveAsToolStripMenuItem.Click += SaveAsToolStripMenuItem_Click;
            exitToolStripMenuItem.Click += ExitToolStripMenuItem_Click;

            pasteToolStripMenuItem.Click += PasteToolStripMenuItem_Click;
            copyAllToolStripMenuItem.Click += CopyAllToolStripMenuItem_Click;
            clearAllToolStripMenuItem.Click += ClearAllToolStripMenuItem_Click;
            clearFormattingToolStripMenuItem.Click += ClearFormattingToolStripMenuItem_Click;

            button_for_Bold.Click += Button_for_Bold_Click;
            button_for_Italic.Click += Button_for_Italic_Click;
            button_for_Underline.Click += Button_for_Underline_Click;
            button_for_Stikeout.Click += Button_for_Stikeout_Click;

            this.FormClosing += Form1_FormClosing;
            richTextBox.SelectionChanged += RichTextBox_SelectionChanged;

            button_for_Bold.FlatStyle = FlatStyle.Flat;
            button_for_Italic.FlatStyle = FlatStyle.Flat;
            button_for_Underline.FlatStyle = FlatStyle.Flat;
            button_for_Stikeout.FlatStyle = FlatStyle.Flat;

            isModified = false;
            UpdateFormattingButtons();
        }

        // Mark document as modified when text changes
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            if (!isModified)
            {
                isModified = true;
                UpdateTitle();
            }
        }

        // Toggle bold style for selected text
        private void Button_for_Bold_Click(object sender, EventArgs e)
        {
            if (richTextBox.SelectionFont != null)
            {
                richTextBox.SelectionFont = new Font(richTextBox.SelectionFont, richTextBox.SelectionFont.Style ^ FontStyle.Bold);
                UpdateFormattingButtons();
            }
            richTextBox.Focus();
        }

        private void bToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        // File Menu
        // Open file depending on its extension (.txt or .rtf)
        private void OpenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!PromptSaveIfNeeded()) return;

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text files (*.txt)|*.txt|Rich Text files (*.rtf)|*.rtf|All files (*.*)|*.*";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        string extension = Path.GetExtension(ofd.FileName).ToLower();

                        if (extension == ".rtf")
                        {
                            richTextBox.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                        }
                        else
                        {
                            richTextBox.Text = File.ReadAllText(ofd.FileName, System.Text.Encoding.UTF8);
                        }

                        currentFilePath = ofd.FileName;
                        isModified = false;
                        UpdateTitle();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "Error opening file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Save to existing path or prompt Save As if no path is set
        private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveAsToolStripMenuItem_Click(sender, e);
            }
            else
            {
                SaveToFile(currentFilePath);
            }
        }

        // Prompt user to choose a save location and file name
        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text files (*.txt)|*.txt|Rich Text files (*.rtf)|*.rtf|All files (*.*)|*.*";
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    currentFilePath = sfd.FileName;
                    SaveToFile(currentFilePath);
                }
            }
        }

        // Save file according to its extension
        private void SaveToFile(string filePath)
        {
            try
            {
                string extension = Path.GetExtension(filePath).ToLower();

                if (extension == ".rtf")
                {
                    richTextBox.SaveFile(filePath, RichTextBoxStreamType.RichText);
                }
                else
                {
                    File.WriteAllText(filePath, richTextBox.Text, System.Text.Encoding.UTF8);
                }

                isModified = false;
                UpdateTitle();
                MessageBox.Show(this, "File saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error saving file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Create new document
        private void NewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!PromptSaveIfNeeded()) return;

            richTextBox.Clear();
            currentFilePath = null;
            isModified = false;
            UpdateTitle();
        }

        // Close the application
        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Edit Menu
        // Paste text from clipboard
        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
            {
                richTextBox.Paste();
            }
        }

        // Copy all text
        private void CopyAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox.SelectAll();
            richTextBox.Copy();
        }

        // Clear all text after confirmation
        private void ClearAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Clear all text?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                richTextBox.Clear();
                isModified = true;
                UpdateTitle();
            }
        }

        // Remove formatting from selected text or all text if nothing is selected
        private void ClearFormattingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox.SelectionLength > 0)
            {
                richTextBox.SelectionFont = new Font(richTextBox.SelectionFont.FontFamily, richTextBox.SelectionFont.Size, FontStyle.Regular);
            }
            else
            {
                richTextBox.SelectAll();
                richTextBox.SelectionFont = new Font(richTextBox.SelectionFont.FontFamily, richTextBox.SelectionFont.Size, FontStyle.Regular);
                richTextBox.DeselectAll();
            }
            isModified = true;
            UpdateTitle();
        }

        // Formatting Buttons
        // Toggle italic style for selected text
        private void Button_for_Italic_Click(object sender, EventArgs e)
        {
            if (richTextBox.SelectionFont != null)
            {
                richTextBox.SelectionFont = new Font(richTextBox.SelectionFont, richTextBox.SelectionFont.Style ^ FontStyle.Italic);
                UpdateFormattingButtons();
            }
            richTextBox.Focus();
        }

        // Toggle underline style for selected text
        private void Button_for_Underline_Click(object sender, EventArgs e)
        {
            if (richTextBox.SelectionFont != null)
            {
                richTextBox.SelectionFont = new Font(richTextBox.SelectionFont, richTextBox.SelectionFont.Style ^ FontStyle.Underline);
                UpdateFormattingButtons();
            }
            richTextBox.Focus();
        }

        // Toggle strikeout style for selected text
        private void Button_for_Stikeout_Click(object sender, EventArgs e)
        {
            if (richTextBox.SelectionFont != null)
            {
                richTextBox.SelectionFont = new Font(richTextBox.SelectionFont, richTextBox.SelectionFont.Style ^ FontStyle.Strikeout);
                UpdateFormattingButtons();
            }
            richTextBox.Focus();
        }

        // Helper Methods
        // Update the window title to reflect file name and modified state
        private void UpdateTitle()
        {
            var fileName = string.IsNullOrEmpty(currentFilePath) ? "Untitled" : Path.GetFileName(currentFilePath);
            this.Text = (isModified ? "*" : "") + fileName + " - Text Editor";
        }

        // Check for unsaved changes before file operation
        private bool PromptSaveIfNeeded()
        {
            if (!isModified) return true;

            var result = MessageBox.Show(this, "You have unsaved changes. Save now?", "Unsaved Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
            if (result == DialogResult.Cancel) return false;
            if (result == DialogResult.Yes)
            {
                if (string.IsNullOrEmpty(currentFilePath))
                {
                    SaveAsToolStripMenuItem_Click(null, null);
                }
                else
                {
                    SaveToFile(currentFilePath);
                }
            }
            return true;
        }

        // Check for unsaved changes when closing application
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!PromptSaveIfNeeded())
            {
                e.Cancel = true;
            }
        }

        // Update formatting buttons when selection changes
        private void RichTextBox_SelectionChanged(object sender, EventArgs e)
        {
            UpdateFormattingButtons();
        }

        // Refresh the visual state of all formatting buttons based on current selection
        private void UpdateFormattingButtons()
        {
            var font = richTextBox.SelectionFont;
            if (font != null)
            {
                SetButtonState(button_for_Bold, font.Bold);
                SetButtonState(button_for_Italic, font.Italic);
                SetButtonState(button_for_Underline, font.Underline);
                SetButtonState(button_for_Stikeout, font.Strikeout);
            }
            else
            {
                SetButtonState(button_for_Bold, false);
                SetButtonState(button_for_Italic, false);
                SetButtonState(button_for_Underline, false);
                SetButtonState(button_for_Stikeout, false);
            }
        }

        // Apply active or inactive visual style to a formatting button
        private void SetButtonState(Button button, bool active)
        {
            button.BackColor = active ? System.Drawing.Color.LightSteelBlue : System.Drawing.Color.White;
            button.ForeColor = active ? System.Drawing.Color.White : System.Drawing.Color.SteelBlue;
        }
    }
}