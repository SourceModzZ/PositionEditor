using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using ICSharpCode.AvalonEdit.Highlighting;
using Microsoft.Win32;

namespace PositionEditor;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private string? _currentFilePath;

    public MainWindow()
    {
        InitializeComponent();
        this.KeyDown += Window_KeyDown;
        textEditor.TextArea.Caret.PositionChanged += Caret_PositionChanged;
    }

    private void Caret_PositionChanged(object? sender, EventArgs e)
    {
        StatusLineCol.Text = $"Ln {textEditor.TextArea.Caret.Line}, Col {textEditor.TextArea.Caret.Column}";
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
        {
            Find_Click(sender, new RoutedEventArgs());
        }
        if (e.Key == Key.S && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
        {
            Save_Click(sender, new RoutedEventArgs());
        }
        if (e.Key == Key.O && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
        {
            Open_Click(sender, new RoutedEventArgs());
        }
    }

    private void Open_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog openFileDialog = new OpenFileDialog();
        if (openFileDialog.ShowDialog() == true)
        {
            _currentFilePath = openFileDialog.FileName;
            textEditor.Load(_currentFilePath);
            var extension = Path.GetExtension(_currentFilePath);
            textEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinitionByExtension(extension);
            Title = $"Position Editor - {_currentFilePath}";
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_currentFilePath))
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            if (saveFileDialog.ShowDialog() == true)
            {
                _currentFilePath = saveFileDialog.FileName;
            }
            else
            {
                return;
            }
        }
        textEditor.Save(_currentFilePath);
        Title = $"Position Editor - {_currentFilePath}";
        var extension = Path.GetExtension(_currentFilePath);
        textEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinitionByExtension(extension);
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Find_Click(object sender, RoutedEventArgs e)
    {
        SearchPanel.Visibility = Visibility.Visible;
        SearchBox.Focus();
        SearchBox.SelectAll();
    }

    private void FindNext_Click(object sender, RoutedEventArgs e)
    {
        string textToFind = SearchBox.Text;
        if (string.IsNullOrEmpty(textToFind)) return;

        int startOffset = textEditor.SelectionStart + textEditor.SelectionLength;
        string text = textEditor.Text;
        
        // Wrap around search
        if (startOffset >= text.Length) startOffset = 0;

        int index = text.IndexOf(textToFind, startOffset, StringComparison.OrdinalIgnoreCase);
        if (index == -1)
        {
            // Try from beginning
            index = text.IndexOf(textToFind, 0, StringComparison.OrdinalIgnoreCase);
        }

        if (index != -1)
        {
            textEditor.Select(index, textToFind.Length);
            textEditor.ScrollTo(textEditor.Document.GetLineByOffset(index).LineNumber, 0);
        }
        else
        {
            MessageBox.Show("Text not found.", "Find");
        }
    }

    private void CloseSearch_Click(object sender, RoutedEventArgs e)
    {
        SearchPanel.Visibility = Visibility.Collapsed;
        textEditor.Focus();
    }

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            FindNext_Click(sender, new RoutedEventArgs());
        }
        else if (e.Key == Key.Escape)
        {
            CloseSearch_Click(sender, new RoutedEventArgs());
        }
    }
}
