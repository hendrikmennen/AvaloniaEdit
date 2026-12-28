using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.NUnit;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using AvaloniaEdit.AvaloniaMocks;
using AvaloniaEdit.Document;
using AvaloniaEdit.Editing;
using AvaloniaEdit.Rendering;
using NUnit.Framework;

namespace AvaloniaEdit.CodeCompletion;

[TestFixture]
public class CompletionWindowTests
{
    [AvaloniaTest]
    public void ToolTip_Should_Follow_The_Selected_Item()
    {
        var (window, editor) = Show(line: 2);
        var completion = ShowCompletion(editor);
        var toolTip = (Control)completion.GetLogicalChildren().OfType<Popup>().Single().Child!;

        // Back and forth, items outside the view are only realized after scrolling
        foreach (var index in new[] { 1, 3, 2, 30, 29, 0 })
        {
            completion.CompletionList.ListBox.SelectIndex(index);
            Dispatcher.UIThread.RunJobs();

            var item = completion.CompletionList.ListBox.ContainerFromIndex(index)!;
            var list = Position(completion.CompletionList, window);
            Assert.That(Position(toolTip, window).Y, Is.EqualTo(Position(item, window).Y).Within(1), $"Item {index}");
            Assert.That(Position(toolTip, window).X,
                Is.GreaterThanOrEqualTo(list.X + completion.CompletionList.Bounds.Width));
        }

        completion.Hide();
        window.Close();
    }

    [AvaloniaTest]
    public void List_Should_Not_Cover_The_Line()
    {
        foreach (var line in new[] { 2, 28 })
        {
            var (window, editor) = Show(line);
            var view = editor.TextArea.TextView;
            var completion = ShowCompletion(editor);

            var top = view.TranslatePoint(view.GetVisualPosition(editor.TextArea.Caret.Position,
                VisualYPosition.LineTop), window)!.Value.Y;
            var bottom = view.TranslatePoint(view.GetVisualPosition(editor.TextArea.Caret.Position,
                VisualYPosition.LineBottom), window)!.Value.Y;
            var listTop = Position(completion.CompletionList, window).Y;
            var listBottom = listTop + completion.CompletionList.Bounds.Height;

            if (line == 2) Assert.That(listTop, Is.EqualTo(bottom).Within(1));
            else Assert.That(listBottom, Is.EqualTo(top).Within(1));

            completion.Hide();
            window.Close();
        }
    }

    private static Point Position(Visual visual, Visual relativeTo)
    {
        return visual.TranslatePoint(default, relativeTo)!.Value;
    }

    private static CompletionWindow ShowCompletion(TextEditor editor)
    {
        var completion = new CompletionWindow(editor) { ShouldUseOverlayLayer = true };
        for (var i = 0; i < 40; i++) completion.CompletionList.CompletionData.Add(new Data($"item{i}"));
        completion.Show();
        Dispatcher.UIThread.RunJobs();
        return completion;
    }

    private static (Window, TextEditor) Show(int line)
    {
        UnitTestApplication.InitializeStyles();
        var editor = new TextEditor
        {
            Document = new TextDocument(string.Join("\n", Enumerable.Repeat("text", 30))), FontSize = 12
        };
        var window = new Window { Width = 900, Height = 500, Content = editor };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        editor.CaretOffset = editor.Document.GetLineByNumber(line).EndOffset;
        editor.TextArea.Focus();
        editor.TextArea.Caret.BringCaretToView();
        Dispatcher.UIThread.RunJobs();
        return (window, editor);
    }

    private sealed class Data(string label) : ICompletionData
    {
        public IImage Image => null;
        public string Label => label;
        public string InsertText => label;
        public object Description => "Description";
        public double Priority => 0;

        public void Complete(TextArea textArea, ISegment completionSegment, EventArgs insertionRequestEventArgs)
        {
        }
    }
}
