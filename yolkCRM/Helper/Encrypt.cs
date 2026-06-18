//using NPOI.POIFS.Crypt;
using NPOI.POIFS.Crypt;
using System;
using System.Security.Cryptography;
using System.Text;

namespace yolkCRM.Helper
{
    public class Encrypt
    {
        

        public static string AESEncrypt(string str, string CryptoKey, string Iv)
        {
            string encrypt = "";

            using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
            using (SHA256CryptoServiceProvider sha256 = new SHA256CryptoServiceProvider())
            {
                byte[] key = sha256.ComputeHash(Encoding.UTF8.GetBytes(CryptoKey));
                byte[] iv = md5.ComputeHash(Encoding.UTF8.GetBytes(Iv));
                aes.Key = key;
                aes.IV = iv;

                byte[] dataByteArray = Encoding.UTF8.GetBytes(str);

                SecretKeySpec secretKeySpec = new SecretKeySpec(key, "AES");
                Cipher cipher = Cipher.GetInstance("AES/CBC/PKCS5Padding");
                cipher.Init(Cipher.ENCRYPT_MODE, secretKeySpec, new IvParameterSpec(iv));
                byte[] result = cipher.DoFinal(dataByteArray);
                encrypt = Convert.ToBase64String(result);
            }

            return encrypt;
        }
    }
}
