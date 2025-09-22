# 🔐 Encrypt-Decrypt RSA

![.NET](https://img.shields.io/badge/.NET-6.0-512BD4?style=flat-square&logo=dotnet)
![Windows Fo## 🔧 Project Structure

````
Encrypt-Decrypt/
├── 📁 Encrypt-Decrypt/
│   ├── 📁 Config/
│   │   └── 📄 RsaKeyConfiguration.cs # Key management
│   ├── 📄 Form1.cs              # Main interface
│   ├── 📄 Form1.Designer.cs     # Interface designer
│   ├── 📄 Program.cs            # Entry point
│   ├── 📄 Encrypt-Decrypt.csproj # Project configuration
│   └── 🖼️ cript.ico             # Application icon
├── 📄 README.md
├── 📄 .gitignore                # Git exclusions
├── 📄 .env                      # Environment variables (DO NOT commit)
└── 📄 .env.example              # Configuration example
```shields.io/badge/Windows%20Forms-Application-blue?style=flat-square)
![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)

A Windows Forms application for data encryption and decryption using RSA algorithms with support for development and production environments.

## 🚀 Features

- ✅ **RSA Encryption**: Encrypts data using RSA public keys
- ✅ **RSA Decryption**: Decrypts data using RSA private keys
- ✅ **Multi-environment**: Support for separate development and production keys
- ✅ **User-Friendly Interface**: Simple and intuitive Windows Forms interface
- ✅ **Data Validation**: Automatic data validation before encryption/decryption

## 🛠️ Technologies

- **Framework**: .NET 6.0
- **Interface**: Windows Forms
- **Encryption**: RSA with OAEP SHA256 padding
- **Key Format**: PEM (public) and XML (private)

## 📋 Prerequisites

- Windows 10/11
- .NET 6.0 Runtime or higher
- Visual Studio 2022 (for development)

## ⚠️ Security Setup (IMPORTANT)

Before using the application, you must configure the RSA keys:

1. **Copy the example file**:

   ```bash
   copy .env.example .env
````

2. **Configure your RSA keys** in the `.env` file:

   - Replace the placeholders with your actual keys
   - Use tools like OpenSSL to generate secure RSA keys
   - **NEVER commit the .env file to version control**

3. **Example of key generation with OpenSSL**:

   ```bash
   # Generate private key
   openssl genpkey -algorithm RSA -out private_key.pem -pkcs8 -aes256

   # Extract public key
   openssl rsa -pubout -in private_key.pem -out public_key.pem
   ```

## 🚧 Installation

### Via Release (Recommended)

1. Download the latest version from the [Releases](../../releases) tab
2. Extract the ZIP file
3. Run `RSA-Key-Lecard.exe`

### Manual Compilation

```bash
# Clone the repository
git clone https://github.com/your-username/Encrypt-Decrypt.git

# Enter the directory
cd Encrypt-Decrypt

# Build the project
dotnet build --configuration Release

# Run
dotnet run --project Encrypt-Decrypt
```

## 💡 How to Use

### Encrypt Data

1. Select the environment (Development/Production)
2. Choose "Encrypt" from the dropdown
3. Type the text in the input field
4. Click "Process"
5. The encrypted text will appear in the output field

### Decrypt Data

1. Select the correct environment used for encryption
2. Choose "Decrypt" from the dropdown
3. Paste the encrypted text in the input field
4. Click "Process"
5. The original text will appear in the output field

## ✅ Security Implemented

> **✅ SAFE TO USE**: RSA keys are now loaded via environment variables
>
> **✅ PRODUCTION READY**: Following security best practices## 🗺️ Improvement Roadmap

### ✅ CRITICAL - IMPLEMENTED

- [x] **Remove hardcoded keys from code**
- [x] **Implement environment variables system (.env)**
- [x] **Add .gitignore file to protect keys**
- [x] **Configure secure key storage**

### 🟡 IMPORTANT - Next Versions

- [ ] **Standardize key format (PEM only)**
- [x] **Improve exception handling**
- [x] **Add operation logging**
- [x] **Implement robust input validation**

### 🟢 ENHANCEMENTS - Future

- [x] **Internationalize interface (EN/PT)**
- [ ] **Add visual themes**
- [ ] **Implement operation history**
- [ ] **Add unit tests**
- [ ] **Create API documentation**

## 🔧 Estrutura do Projeto

```
Encrypt-Decrypt/
├── 📁 Encrypt-Decrypt/
│   ├── 📁 Config/
│   │   └── 📄 RsaKeyConfiguration.cs # Key management
│   ├── 📄 Form1.cs              # Main interface
│   ├── 📄 Form1.Designer.cs     # Interface designer
│   ├── 📄 Program.cs            # Entry point
│   ├── 📄 Encrypt-Decrypt.csproj # Project configuration
│   └── 🖼️ cript.ico             # Application icon
├── 📄 README.md
├── 📄 .gitignore                # Git Exclusions
├── 📄 .env                      # Environment variables
└── 📄 .env.example              # Configuration example
```

## 🤝 Contributing

1. Fork the project
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 Changelog

### v2.0.0 (Current - Secure)

- ✅ **SECURITY**: RSA keys via environment variables
- ✅ **SECURITY**: .gitignore file implemented
- ✅ **QUALITY**: Improved exception handling
- ✅ **QUALITY**: Robust input validation
- ✅ **STRUCTURE**: Configuration organized in separate classes
- ✅ **I18N**: Full English internationalization

### v1.0.0 (Deprecated)

- ✅ Basic RSA encryption/decryption implementation
- ✅ Functional Windows Forms interface
- ✅ Support for dev/prod environments
- ❌ **INSECURE**: Hardcoded keys (fixed in v2.0.0)

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👨‍💻 Author

**Carlos Henrique**

- GitHub: [@CarlosHp1996](https://github.com/CarlosHp1996)
- LinkedIn: [/carloshpsantos17](https://www.linkedin.com/in/carloshpsantos17/)

## ⭐ Acknowledgments

- .NET Community for excellent documentation
- Microsoft for the Windows Forms platform
- All contributors who helped improve this project

---

<div align="center">
  <p>⭐ If this project helped you, consider giving it a star!</p>
  <p>🐛 Found a bug? <a href="../../issues">Report it here</a></p>
  <p>💡 Have an idea? <a href="../../discussions">Share with us</a></p>
</div>
