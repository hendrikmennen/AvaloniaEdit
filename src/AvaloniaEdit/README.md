## OneWare.AvaloniaEdit

Text editor control for [Avalonia](https://avaloniaui.net). This is the fork of
[AvaloniaEdit](https://github.com/AvaloniaUI/AvaloniaEdit) used by [OneWare Studio](https://one-ware.com/studio).
AvaloniaEdit itself is a port of [AvalonEdit](https://github.com/icsharpcode/AvalonEdit).

- Syntax highlighting, also with TextMate grammars through
  [OneWare.AvaloniaEdit.TextMate](https://www.nuget.org/packages/OneWare.AvaloniaEdit.TextMate)
- Code completion, code folding and line numbers
- Multiple carets, word wrapping and line virtualization

Only the package id differs from the original. Assembly names and namespaces are the same, so use this package
**instead of** `Avalonia.AvaloniaEdit`, not together with it.

### Getting started

Add the styles to `App.axaml`:

```xml
<Application.Styles>
  <SimpleTheme />
  <StyleInclude Source="avares://AvaloniaEdit/Themes/Simple/AvaloniaEdit.xaml" />
</Application.Styles>
```

Then use the editor:

```xml
<ae:TextEditor xmlns:ae="https://github.com/avaloniaui/avaloniaedit"
               ShowLineNumbers="True"
               SyntaxHighlighting="C#" />
```

Report problems of this fork in [its repository](https://github.com/hendrikmennen/AvaloniaEdit). License: MIT.
