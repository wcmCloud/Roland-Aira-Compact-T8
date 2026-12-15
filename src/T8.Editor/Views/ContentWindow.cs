using Avalonia.Controls;

namespace T8.Editor.Views;

/// <summary>
/// A desktop window that only hosts a shared view (the same view the browser build shows in-page).
/// Names declared in that view live in the view's own name scope, so <see cref="FindControl{T}"/> looks there too.
/// </summary>
public abstract class ContentWindow : Window
{
    /// <summary>Finds a named control in the hosted view, or in this window's own scope.</summary>
    public T? FindControl<T>(string name) where T : Control =>
        (Content as Control)?.FindControl<T>(name) ?? ((Control)this).FindControl<T>(name);
}
