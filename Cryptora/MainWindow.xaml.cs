
using System;
using System.IO;
using System.Security.Cryptography;
using System.Windows;

using WpfMessageBox = System.Windows.MessageBox;
using WpfOpenFileDialog = Microsoft.Win32.OpenFileDialog;
using WpfSaveFileDialog = Microsoft.Win32.SaveFileDialog;
using Forms = System.Windows.Forms;

using Cryptora.Core.Encryption;

namespace Cryptora
{
    public partial class MainWindow : Window
    {
        private readonly EncryptionService _encryptionService;
        private readonly FolderEncryptionService _folderEncryptionService;

        public MainWindow()
        {
            InitializeComponent();

            _encryptionService = new EncryptionService();
            _folderEncryptionService = new FolderEncryptionService();

            UpdateInterface();
        }

        private bool IsEncrypting =>
            EncryptRadio.IsChecked == true ||
            EncryptFolderRadio.IsChecked == true;

        private bool IsFolderMode =>
            EncryptFolderRadio.IsChecked == true ||
            DecryptFolderRadio.IsChecked == true;

        private void Operation_Checked(
            object sender,
            RoutedEventArgs e)
        {
            UpdateInterface();
        }

        private void UpdateInterface()
        {
            if (ProcessButton == null ||
                EncryptRadio == null ||
                DecryptRadio == null ||
                EncryptFolderRadio == null ||
                DecryptFolderRadio == null ||
                SourcePathTextBox == null ||
                OutputPathTextBox == null ||
                StatusText == null)
            {
                return;
            }

            ProcessButton.Content = IsFolderMode
                ? (IsEncrypting ? "ENCRYPT FOLDER" : "DECRYPT FOLDER")
                : (IsEncrypting ? "ENCRYPT FILE" : "DECRYPT FILE");

            SourcePathTextBox.Clear();
            OutputPathTextBox.Clear();

            StatusText.Text = "Ready";
        }

        private void BrowseSource_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (IsFolderMode && IsEncrypting)
            {
                using var dialog = new Forms.FolderBrowserDialog
                {
                    Description = "Select a folder to encrypt",
                    UseDescriptionForTitle = true,
                    ShowNewFolderButton = false
                };

                if (dialog.ShowDialog() == Forms.DialogResult.OK)
                {
                    SourcePathTextBox.Text = dialog.SelectedPath;
                    OutputPathTextBox.Clear();
                    StatusText.Text = "Source folder selected.";
                }

                return;
            }

            var dialogFile = new WpfOpenFileDialog
            {
                Title = IsEncrypting
                    ? "Select a file to encrypt"
                    : "Select a Cryptora file",

                Filter = IsEncrypting
                    ? "All files (*.*)|*.*"
                    : "Cryptora files (*.cryptora)|*.cryptora",

                CheckFileExists = true
            };

            if (dialogFile.ShowDialog() == true)
            {
                SourcePathTextBox.Text = dialogFile.FileName;
                OutputPathTextBox.Clear();
                StatusText.Text = "Source file selected.";
            }
        }

        private void BrowseOutput_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SourcePathTextBox.Text))
            {
                WpfMessageBox.Show(
                    "Please select a source first.",
                    "Cryptora",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            if (IsFolderMode && !IsEncrypting)
            {
                using var dialog = new Forms.FolderBrowserDialog
                {
                    Description = "Select an empty destination folder",
                    UseDescriptionForTitle = true,
                    ShowNewFolderButton = true
                };

                if (dialog.ShowDialog() == Forms.DialogResult.OK)
                {
                    OutputPathTextBox.Text = dialog.SelectedPath;
                    StatusText.Text = "Destination folder selected.";
                }

                return;
            }

            string sourcePath = SourcePathTextBox.Text;

            string defaultName;

            if (IsFolderMode)
            {
                defaultName =
                    new DirectoryInfo(sourcePath).Name + ".cryptora";
            }
            else if (IsEncrypting)
            {
                defaultName =
                    Path.GetFileName(sourcePath) + ".cryptora";
            }
            else
            {
                string originalName=Path.GetFileName(sourcePath);
                if (originalName.EndsWith(".cryptora",StringComparison.OrdinalIgnoreCase))
                {
                    originalName = Path.GetFileNameWithoutExtension(originalName);
                }
                defaultName = originalName;
                
            }

            var saveDialog = new WpfSaveFileDialog
            {
                Title = "Choose output location",

                Filter = IsEncrypting
                    ? "Cryptora files (*.cryptora)|*.cryptora"
                    : "All files (*.*)|*.*",

                DefaultExt = IsEncrypting ? ".cryptora" : "",
                AddExtension = IsEncrypting,
                FileName = defaultName,
                OverwritePrompt = true
            };

            if (saveDialog.ShowDialog() == true)
            {
                OutputPathTextBox.Text = saveDialog.FileName;
                StatusText.Text = "Output location selected.";
            }
        }

        private void ProcessButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            string sourcePath = SourcePathTextBox.Text;
            string outputPath = OutputPathTextBox.Text;
            string password = PasswordInput.Password;

            if (string.IsNullOrWhiteSpace(sourcePath) ||
                string.IsNullOrWhiteSpace(outputPath))
            {
                WpfMessageBox.Show(
                    "Please select both source and output locations.",
                    "Cryptora",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                WpfMessageBox.Show(
                    "Please enter a password.",
                    "Cryptora",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            try
            {
                if (IsFolderMode && IsEncrypting)
                {
                    if (!Directory.Exists(sourcePath))
                    {
                        throw new DirectoryNotFoundException(
                            "Source folder does not exist."
                        );
                    }

                    if (Directory.Exists(outputPath))
                    {
                        throw new IOException(
                            "Choose a file path for the encrypted folder."
                        );
                    }
                }
                else if (IsFolderMode)
                {
                    if (!File.Exists(sourcePath))
                    {
                        throw new FileNotFoundException(
                            "Encrypted folder file was not found."
                        );
                    }

                    if (!Directory.Exists(outputPath))
                    {
                        throw new DirectoryNotFoundException(
                            "Destination folder does not exist."
                        );
                    }
                }
                else
                {
                    if (!File.Exists(sourcePath))
                    {
                        throw new FileNotFoundException(
                            "Source file does not exist."
                        );
                    }

                    if (string.Equals(
                        Path.GetFullPath(sourcePath),
                        Path.GetFullPath(outputPath),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new IOException(
                            "Source and output files cannot be the same."
                        );
                    }
                }

                if (!IsFolderMode && IsEncrypting &&
                    File.Exists(outputPath))
                {
                    if (string.Equals(
                        Path.GetFullPath(sourcePath),
                        Path.GetFullPath(outputPath),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new IOException(
                            "Source and output files cannot be the same."
                        );
                    }
                }

                ProcessButton.IsEnabled = false;
                StatusText.Text = "Processing...";

                if (IsFolderMode && IsEncrypting)
                {
                    _folderEncryptionService.EncryptFolder(
                        sourcePath,
                        outputPath,
                        password
                    );
                }
                else if (IsFolderMode)
                {
                    _folderEncryptionService.DecryptFolder(
                        sourcePath,
                        outputPath,
                        password
                    );
                }
                else if (IsEncrypting)
                {
                    _encryptionService.EncryptFile(
                        sourcePath,
                        outputPath,
                        password
                    );
                }
                else
                {
                    _encryptionService.DecryptFile(
                        sourcePath,
                        outputPath,
                        password
                    );
                }

                StatusText.Text = "Operation completed successfully!";

                WpfMessageBox.Show(
                    "Operation completed successfully!\n\nSaved to:\n"
                    + outputPath,
                    "Cryptora - Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            }
            catch (CryptographicException)
            {
                StatusText.Text = "Security verification failed.";

                WpfMessageBox.Show(
                    "Decryption failed. Check your password or file integrity.",
                    "Cryptora - Security Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
            catch (Exception ex)
            {
                StatusText.Text = "Operation failed.";

                WpfMessageBox.Show(
                    ex.Message,
                    "Cryptora - Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
            finally
            {
                ProcessButton.IsEnabled = true;
            }
        }
    }
}
