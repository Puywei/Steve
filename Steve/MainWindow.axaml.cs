using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Net;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace Steve;

public partial class MainWindow : Window
{
    public TabStripItem SelectedTabStripItem { get; set; } = null;
    public ObservableCollection<LogTabEntry> TabEntries { get; set; } = new ObservableCollection<LogTabEntry>();
    
    public MainWindow()
    {
        InitializeComponent();
    }


    private async void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        TopLevel topLevel = TopLevel.GetTopLevel(this);
        IReadOnlyList<IStorageFile> logFiles = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select a file",
            AllowMultiple = true
        });

        foreach (IStorageFile logfile in logFiles)
        {
            FileInfo fileInfo = new FileInfo(logfile.Path.AbsolutePath);

            if (ExtensionHandler.CheckExtensionBlocked(fileInfo.Extension))
            {
                Console.WriteLine($"Extension {fileInfo.Extension} blocked!");
                continue;
            }
            
            Console.WriteLine($"logfileName: {logfile.Name}, Path: {logfile.Path}, Extension: {fileInfo.Extension}");
            // LogData.Text = File.ReadAllText(logfile.Path.LocalPath);
            
            this.TabEntries.Add(new LogTabEntry()
            {
                Header = fileInfo.Name,
                Text = File.ReadAllText(logfile.Path.LocalPath)
            });
        }

        int a = 0;
    }
}