using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class MainWindow : Window
{
    private readonly List<string[]> _items = new();
    private const string DataFilePath = "dane/pozycje.txt";

    public MainWindow()
    {
        InitializeComponent();
        LoadItems();
    }

    private void LoadItems()
    {
        _items.Clear();
        var displayLines = new List<string>();
        if (File.Exists(DataFilePath))
        {
            ParseLines(File.ReadAllLines(DataFilePath, Encoding.UTF8), displayLines);
        }

        ItemsListBox.ItemsSource = displayLines.ToArray();
    }

    private void ParseLines(string[] lines, List<string> displayLines)
    {
        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split(';');
            if (parts.Length >= 3)
            {
                _items.Add(parts);
                displayLines.Add($"{parts[0]} ({parts[1]}) — ocena: {parts[2]}/10");
            }
        }
    }

    private void ShowListScreen()
    {
        SubScreenHost.Content = null;
        SubScreenHost.IsVisible = false;
        ListScreenPanel.IsVisible = true;
        InfoText.Text = "";
    }

    private void ShowSubScreen(UserControl screen)
    {
        ListScreenPanel.IsVisible = false;
        SubScreenHost.Content = screen;
        SubScreenHost.IsVisible = true;
    }

    private void OnDetailsClick(object? sender, RoutedEventArgs e)
    {
        int index = ItemsListBox.SelectedIndex;
        if (index < 0 || index >= _items.Count)
        {
            InfoText.Text = "Wybierz najpierw pozycję z listy.";
            return;
        }

        string[] item = _items[index];
        ShowSubScreen(new DetailsScreen(item[0], item[1], item[2], ShowListScreen));
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        ShowSubScreen(new AddItemScreen(SaveNewItem, ShowListScreen));
    }

    private void OnCountClick(object? sender, RoutedEventArgs e)
    {
        var lines = File.ReadAllLines("dane/pozycje.txt");
        CountText.Text = $"Pozycji w pliku: {lines.Length}";
    }

    private void SaveNewItem(string title, string year, string rating)
    {
        Directory.CreateDirectory("dane");
        string entry = $"{title};{year};{rating}\n";
        File.AppendAllText(DataFilePath, entry, new UTF8Encoding(false));
        LoadItems();
        ShowListScreen();
    }
}
