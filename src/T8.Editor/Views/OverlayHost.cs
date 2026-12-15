using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace T8.Editor.Views;

/// <summary>
/// Shows dialogs on top of the page, for hosts that have no windows (the browser). Each dialog is a card over a
/// dimmed backdrop; dialogs stack, and Escape closes the top one as a cancel.
/// </summary>
public sealed class OverlayHost : Panel
{
    private readonly List<Layer> _layers = new();

    public OverlayHost()
    {
        IsVisible = false;
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape && _layers.Count > 0)
            {
                _layers[^1].Cancel();
                e.Handled = true;
            }
        };
    }

    /// <summary>The number of dialogs open.</summary>
    public int Count => _layers.Count;

    /// <summary>The content of the dialog on top, if any.</summary>
    public Control? Top => _layers.Count > 0 ? _layers[^1].Content : null;

    /// <summary>
    /// Shows <paramref name="content"/> in a card until <paramref name="completion"/> finishes (which the content or
    /// Escape does), then returns its result. <paramref name="cancelValue"/> is what Escape gives.
    /// </summary>
    public async Task<T> ShowAsync<T>(Control content, TaskCompletionSource<T> completion, T cancelValue, double width = 520, bool scrollSideways = false)
    {
        var scroller = new ScrollViewer
        {
            Content = content,
            // Text wraps to the card's width, except in dialogs with a fixed layout, which scroll.
            HorizontalScrollBarVisibility = scrollSideways ? Avalonia.Controls.Primitives.ScrollBarVisibility.Auto : Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
        };
        var card = new Border
        {
            Child = scroller,
            Width = width,
            MaxWidth = 100000,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(12),
            CornerRadius = new CornerRadius(10),
            BorderThickness = new Thickness(1),
            ClipToBounds = true,
            Focusable = true,
            BoxShadow = new BoxShadows(new BoxShadow { Blur = 30, Color = Color.FromArgb(160, 0, 0, 0) }),
        };
        if (this.TryFindResource("WindowBg", ActualThemeVariant, out var bg) && bg is IBrush bgBrush) card.Background = bgBrush;
        if (this.TryFindResource("CardBorder", ActualThemeVariant, out var border) && border is IBrush borderBrush) card.BorderBrush = borderBrush;
        var scrim = new Grid { Background = new SolidColorBrush(Color.FromArgb(150, 0, 0, 0)), Children = { card } };
        // A card narrower than its dialog (a phone) fits the host and scrolls.
        scrim.SizeChanged += (_, e) => card.Width = Math.Max(240, Math.Min(width, e.NewSize.Width - 24));
        scrim.SizeChanged += (_, e) => card.MaxHeight = Math.Max(160, e.NewSize.Height - 24);

        var layer = new Layer(content, scrim, () => completion.TrySetResult(cancelValue));
        _layers.Add(layer);
        Children.Add(scrim);
        IsVisible = true;
        card.Focus();
        try
        {
            return await completion.Task;
        }
        finally
        {
            Children.Remove(scrim);
            _layers.Remove(layer);
            IsVisible = _layers.Count > 0;
            if (_layers.Count > 0) _layers[^1].Scrim.Children[0].Focus();
        }
    }

    private sealed record Layer(Control Content, Grid Scrim, Action Cancel);
}
