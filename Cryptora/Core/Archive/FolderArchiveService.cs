
using System;
using System.IO;
using System.IO.Compression;

namespace Cryptora.Core.Archive
{
    public class FolderArchiveService
    {
        public string CreateArchive(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException(
                    "Selected folder was not found."
                );
            }

            string temporaryArchive = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString("N") + ".zip"
            );

            try
            {
                ZipFile.CreateFromDirectory(
                    folderPath,
                    temporaryArchive,
                    CompressionLevel.Optimal,
                    true
                );

                return temporaryArchive;
            }
            catch
            {
                if (File.Exists(temporaryArchive))
                {
                    File.Delete(temporaryArchive);
                }

                throw;
            }
        }

        public void ExtractArchive(
            string archivePath,
            string destinationPath)
        {
            if (!File.Exists(archivePath))
            {
                throw new FileNotFoundException(
                    "Archive file was not found."
                );
            }

            if (string.IsNullOrWhiteSpace(destinationPath))
            {
                throw new ArgumentException(
                    "Destination path cannot be empty."
                );
            }

            if (Directory.Exists(destinationPath) &&
                Directory.GetFileSystemEntries(destinationPath).Length > 0)
            {
                throw new IOException(
                    "Destination folder must be empty."
                );
            }

            Directory.CreateDirectory(destinationPath);

            string fullDestination = Path.GetFullPath(destinationPath);

            using (ZipArchive archive = ZipFile.OpenRead(archivePath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    string destinationFile = Path.GetFullPath(
                        Path.Combine(fullDestination, entry.FullName)
                    );

                    string relativePath = Path.GetRelativePath(
                        fullDestination,
                        destinationFile
                    );

                    if (Path.IsPathRooted(relativePath) ||
                        relativePath == ".." ||
                        relativePath.StartsWith(
                            ".." + Path.DirectorySeparatorChar,
                            StringComparison.Ordinal
                        ) ||
                        relativePath.StartsWith(
                            ".." + Path.AltDirectorySeparatorChar,
                            StringComparison.Ordinal
                        ))
                    {
                        throw new InvalidDataException(
                            "Invalid archive entry detected."
                        );
                    }
                }
            }

            ZipFile.ExtractToDirectory(
                archivePath,
                fullDestination,
                true
            );
        }
    }
}
