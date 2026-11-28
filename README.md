# ![ShioUI Icon](concrete-icon-small.png) ShioUI

**A lightweight, code-first, thread-agnostic UI framework for Windows**

ShioUI is a Windows-only UI framework for C# that aims to make UI development feel closer to ordinary programming.

Unlike traditional UI frameworks where controls are bound to a specific UI thread, ShioUI allows controls to be accessed and modified from different threads without requiring developers to marshal individual cross-thread operations.

## Key Features

- **Thread-Agnostic** — Controls and windows can be accessed and modified from different threads without manually invoking the UI thread for ordinary operations.
- **Per-Window Rendering Threads** — Each window has its own rendering thread, separating rendering work from its message loop.
- **Pull-Based Rendering** — Active controls are enumerated by the window rather than relying on a conventional fixed control collection.
- **Code-First Development** — Build interfaces directly with C# instead of depending on a separate declarative UI language or visual designer.
- **Composable Layout System** — Use `LayoutNode` expressions to describe layout relationships and build custom layout strategies.
- **Extensible Controls** — Create custom controls by inheriting from `UIElement` class and implementing the relevant traits.

## A Different Approach to UI Threading

In traditional UI frameworks, application code often needs to check whether it is running on the UI thread before modifying controls.

With ShioUI, ordinary control operations do not require this kind of manual dispatching:

```csharp
Task.Run(() =>
{
    textBox.Text = "Updated from another thread";
});
```

ShioUI handles the synchronization required by its thread model internally.

Some native Windows APIs still require calls from a specific thread. Use `WindowMessageLoop.Invoke` when such thread-affine operations need to be dispatched to the window's message loop.

## Requirements

- Windows 8 or greater
- .NET Framework 4.7.2 or greater
- .NET 8.0 or greater

## Examples

Dedicated examples are not available yet. In the meantime, you can explore the `ShioUI.Test` project to learn how to build your first application with ShioUI.

## Project Status

ShioUI is an independently developed UI framework. Its API and feature set may evolve as the project develops.

Feedback is welcome. Maintenance and future development are carried out on an independent basis.

## License

[MIT License](LICENSE)
