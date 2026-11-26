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
        if (!File.Exists(DataFilePath))
        {
            ItemsListBox.ItemsSource = displayLines.ToArray();
            return;
        }

        foreach (string line in File.ReadAllLines(DataFilePath, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split(';');
            if (parts.Length >= 3)
            {
                _items.Add(parts);
                displayLines.Add($"{parts[0]} ({parts[1]}) — ocena: {parts[2]}/10");
            }
        }

        ItemsListBox.ItemsSource = displayLines.ToArray();
    }

    private void OnDetailsClick(object? sender, RoutedEventArgs e)
    {
        InfoText.Text = "Ekran szczegółów jeszcze nie jest gotowy.";
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        InfoText.Text = "Formularz dodawania jeszcze nie jest gotowy.";
    }
}
