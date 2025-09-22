using Microsoft.Extensions.Configuration;
using DotNetEnv;

namespace Encrypt_Decrypt.Config
{
    public class RsaKeyConfiguration
    {
        private readonly IConfiguration _configuration;

        public RsaKeyConfiguration()
        {
            // Load variables from .env file
            LoadEnvironmentVariables();

            // Configure the Configuration Builder
            var builder = new ConfigurationBuilder()
                .AddEnvironmentVariables();

            _configuration = builder.Build();
        }

        private void LoadEnvironmentVariables()
        {
            try
            {
                // Look for the .env file in the project root
                var projectRoot = GetProjectRoot();
                var envPath = Path.Combine(projectRoot, ".env");

                if (File.Exists(envPath))
                {
                    Env.Load(envPath);
                }
                else
                {
                    throw new FileNotFoundException($".env file not found at: {envPath}");
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error loading .env file: {ex.Message}", ex);
            }
        }

        private string GetProjectRoot()
        {
            // Navigate up until finding the .env file
            var currentDir = Directory.GetCurrentDirectory();
            var directory = new DirectoryInfo(currentDir);

            while (directory != null && !File.Exists(Path.Combine(directory.FullName, ".env")))
            {
                directory = directory.Parent;
            }

            if (directory == null)
            {
                // If not found, use the application's base directory
                return AppDomain.CurrentDomain.BaseDirectory;
            }

            return directory.FullName;
        }

        public string GetDevPublicKey()
        {
            var key = _configuration["RSA_DEV_PUBLIC_KEY"];
            if (string.IsNullOrEmpty(key))
            {
                throw new InvalidOperationException("Development public key not configured. Check the .env file.");
            }
            return key;
        }

        public string GetDevPrivateKey()
        {
            var key = _configuration["RSA_DEV_PRIVATE_KEY"];
            if (string.IsNullOrEmpty(key))
            {
                throw new InvalidOperationException("Development private key not configured. Check the .env file.");
            }
            return key;
        }

        public string GetProdPublicKey()
        {
            var key = _configuration["RSA_PROD_PUBLIC_KEY"];
            if (string.IsNullOrEmpty(key))
            {
                throw new InvalidOperationException("Production public key not configured. Check the .env file.");
            }
            return key;
        }

        public string GetProdPrivateKey()
        {
            var key = _configuration["RSA_PROD_PRIVATE_KEY"];
            if (string.IsNullOrEmpty(key))
            {
                throw new InvalidOperationException("Production private key not configured. Check the .env file.");
            }
            return key;
        }

        public (string publicKey, string privateKey) GetKeysByEnvironment(string environment)
        {
            return environment.ToLower() switch
            {
                "development" or "dev" => (GetDevPublicKey(), GetDevPrivateKey()),
                "production" or "prod" => (GetProdPublicKey(), GetProdPrivateKey()),
                _ => throw new ArgumentException($"Environment '{environment}' not recognized. Use 'Development' or 'Production'.")
            };
        }
    }
}