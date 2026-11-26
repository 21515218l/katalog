using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class AddItemScreen : UserControl
{
    private readonly Action<string, string, string> _onSave;
    private readonly Action _onCancel;

    public AddItemScreen(Action<string, string, string> onSave, Action onCancel)
    {
        InitializeComponent();
        _onSave = onSave;
        _onCancel = onCancel;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        string title = TitleBox.Text?.Trim().Replace(";", ",") ?? "";
        string year = YearBox.Text?.Trim() ?? "";
        string rating = RatingBox.Text?.Trim() ?? "";

        if (!ValidateFields(title, year, rating))
        {
            return;
        }

        _onSave(title, year, rating);
    }

    private bool ValidateFields(string title, string year, string rating)
    {
        if (string.IsNullOrWhiteSpace(title) || !int.TryParse(year, out _) || !int.TryParse(rating, out int r) || r < 1 || r > 10)
        {
            ErrorText.Text = "Podaj tytuł, poprawny rok oraz ocenę od 1 do 10.";
            return false;
        }

        return true;
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        _onCancel();
    }
}
