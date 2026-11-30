
using System;
using System.IO;
using Cryptora.Core.Archive;

namespace Cryptora.Core.Encryption
{
    public class FolderEncryptionService
    {
        private readonly EncryptionService _encryptionService;
        private readonly FolderArchiveService _archiveService;

        public FolderEncryptionService()
        {
            _encryptionService = new EncryptionService();
            _archiveService = new FolderArchiveService();
        }

        public void EncryptFolder(
            string folderPath,
            string outputPath,
            string password)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException(
                    "Selected folder was not found."
                );
            }

            string? temporaryArchive = null;

            try
            {
                temporaryArchive = _archiveService.CreateArchive(
                    folderPath
                );

                _encryptionService.EncryptFile(
                    temporaryArchive,
                    outputPath,
                    password
                );
            }
            finally
            {
                if (temporaryArchive != null &&
                    File.Exists(temporaryArchive))
                {
                    File.Delete(temporaryArchive);
                }
            }
        }

        public void DecryptFolder(
            string encryptedPath,
            string destinationPath,
            string password)
        {
            if (!File.Exists(encryptedPath))
            {
                throw new FileNotFoundException(
                    "Encrypted folder file was not found."
                );
            }

            if (string.IsNullOrWhiteSpace(destinationPath))
            {
                throw new ArgumentException(
                    "Destination path cannot be empty."
                );
            }

            string temporaryArchive = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString("N") + ".zip"
            );

            try
            {
                _encryptionService.DecryptFile(
                    encryptedPath,
                    temporaryArchive,
                    password
                );

                _archiveService.ExtractArchive(
                    temporaryArchive,
                    destinationPath
                );
            }
            finally
            {
                if (File.Exists(temporaryArchive))
                {
                    File.Delete(temporaryArchive);
                }
            }
        }
    }
}
