using System.Security.Cryptography;
using System.Text;

namespace ThriveraAPI.Common
{
    public class CommonCls
    {
        private readonly IConfiguration _configuration;
        private string _connectionString;
        public CommonCls(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string GetConnection()
        {
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
            return _connectionString;
        }
        public string Encrypt(string clearText)
        {
            try
            {
                if (!string.IsNullOrEmpty(clearText))
                {
                    string EncryptionKey = "RAISOFT";
                    byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
                    using (Aes encryptor = Aes.Create())
                    {
                        Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                        encryptor.Key = pdb.GetBytes(32);
                        encryptor.IV = pdb.GetBytes(16);
                        using (MemoryStream ms = new MemoryStream())
                        {
                            using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                            {
                                cs.Write(clearBytes, 0, clearBytes.Length);
                                cs.Close();
                            }
                            clearText = Convert.ToBase64String(ms.ToArray());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return clearText;
        }
    }
}
