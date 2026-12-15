using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace T8.Editor.Views;

/// <summary>
/// Lays its child out at least <see cref="DesignWidth"/> x <see cref="DesignHeight"/> and shrinks it (never below
/// <see cref="MinScale"/>) to fit a smaller space, such as a phone screen. Pointer input follows the scaling.
/// </summary>
public sealed class ScaleToFit : Decorator
{
    public double DesignWidth { get; set; } = 1000;
    public double DesignHeight { get; set; } = 700;
    public double MinScale { get; set; } = .5;

    private readonly ScaleTransform _scale = new(1, 1);

    public ScaleToFit()
    {
        ClipToBounds = true;
        RenderTransformOrigin = RelativePoint.TopLeft;
    }

    private double ScaleFor(Size available)
    {
        if (double.IsInfinity(available.Width) || double.IsInfinity(available.Height)) return 1;
        return Math.Clamp(Math.Min(available.Width / DesignWidth, available.Height / DesignHeight), MinScale, 1);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var scale = ScaleFor(availableSize);
        Child?.Measure(new Size(availableSize.Width / scale, availableSize.Height / scale));
        return double.IsInfinity(availableSize.Width) || double.IsInfinity(availableSize.Height)
            ? (Child?.DesiredSize ?? default)
            : availableSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var scale = ScaleFor(finalSize);
        if (Child is { } child)
        {
            child.RenderTransformOrigin = RelativePoint.TopLeft;
            _scale.ScaleX = _scale.ScaleY = scale;
            child.RenderTransform = _scale;
            child.Arrange(new Rect(0, 0, finalSize.Width / scale, finalSize.Height / scale));
        }
        return finalSize;
    }
}
