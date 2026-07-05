using System.Net.Sockets;
using Crypto;
using System.Security.Cryptography;

string[] logLines = File.ReadAllLines("sample_logs.txt");

using RSA rsa = RSA.Create();
string publicKeyText = File.ReadAllText("../Receiver/public_key.pem");
rsa.ImportFromPem(publicKeyText);

using TcpClient client = new TcpClient();
client.Connect("127.0.0.1", 5000);
Console.WriteLine("Connected to Receiver!");

using NetworkStream stream = client.GetStream();
using StreamWriter writer = new StreamWriter(stream);
writer.AutoFlush = true;

foreach (string logLine in logLines)
{
    var (encryptedData, aesKey, iv) = AesHelper.Encrypt(logLine);
    byte[] encryptedAesKey = RsaHelper.EncryptKey(aesKey, rsa);

    writer.WriteLine(Convert.ToBase64String(encryptedAesKey));
    writer.WriteLine(Convert.ToBase64String(iv));
    writer.WriteLine(Convert.ToBase64String(encryptedData));

    Console.WriteLine("Sent encrypted log: " + logLine);
}

Console.WriteLine("All logs sent!");