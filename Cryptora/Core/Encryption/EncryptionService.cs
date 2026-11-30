
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Cryptora.Core.Encryption
{
    public class EncryptionService
    {
        private const int KeySize = 32;
        private const int SaltSize = 16;
        private const int NonceSize = 12;
        private const int TagSize = 16;
        private const int Iterations = 600_000;

        private static readonly byte[] Magic =
            Encoding.ASCII.GetBytes("CRYP");

        private const byte Version = 1;

        public void EncryptFile(
            string inputPath,
            string outputPath,
            string password)
        {
            ValidateInputs(inputPath, outputPath, password);

            byte[] plaintext = File.ReadAllBytes(inputPath);
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);
            byte[] tag = new byte[TagSize];
            byte[] ciphertext = new byte[plaintext.Length];

            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                KeySize
            );

            byte[] header = CreateHeader(salt, nonce);

            try
            {
                using (var aes = new AesGcm(key, TagSize))
                {
                    aes.Encrypt(
                        nonce,
                        plaintext,
                        ciphertext,
                        tag,
                        header
                    );
                }

                using var stream = new FileStream(
                    outputPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None
                );

                stream.Write(header);
                stream.Write(tag);
                stream.Write(ciphertext);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(key);
                CryptographicOperations.ZeroMemory(plaintext);
                CryptographicOperations.ZeroMemory(ciphertext);
            }
        }

        public void DecryptFile(
            string inputPath,
            string outputPath,
            string password)
        {
            ValidateInputs(inputPath, outputPath, password);

            byte[] encryptedData = File.ReadAllBytes(inputPath);

            int headerSize = Magic.Length + 1 + SaltSize + NonceSize;
            int minimumSize = headerSize + TagSize;

            if (encryptedData.Length < minimumSize)
            {
                throw new InvalidDataException(
                    "Invalid or corrupted Cryptora file."
                );
            }

            if (!encryptedData.AsSpan(0, Magic.Length)
                .SequenceEqual(Magic))
            {
                throw new InvalidDataException(
                    "This is not a valid Cryptora file."
                );
            }

            if (encryptedData[Magic.Length] != Version)
            {
                throw new InvalidDataException(
                    "Unsupported file format version."
                );
            }

            byte[] header = encryptedData[..headerSize];

            byte[] salt = encryptedData[
                (Magic.Length + 1)..(Magic.Length + 1 + SaltSize)
            ];

            byte[] nonce = encryptedData[
                (Magic.Length + 1 + SaltSize)..headerSize
            ];

            byte[] tag = encryptedData[
                headerSize..(headerSize + TagSize)
            ];

            byte[] ciphertext = encryptedData[
                (headerSize + TagSize)..
            ];

            byte[] plaintext = new byte[ciphertext.Length];

            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                KeySize
            );

            try
            {
                using (var aes = new AesGcm(key, TagSize))
                {
                    aes.Decrypt(
                        nonce,
                        ciphertext,
                        tag,
                        plaintext,
                        header
                    );
                }

                using var stream = new FileStream(
                    outputPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None
                );

                stream.Write(plaintext);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(key);
                CryptographicOperations.ZeroMemory(plaintext);
                CryptographicOperations.ZeroMemory(encryptedData);
                CryptographicOperations.ZeroMemory(ciphertext);
            }
        }

        private static byte[] CreateHeader(
            byte[] salt,
            byte[] nonce)
        {
            byte[] header = new byte[
                Magic.Length + 1 + SaltSize + NonceSize
            ];

            Buffer.BlockCopy(
                Magic, 0, header, 0, Magic.Length
            );

            header[Magic.Length] = Version;

            Buffer.BlockCopy(
                salt, 0, header, Magic.Length + 1, SaltSize
            );

            Buffer.BlockCopy(
                nonce, 0, header,
                Magic.Length + 1 + SaltSize,
                NonceSize
            );

            return header;
        }

        private static void ValidateInputs(
            string inputPath,
            string outputPath,
            string password)
        {
            if (string.IsNullOrWhiteSpace(inputPath) ||
                !File.Exists(inputPath))
            {
                throw new FileNotFoundException(
                    "Input file was not found."
                );
            }

            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException(
                    "Output path cannot be empty."
                );
            }

            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentException(
                    "Password cannot be empty."
                );
            }

            string? outputDirectory =
                Path.GetDirectoryName(Path.GetFullPath(outputPath));

            if (string.IsNullOrWhiteSpace(outputDirectory) ||
                !Directory.Exists(outputDirectory))
            {
                throw new DirectoryNotFoundException(
                    "Output directory does not exist."
                );
            }
        }
    }
}
