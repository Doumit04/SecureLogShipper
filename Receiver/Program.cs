using System.Security.Cryptography;
using System.Net;
using System.Net.Sockets;
using Crypto;

string publicKeyPath = "public_key.pem";
string privateKeyPath = "private_key.pem";

RSA rsa = RSA.Create();

if (File.Exists(publicKeyPath) && File.Exists(privateKeyPath))
{
    Console.WriteLine("Existing RSA keys found. Loading them...");

    string existingPrivateKey = File.ReadAllText(privateKeyPath); //reading the private key
    rsa.ImportFromPem(existingPrivateKey); //importing it

    Console.WriteLine("Keys loaded successfully!");
}
else
{
    Console.WriteLine("No existing keys found. Generating RSA key pair...");

    string publicKey = rsa.ExportRSAPublicKeyPem();
    string privateKey = rsa.ExportRSAPrivateKeyPem();

    File.WriteAllText(publicKeyPath, publicKey);
    File.WriteAllText(privateKeyPath, privateKey);

    Console.WriteLine("Keys generated successfully!");
    Console.WriteLine($"Public Key saved to: {publicKeyPath}");
    Console.WriteLine($"Private Key saved to: {privateKeyPath}");
}

int port = 5000;
TcpListener listener = new TcpListener(IPAddress.Any, port);
listener.Start();
Console.WriteLine($"Receiver listening on port {port}...");

using TcpClient client = listener.AcceptTcpClient();
Console.WriteLine("Sender connected!");

using NetworkStream stream = client.GetStream();
using StreamReader reader = new StreamReader(stream);

while (true)
{
    string? encryptedAesKeyB64 = reader.ReadLine();
    if (encryptedAesKeyB64 == null) break; // Sender disconnected, no more data

    string? ivB64 = reader.ReadLine();
    string? encryptedDataB64 = reader.ReadLine();

    byte[] encryptedAesKey = Convert.FromBase64String(encryptedAesKeyB64);
    byte[] iv = Convert.FromBase64String(ivB64!);
    byte[] encryptedData = Convert.FromBase64String(encryptedDataB64!);

    byte[] aesKey = RsaHelper.DecryptKey(encryptedAesKey, rsa);
    string decryptedLog = AesHelper.Decrypt(encryptedData, aesKey, iv);

    Console.WriteLine("Decrypted log: " + decryptedLog);
    File.AppendAllText("received_logs.txt", decryptedLog + Environment.NewLine);
}

Console.WriteLine("Sender finished sending. Connection closed.");
listener.Stop();