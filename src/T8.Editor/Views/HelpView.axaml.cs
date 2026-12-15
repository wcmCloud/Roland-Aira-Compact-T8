using Avalonia.Controls;
using Avalonia.Interactivity;
using T8.Editor.Help;

namespace T8.Editor.Views;

/// <summary>The help's content: a searchable list of the help topics (docs/help) and the chosen one.</summary>
public partial class HelpView : UserControl
{
    public HelpView()
    {
        InitializeComponent();
        TopicList.SelectionChanged += (_, _) =>
        {
            if (TopicList.SelectedItem is HelpTopic topic)
            {
                TopicTitle.Text = topic.Title.ToUpperInvariant();
                TopicText.Markdown = topic.Markdown;
                TopicScroller.Offset = default;
            }
        };
        SearchBox.TextChanged += (_, _) => Filter(SearchBox.Text);
        Filter(null);
    }

    /// <summary>The topic shown now.</summary>
    public HelpTopic? ShownTopic => TopicList.SelectedItem as HelpTopic;

    /// <summary>Raised by the Close button.</summary>
    public event Action? CloseRequested;

    public void ShowTopic(string? topic)
    {
        if (!string.IsNullOrEmpty(SearchBox.Text))
        {
            SearchBox.Text = "";
            Filter(null);
        }
        TopicList.SelectedItem = HelpContent.Topic(topic);
    }

    /// <summary>Lists the topics matching the search; keeps the shown one if it still matches.</summary>
    public void Filter(string? query)
    {
        var shown = ShownTopic;
        var topics = HelpContent.Search(query);
        TopicList.ItemsSource = topics;
        NoResultsText.IsVisible = topics.Count == 0;
        TopicList.SelectedItem = shown is not null && topics.Contains(shown) ? shown : topics.FirstOrDefault();
    }

    private void OnClose(object? sender, RoutedEventArgs e) => CloseRequested?.Invoke();

    private void OnOnlineGuide(object? sender, RoutedEventArgs e) => UrlLauncher.Open(this, AppInfo.Website + "#readme");
}
