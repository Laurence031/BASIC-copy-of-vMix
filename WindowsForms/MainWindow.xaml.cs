using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LibVLCSharp.Shared;
using VlcMediaPlayer = LibVLCSharp.Shared.MediaPlayer;
using Microsoft.Win32;
using VlcMedia = LibVLCSharp.Shared.Media;
using System.IO;


namespace VMIXAPP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly LibVLC _libVlc;
        private readonly VlcMediaPlayer _previewPlayer;
        private readonly VlcMediaPlayer _programPlayer;
        private VlcMedia? _previewMedia;
        public MainWindow()
        {
            InitializeComponent();
            _libVlc = new LibVLC();

            _previewPlayer = new VlcMediaPlayer(_libVlc);
            _programPlayer = new VlcMediaPlayer(_libVlc);

            PreviewVideoView.MediaPlayer = _previewPlayer;
            ProgramVideoView.MediaPlayer = _programPlayer;
        }
        private void AddInputButton_Click(object sender, RoutedEventArgs e)
        {
            var inputWindow = new Windowaddinput
            {
                Owner = this
            };

            inputWindow.ShowDialog();
        }

        private void OpenPreviewButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Video Files|*.mp4;*.avi;*.mkv;*.mov;*.wmv|All Files|*.*";
            if (dialog.ShowDialog() == true)
            {
                _previewMedia?.Dispose();
                _previewMedia = new VlcMedia(_libVlc, dialog.FileName, FromType.FromPath);
                _previewPlayer.Media = _previewMedia;
                _previewPlayer.Play();
            }

        }
        private void OpenFile_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select a video file",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp|Video Files|*.mp4;*.avi;*.mkv;*.mov;*.wmv|All Files|*.*"
            };

            //para ma open na ang file dialog
            if (dialog.ShowDialog() == true)
            {
                string selectedFilePath = dialog.FileName;
                // Do something with the selected file path
                MessageBox.Show($"Selected file: {selectedFilePath}");
            }
        }
    }
}