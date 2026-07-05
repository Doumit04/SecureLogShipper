using System.Security.Cryptography;

namespace Crypto;

public class AesHelper
{
    public static (byte[] encryptedData, byte[] key, byte[] iv) Encrypt(string plainText)
    {
        using (Aes aes = Aes.Create()) //generating the actual AES key along with the IV
        {
            byte[] key = aes.Key;
            byte[] iv = aes.IV;

            using (ICryptoTransform encryptor = aes.CreateEncryptor(key,iv))
            using (MemoryStream ms = new MemoryStream()) //creates an empty chunk of memory RAM
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write)) //combining them
                using (StreamWriter sw = new StreamWriter(cs))
                {
                    sw.Write(plainText); //this is the trigger
                }
                return (ms.ToArray(), key, iv);
            }
        }
        //sw.Write(plainText) writes the plaintext through the CryptoStream. As it passes through, the encryptor transforms it into encrypted bytes, and those encrypted bytes land inside ms (the memory stream) — not on disk, purely in RAM.
    }
    
    public static string Decrypt(byte []encryptedData, byte[] key, byte[] iv)
    {
        using (Aes aes = Aes.Create())
        {
            using (ICryptoTransform decryptor = aes.CreateDecryptor(key, iv)) //creates a decryptor tool using the key and iv
            using (MemoryStream ms = new MemoryStream(encryptedData))
            using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read)) 
            using (StreamReader sr = new StreamReader(cs))
            {
                return sr.ReadToEnd();
            }
        }
    }
}
//what goes inside this function as a parameter is, only the plainText that we want to encrypt. Nothing else goes in
//what comes out: the encrypted result, the randomly generated AES key, and the randomly generated IV
//IV is used to give a different encryption result even for the same input