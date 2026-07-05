using System.Security.Cryptography;

namespace Crypto;

public class RsaHelper
{
    public static byte[] EncryptKey(byte[] aesKey, RSA rsa)
    {
        return rsa.Encrypt(aesKey, RSAEncryptionPadding.OaepSHA256);
    }

    public static byte[] DecryptKey(byte[] encryptedKey, RSA rsa)
    {
        return rsa.Decrypt(encryptedKey, RSAEncryptionPadding.OaepSHA256);
    }
}