using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class DetailsScreen : UserControl
{
    private readonly Action _onBack;

    public DetailsScreen(string title, string year, string rating, Action onBack)
    {
        InitializeComponent();
        _onBack = onBack;
        TitleValueText.Text = $"Tytuł: {title}";
        YearValueText.Text = $"Rok wydania: {year}";
        RatingValueText.Text = $"Ocena: {rating} / 10";
    }

    private void OnBackClick(object? sender, RoutedEventArgs e)
    {
        _onBack();
    }
}
