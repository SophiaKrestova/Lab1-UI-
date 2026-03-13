using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Microsoft.Win32;

namespace UI_LAB1_2
{
    public partial class MainWindow : Window
    {
        private string _currentFilePath = null;
        private bool _isModified = false;
        private bool _suppressTextChanged = false;

        public MainWindow()
        {
            InitializeComponent();
            UpdateTitle();
        }

        // ── Text changed ────────────────────────────────────────────────

        // Check if the text was modified and set the modified flag
        private void RichTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_suppressTextChanged) return;
            if (!_isModified)
            {
                _isModified = true;
                UpdateTitle();
            }
        }

        // ── File menu ───────────────────────────────────────────────────

        private void NewMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (!PromptSaveIfNeeded()) return;

            richTextBox.Document.Blocks.Clear();
            _currentFilePath = null;
            _isModified = false;
            UpdateTitle();
        }

        // Open a file and load its content depending on the format (.txt or .rtf)
        private void OpenMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (!PromptSaveIfNeeded()) return;

            var ofd = new OpenFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|RTF files (*.rtf)|*.rtf|All files (*.*)|*.*"
            };
            if (ofd.ShowDialog(this) != true) return;

            try
            {
                _suppressTextChanged = true;
                string ext = Path.GetExtension(ofd.FileName).ToLower();
                if (ext == ".rtf")
                {
                    using (var fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                    {
                        var range = new TextRange(richTextBox.Document.ContentStart, richTextBox.Document.ContentEnd);
                        range.Load(fs, DataFormats.Rtf);
                    }
                }
                else
                {
                    string content = File.ReadAllText(ofd.FileName, Encoding.UTF8);
                    var range = new TextRange(richTextBox.Document.ContentStart, richTextBox.Document.ContentEnd);
                    range.Text = content;
                }
                _currentFilePath = ofd.FileName;
                _isModified = false;
                UpdateTitle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error opening file: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                _suppressTextChanged = false;
            }
        }

        private void SaveMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath))
                SaveAsMenuItem_Click(sender, e);
            else
                SaveToFile(_currentFilePath);
        }

        private void SaveAsMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new SaveFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|RTF files (*.rtf)|*.rtf|All files (*.*)|*.*"
            };
            if (sfd.ShowDialog(this) == true)
            {
                _currentFilePath = sfd.FileName;
                SaveToFile(_currentFilePath);
            }
        }

        // Save the file in the appropriate format (.txt or .rtf)
        private void SaveToFile(string filePath)
        {
            try
            {
                string ext = Path.GetExtension(filePath).ToLower();
                if (ext == ".rtf")
                {
                    using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                    {
                        var range = new TextRange(richTextBox.Document.ContentStart, richTextBox.Document.ContentEnd);
                        range.Save(fs, DataFormats.Rtf);
                    }
                }
                else
                {
                    var range = new TextRange(richTextBox.Document.ContentStart, richTextBox.Document.ContentEnd);
                    File.WriteAllText(filePath, range.Text, Encoding.UTF8);
                }
                _isModified = false;
                UpdateTitle();
                MessageBox.Show(this, "File saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error saving file: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // ── Edit menu ───────────────────────────────────────────────────

        private void PasteMenuItem_Click(object sender, RoutedEventArgs e)
        {
            richTextBox.Paste();
        }

        private void CopyAllMenuItem_Click(object sender, RoutedEventArgs e)
        {
            richTextBox.SelectAll();
            richTextBox.Copy();
        }

        // Clear all text after user confirmation
        private void ClearAllMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(this, "Clear all text?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                richTextBox.Document.Blocks.Clear();
                _isModified = true;
                UpdateTitle();
            }
        }

        private void ClearFormattingMenuItem_Click(object sender, RoutedEventArgs e)
        {
            TextRange range = richTextBox.Selection.IsEmpty
                ? new TextRange(richTextBox.Document.ContentStart, richTextBox.Document.ContentEnd)
                : new TextRange(richTextBox.Selection.Start, richTextBox.Selection.End);

            range.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Normal);
            range.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Normal);
            range.ApplyPropertyValue(Inline.TextDecorationsProperty, null);
        }

        // ── Formatting buttons ──────────────────────────────────────────

        // Toggle bold formatting for selected text
        private void BoldButton_Click(object sender, RoutedEventArgs e)
        {
            EditingCommands.ToggleBold.Execute(null, richTextBox);
            UpdateFormattingButtons();
        }

        // Toggle italic formatting for selected text
        private void ItalicButton_Click(object sender, RoutedEventArgs e)
        {
            EditingCommands.ToggleItalic.Execute(null, richTextBox);
            UpdateFormattingButtons();
        }

        // Toggle underline formatting for selected text
        private void UnderlineButton_Click(object sender, RoutedEventArgs e)
        {
            EditingCommands.ToggleUnderline.Execute(null, richTextBox);
            UpdateFormattingButtons();
        }

        private void StrikeButton_Click(object sender, RoutedEventArgs e)
        {
            if (richTextBox.Selection.IsEmpty) return;
            var decs = richTextBox.Selection.GetPropertyValue(Inline.TextDecorationsProperty) as TextDecorationCollection;
            bool isStrike = HasDecoration(decs, TextDecorationLocation.Strikethrough);
            richTextBox.Selection.ApplyPropertyValue(Inline.TextDecorationsProperty,
                isStrike ? null : TextDecorations.Strikethrough);
            UpdateFormattingButtons();
        }

        // ── Selection changed ───────────────────────────────────────────

        private void RichTextBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            UpdateFormattingButtons();
        }

        private void UpdateFormattingButtons()
        {
            var sel = richTextBox.Selection;

            var weight = sel.GetPropertyValue(TextElement.FontWeightProperty);
            bool isBold = weight != DependencyProperty.UnsetValue && (FontWeight)weight == FontWeights.Bold;

            var style = sel.GetPropertyValue(TextElement.FontStyleProperty);
            bool isItalic = style != DependencyProperty.UnsetValue && (FontStyle)style == FontStyles.Italic;

            var decs = sel.GetPropertyValue(Inline.TextDecorationsProperty) as TextDecorationCollection;
            bool isUnderline = HasDecoration(decs, TextDecorationLocation.Underline);
            bool isStrike = HasDecoration(decs, TextDecorationLocation.Strikethrough);

            SetButtonState(boldButton, isBold);
            SetButtonState(italicButton, isItalic);
            SetButtonState(underlineButton, isUnderline);
            SetButtonState(strikeButton, isStrike);
        }

        private void SetButtonState(System.Windows.Controls.Button button, bool active)
        {
            button.Background = active ? new SolidColorBrush(Colors.LightSteelBlue) : Brushes.White;
            button.Foreground = active ? Brushes.White : Brushes.SteelBlue;
        }

        // ── Window closing ──────────────────────────────────────────────

        // Check for unsaved changes before closing the application
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!PromptSaveIfNeeded())
                e.Cancel = true;
        }

        // ── Helpers ─────────────────────────────────────────────────────

        // Update the window title based on file name and modification state
        private void UpdateTitle()
        {
            string name = string.IsNullOrEmpty(_currentFilePath) ? "Untitled" : Path.GetFileName(_currentFilePath);
            Title = (_isModified ? "*" : "") + name + " - Text Editor";
        }

        private bool PromptSaveIfNeeded()
        {
            if (!_isModified) return true;
            var result = MessageBox.Show(this, "You have unsaved changes. Save now?", "Unsaved Changes",
                MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Cancel) return false;
            if (result == MessageBoxResult.Yes)
            {
                if (string.IsNullOrEmpty(_currentFilePath))
                    SaveAsMenuItem_Click(null, null);
                else
                    SaveToFile(_currentFilePath);
            }
            return true;
        }

        private static bool HasDecoration(TextDecorationCollection decs, TextDecorationLocation loc)
        {
            if (decs == null) return false;
            foreach (TextDecoration d in decs)
                if (d.Location == loc) return true;
            return false;
        }
    }
}
