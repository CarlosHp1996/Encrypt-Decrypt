using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Encrypt_Decrypt.Config;

namespace Encrypt_Decrypt
{
    public partial class Form1 : Form
    {
        private readonly RsaKeyConfiguration _keyConfig;

        public Form1()
        {
            InitializeComponent();
            _keyConfig = new RsaKeyConfiguration();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Text = "Development";
            comboBox2.Text = "Encrypt";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedEnvironment = comboBox1.Text;
                var operation = comboBox2.Text;
                var inputText = richTextBox2.Text.Trim();

                if (string.IsNullOrEmpty(inputText))
                {
                    MessageBox.Show("Please enter the text to process.", "Invalid Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var (publicKey, privateKey) = _keyConfig.GetKeysByEnvironment(selectedEnvironment);

                if (operation == "Encrypt")
                {
                    if (!IsValidForEncryption(inputText, publicKey))
                    {
                        MessageBox.Show("The value for encryption is not valid!\n\n " +
                            "You cannot encrypt an already encrypted value or vice versa. \n\n " +
                            "Select the 'Decrypt' option instead.",
                            "Encryption Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var encrypted = Encrypt(inputText, publicKey);
                    richTextBox1.Text = encrypted;
                }
                else
                {
                    if (!IsValidForDecryption(inputText, privateKey))
                    {
                        MessageBox.Show("The value for decryption is not valid!\n\n " +
                            "You cannot decrypt an already decrypted value or vice versa.\n\n " +
                            "Check if you are using the correct environment (Development/Production).",
                            "Decryption Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var decrypted = Decrypt(inputText, privateKey);
                    richTextBox1.Text = decrypted;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during operation: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static string SummarizeText(string text, int maxLength)
        {
            if (text.Length > maxLength)
            {
                return text.Substring(0, maxLength) + "...";
            }

            return text;
        }

        public static string Encrypt(string data, string environmentKey)
        {
            // Create an instance of RSA implementation
            using var rsa = RSA.Create();
            // Import the public key
            rsa.ImportFromPem(environmentKey);

            // Convert data to byte array and encrypt it
            var dataBytes = Encoding.UTF8.GetBytes(data);
            var encryptedBytes = rsa.Encrypt(dataBytes, RSAEncryptionPadding.OaepSHA256);

            // Convert encrypted byte array to base64 string and return it
            return Convert.ToBase64String(encryptedBytes);
        }

        public static string Decrypt(string hash, string environmentKey)
        {

            byte[] encrypted = Convert.FromBase64String(hash);
            byte[] decrypted = Decrypt(environmentKey, encrypted);
            var decryptedString = Encoding.UTF8.GetString(decrypted);
            return decryptedString;
        }

        static public byte[] Decrypt(string privateKeyXML, byte[] encrypted)
        {
            var DEFAULT_PADDING = RSAEncryptionPadding.OaepSHA256;
            using var rsa = RSA.Create(2048);
            rsa.FromXmlString(privateKeyXML);
            return rsa.Decrypt(encrypted, DEFAULT_PADDING);
        }

        public static bool IsValidForEncryption(string plainText, string publicKey)
        {
            try
            {
                // Try to encrypt a simple text for validation
                Encrypt(plainText, publicKey);
                return true;
            }
            catch (CryptographicException ex)
            {
                // Specific log for cryptography errors
                System.Diagnostics.Debug.WriteLine($"Cryptography error: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                // Log for other errors
                System.Diagnostics.Debug.WriteLine($"General error in encryption validation: {ex.Message}");
                return false;
            }
        }

        public static bool IsValidForDecryption(string encryptedText, string privateKey)
        {
            try
            {
                // Check if the text appears to be base64 (indicative of encrypted text)
                if (string.IsNullOrEmpty(encryptedText))
                    return false;

                // Try to convert from base64 first
                Convert.FromBase64String(encryptedText);

                // Try to decrypt
                Decrypt(encryptedText, privateKey);
                return true;
            }
            catch (FormatException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Format error (not valid base64): {ex.Message}");
                return false;
            }
            catch (CryptographicException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Decryption error: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General error in decryption validation: {ex.Message}");
                return false;
            }
        }
    }
}