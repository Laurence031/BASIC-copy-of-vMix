using LibVLCSharp.Shared;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VlcMedia = LibVLCSharp.Shared.Media;
using VlcMediaPlayer = LibVLCSharp.Shared.MediaPlayer;
using System.IO;

namespace VMIXAPP
{
    /// <summary>
    /// Interaction logic for Windowaddinput.xaml
    /// </summary>
    public partial class Windowaddinput : Window
    {
        
        private readonly ObservableCollection<string> _recentFiles = new();
        public Windowaddinput()
        {
            InitializeComponent();
            RecentFilesListBox.ItemsSource = _recentFiles;


        }

        private void CategoryButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in CategoryButtonsPanel.Children)
            {
                if (item is Button categoryButton)
                {
                    categoryButton.Background = Brushes.Transparent;
                }
            }

            if (sender is Button selectedButton)
            {
                selectedButton.Background = new SolidColorBrush(Color.FromRgb(8, 122, 18));
            }
        }

        private void BrowseFile_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select a file",
                Filter = "Video files (*.mp4;*.mov;*.mkv)|*.mp4;*.mov;*.mkv|All files (*.*)|*.*"
            };


            if (dialog.ShowDialog(this) != true)
                return;

            VideoPathTextBox.Text = dialog.FileName;

            if (!_recentFiles.Contains(dialog.FileName))
                _recentFiles.Insert(0, dialog.FileName);
        }
        private void RecentFilesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RecentFilesListBox.SelectedItem is string path)
                VideoPathTextBox.Text = path;
        }
        public string? SelectedFilePath { get; private set; }

        private void OKFORBrowseFile_Click(object sender, RoutedEventArgs e)
        {
            string path = VideoPathTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                MessageBox.Show(
                    "Pumili muna ng valid na video file.",
                    "Walang napiling video",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            SelectedFilePath = path;
            DialogResult = true;
        }

        private void CANCELFORBrowseFile_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
