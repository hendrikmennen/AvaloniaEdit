## OneWare.AvaloniaEdit.TextMate

Syntax highlighting with TextMate grammars and themes for
[OneWare.AvaloniaEdit](https://www.nuget.org/packages/OneWare.AvaloniaEdit), based on
[TextMateSharp](https://github.com/danipen/TextMateSharp). This is the fork of
[AvaloniaEdit.TextMate](https://github.com/AvaloniaUI/AvaloniaEdit) used by [OneWare Studio](https://one-ware.com/studio).

```csharp
using AvaloniaEdit.TextMate;
using TextMateSharp.Grammars;

var options = new RegistryOptions(ThemeName.DarkPlus);
var textMate = textEditor.InstallTextMate(options);

var language = options.GetLanguageByExtension(".cs");
textMate.SetGrammar(options.GetScopeByLanguageId(language.Id));
```

Assembly names and namespaces are the same as in the original, so use this package **instead of**
`AvaloniaEdit.TextMate`, not together with it.

Report problems of this fork in [its repository](https://github.com/hendrikmennen/AvaloniaEdit). License: MIT.
