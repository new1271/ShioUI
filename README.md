# ![ShioUI Icon](concrete-icon-small.png) ShioUI

[中文版本](README-zh.md)

**A lightweight, code-first, thread-agnostic UI framework for Windows**

ShioUI is a Windows-only UI framework for C# that aims to make UI development feel closer to ordinary programming.

Unlike traditional UI frameworks where controls or elements are bound to a specific UI thread, ShioUI allows UI elements to be accessed and modified from different threads, much like ordinary C# objects (POCOs).

## Key Features

- **Thread-Agnostic** — Elements and windows can be accessed and modified from different threads without manually invoking the UI thread for ordinary operations.
- **Per-Window Rendering Threads** — Each window has its own Direct2D rendering thread, taking over the rendering work originally handled by the UI thread and reducing the reliance on a single execution thread.
- **Pull-Based Element Enumeration** — `CoreWindow` does not maintain a fixed element collection. Instead, derived classes provide active elements through the `EnumerateActiveElements()` method.
- **Code-First Development** — Build interfaces directly with C# instead of depending on a separate declarative UI language or visual designer.
- **Composable Layout System** — Use `LayoutNode` expressions to describe layout relationships and build custom layout strategies.
- **Custom UI Elements** — Create custom UI element by inheriting from `UIElement` class and implementing the relevant traits.

## A Different Approach to UI Threading

In traditional UI frameworks, application code often needs to determine whether UI operations require switching to the UI thread. This significantly increases the cognitive overhead of UI development.<br/>
With ShioUI, updating UI elements from a background thread is straightforward:

```csharp
Task.Run(() =>
{
    textBox.Text = "Updated from another thread";
});
```

Some native Windows APIs still require calls from a specific thread. Use `WindowMessageLoop.Invoke` when such thread-affine operations need to be dispatched to the window's message loop.

## Requirements

- Windows 8 or greater
- .NET Framework 4.7.2+
- .NET 8.0+

## Examples

Dedicated examples are not available yet. In the meantime, you can explore the `ShioUI.Test` project to learn how to build your first application with ShioUI.

## Project Status

ShioUI is an independently developed UI framework. Its API and feature set may evolve as the project develops.<br/>
Feedback is welcome. However, this is currently a personal-interest project, and future maintenance and development are not guaranteed.

## License

[MIT License](LICENSE)
