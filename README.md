# 🔐 Cryptora

### Secure File & Folder Encryption for Windows

![Platform](https://img.shields.io/badge/Platform-Windows-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Language](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![Framework](https://img.shields.io/badge/Framework-WPF-68217A?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-blue?style=for-the-badge)

![Encryption](https://img.shields.io/badge/Encryption-AES--256--GCM-45C49A?style=flat-square)
![Key Derivation](https://img.shields.io/badge/Key%20Derivation-PBKDF2--SHA256-45C49A?style=flat-square)
![Purpose](https://img.shields.io/badge/Purpose-Educational-orange?style=flat-square)

---

## 📖 About Cryptora

**Cryptora** is a Windows desktop application designed for secure file and folder encryption.

Built with **C#, .NET 8 and WPF**, the application provides a simple and modern graphical interface for encrypting and decrypting files and folders.

Cryptora uses **AES-256-GCM** for authenticated encryption and **PBKDF2-SHA256** for password-based key derivation.

> 🎓 **Educational Project**
>
> Cryptora was developed primarily as a personal learning project to explore practical cryptography, secure file handling, C# development and Windows desktop application architecture.

The main goal is to understand how modern cryptographic concepts can be implemented in a practical desktop application.

---

### 🔒 Protect your files. Understand the technology. Learn by building.

---

## ✨ Features

Cryptora provides a collection of features designed to make file and folder encryption simple and accessible.

| Feature | Description |
|---|---|
| 🔒 File Encryption | Encrypt individual files using AES-256-GCM. |
| 🔓 File Decryption | Decrypt previously encrypted files using the correct password. |
| 📁 Folder Encryption | Compress and encrypt entire folders. |
| 📂 Folder Decryption | Decrypt and extract encrypted folder archives. |
| 🔑 Password-Based Encryption | Derive encryption keys from user-provided passwords using PBKDF2-SHA256. |
| 🛡️ Data Integrity | Detect unauthorized modifications through AES-GCM authentication. |
| 🎨 Modern Interface | Dark-themed WPF interface with a clean and minimal design. |
| 📦 Custom File Format | Store encrypted data using a custom Cryptora header and version identifier. |

### ⚡ Main Operations

- **Encrypt File** — Protect individual files with password-based encryption.
- **Decrypt File** — Restore encrypted files using the correct password.
- **Encrypt Folder** — Archive and encrypt an entire folder.
- **Decrypt Folder** — Decrypt an archive and extract its contents.

---

### 🛡️ Privacy Through Encryption
Cryptora aims to demonstrate how modern cryptographic algorithms can be integrated into everyday file management workflows.

---

## 🔐 Cryptographic Design

Cryptora uses modern cryptographic algorithms provided by the .NET framework to demonstrate password-based file encryption.

### AES-256-GCM

Cryptora uses AES-GCM (Advanced Encryption Standard - Galois/Counter Mode) for authenticated encryption.

Key characteristics:

- 256-bit encryption key.
- 96-bit nonce.
- 128-bit authentication tag.
- Authenticated encryption with associated data (AAD).
- Integrity verification during decryption.

AES-GCM provides both confidentiality and authentication, helping detect unauthorized modifications to encrypted data.

### PBKDF2-SHA256

The encryption key is derived from the user's password using PBKDF2.

| Parameter | Value |
|---|---|
| Key Derivation Algorithm | PBKDF2 |
| Hash Function | SHA-256 |
| Iterations | 600,000 |
| Salt Size | 16 bytes |
| Derived Key Size | 32 bytes |

A randomly generated salt is used for each encryption operation.

### Cryptographic Randomness

Cryptographically secure random values are generated using .NET's `RandomNumberGenerator`.

Each encryption operation generates:

- A new random salt.
- A new random nonce.

### Encrypted File Format

Cryptora uses a custom binary file format to store encrypted data.

| Component | Size |
|---|---:|
| Magic Identifier (`CRYP`) | 4 bytes |
| Format Version | 1 byte |
| Salt | 16 bytes |
| Nonce | 12 bytes |
| Authentication Tag | 16 bytes |
| Ciphertext | Variable |

The header is authenticated as Additional Authenticated Data (AAD) during encryption and decryption.

This allows Cryptora to identify its encrypted files and verify their integrity.

---

### 🔒 Security by Design

The project demonstrates the practical use of authenticated encryption, password-based key derivation and cryptographically secure random number generation.

---

## 🛠️ Technology Stack

Cryptora is built using modern Microsoft technologies and .NET cryptographic libraries.

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 8 | Application framework |
| WPF | Windows desktop application interface |
| XAML | User interface design and layout |
| AES-256-GCM | Authenticated encryption |
| PBKDF2-SHA256 | Password-based key derivation |
| System.IO | File and directory operations |
| System.IO.Compression | ZIP archive creation and extraction |
| RandomNumberGenerator | Cryptographically secure random values |

---

## 🏗️ Project Architecture

Cryptora follows a service-based structure to separate core operations from the graphical user interface.

### Core Services

| Component | Responsibility |
|---|---|
| FolderArchiveService | Handles folder compression and archive extraction. |
| EncryptionService | Handles individual file encryption and decryption. |
| FolderEncryptionService | Combines archive operations with encryption and decryption workflows. |
| MainWindow | Manages the graphical interface and user interactions. |

### Design Approach

The project separates responsibilities into dedicated classes.

This approach helps with:

- Code organization and readability.
- Separation of user interface and business logic.
- Easier maintenance.
- Reusability of core services.
- Understanding service-based application architecture.

---

### 💡 Development Philosophy

Cryptora was designed as a practical learning experience, focusing on clean code organization, modern cryptographic APIs and desktop application development.

---

## 📂 Project Structure

The project is organized into separate directories and service classes to keep the codebase clean, readable and maintainable.

    Cryptora/
    │
    ├── cryptora.sln
    │
    └── Cryptora/
        │
        ├── Core/
        │   │
        │   ├── Archive/
        │   │   └── FolderArchiveService.cs
        │   │
        │   └── Encryption/
        │       ├── EncryptionService.cs
        │       └── FolderEncryptionService.cs
        │
        ├── App.xaml
        ├── App.xaml.cs
        ├── AssemblyInfo.cs
        ├── Cryptora.csproj
        ├── MainWindow.xaml
        └── MainWindow.xaml.cs

---

### 🏗️ Architecture Overview

- **Archive:** Handles folder compression and extraction.
- **Encryption:** Contains file and folder encryption services.
- **App.xaml:** Defines application-level resources and startup configuration.
- **MainWindow:** Contains the main graphical interface.
- **Cryptora.csproj:** Defines project settings and dependencies.
- **cryptora.sln:** Visual Studio solution file.

---

## 📥 Installation

Follow these steps to download, build and run Cryptora locally.

### Prerequisites

Make sure the following requirements are installed:

- Windows 10 or Windows 11.
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- [Visual Studio 2022](https://visualstudio.microsoft.com/).
- .NET desktop development workload in Visual Studio.

### Step 1 — Clone the Repository

Open a terminal and execute:

```bash
git clone https://github.com/quantum-root/Cryptora.git
```

### Step 2 — Navigate to the Project

```bash
cd Cryptora
```

### Step 3 — Open the Solution

Open `cryptora.sln` in Visual Studio 2022.

### Step 4 — Restore Dependencies

```bash
dotnet restore
```

### Step 5 — Build the Application

```bash
dotnet build
```

### Step 6 — Run Cryptora

```bash
dotnet run --project Cryptora/Cryptora.csproj
```

---

## 🎓 Educational Purpose

Cryptora was developed primarily as a personal learning project to explore practical cryptography and software development.

The project focuses on understanding and practicing:

- Symmetric encryption concepts.
- Authenticated encryption using AES-GCM.
- Password-based key derivation.
- Cryptographically secure random number generation.
- Binary file formats.
- File and directory operations in C#.
- ZIP archive creation and extraction.
- WPF and XAML desktop application development.
- Service-based application architecture.
- Secure coding practices.

Cryptora is intended to demonstrate practical implementation concepts and support learning through hands-on development.

---

## ⚠️ Security Disclaimer

**Cryptora is an educational project and has not undergone an independent security audit.**

Although the application uses established cryptographic algorithms, the complete implementation should not be considered production-ready security software.

Please keep the following points in mind:

- Always maintain backups of important files before encryption.
- Losing the encryption password means the encrypted data cannot be recovered through the application.
- Test the application with non-important files before using it with valuable data.
- Do not rely on Cryptora as the only protection for sensitive or critical information.
- Temporary file deletion does not guarantee secure erasure.
- Large files may require significant memory because the current implementation reads file contents into memory.

Use the application at your own risk.

---

## 🛣️ Future Improvements

Potential improvements for future versions:

- [ ] Asynchronous encryption and decryption.
- [ ] Streaming support for large files.
- [ ] Improved temporary file protection.
- [ ] Additional input and output path validation.
- [ ] Improved error handling and logging.
- [ ] Encryption progress indicators.
- [ ] Unit and integration tests.
- [ ] Additional security testing.
- [ ] Improved accessibility and user experience.

---

## 📄 License

Cryptora is licensed under the [MIT License](LICENSE).

You are free to use, modify and distribute this software under the terms of the license.

See the [LICENSE](LICENSE) file for the full license text.
