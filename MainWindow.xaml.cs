using System;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace JsonFormatterApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    this.Loaded += MainWindow_Loaded;
    }
    
    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        bool isDark = Properties.Settings.Default.IsDarkTheme;
        btnTheme.IsChecked = isDark;
        ApplyTheme(isDark);
    }

    private void ApplyTheme(bool isDark)
    {
        var appResources = Application.Current.Resources;
        var dict = new ResourceDictionary();
        dict.Source = new Uri($"Themes/{(isDark ? "Dark" : "Light")}Theme.xaml", UriKind.Relative);
        appResources.MergedDictionaries[0] = dict;

        btnTheme.Content = isDark ? "☀️ Светлая" : "🌑 Тёмная";
    }

    private void BtnTheme_Click(object sender, RoutedEventArgs e)
    {
        bool isDark = btnTheme.IsChecked == true;
        Properties.Settings.Default.IsDarkTheme = isDark;
        Properties.Settings.Default.Save();
        ApplyTheme(isDark);
        ShowStatus(isDark ? "Тёмная тема включена." : "Светлая тема включена.", false);
    }

    private void BtnFormat_Click(object sender, RoutedEventArgs e)
    {
        string input = txtInput.Text.Trim();
        if (string.IsNullOrEmpty(input))
        {
            ShowStatus("Ошибка: пустой ввод.", true);
            return;
        }

        try
        {
            using var doc = JsonDocument.Parse(input);
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string formatted = JsonSerializer.Serialize(doc.RootElement, options);
            txtOutput.Text = formatted;
            ShowStatus("JSON успешно отформатирован.", false);
        }
        catch (JsonException ex)
        {
            txtOutput.Text = "";
            ShowStatus($"Ошибка JSON: {ex.Message}", true);
        }
    }

    private void BtnClear_Click(object sender, RoutedEventArgs e)
    {
        txtInput.Text = "";
        txtOutput.Text = "";
        ShowStatus("Поля очищены.", false);
    }

    private void BtnCopy_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(txtOutput.Text))
        {
            Clipboard.SetText(txtOutput.Text);
            ShowStatus("Результат скопирован в буфер обмена!", false);
        }
        else
        {
            ShowStatus("Нечего копировать.", true);
        }
    }

    private void ShowStatus(string message, bool isError)
    {
        txtStatus.Text = message;
        txtStatus.Foreground = isError ? 
            System.Windows.Media.Brushes.Red : 
            System.Windows.Media.Brushes.Gray;
    }
}