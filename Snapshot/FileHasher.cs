namespace Snapshot;
using System.Security.Cryptography;
public static class FileHasher
{
    public static string ComputeSha256(string path)
    {
        using FileStream stream = File.OpenRead(path);
        //using var reader = new StreamReader(stream);
        
        
        
        
        using IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);        
        byte[] buffer = new byte[64 * 1024];
        int read;
        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            hash.AppendData(buffer);
            // process buffer[0..read]
        }
        return Convert.ToHexStringLower(hash.GetHashAndReset());
        
    }
}