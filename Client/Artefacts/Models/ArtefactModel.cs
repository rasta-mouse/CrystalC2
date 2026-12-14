using System;
using System.Security.Cryptography;

namespace Client.Artefacts.Models;

public sealed class ArtefactModel
{
    public uint Id { get; init; }
    public string Name { get; init; }
    
    public byte[] Bytes { get; init; }

    public string Size
        => Bytes.Length < 1000 ? $"{Bytes.Length}b" : $"{Bytes.Length / 1000}kb";

    public string Md5
    {
        get
        {
            var hashed = MD5.HashData(Bytes);
            return Convert.ToHexStringLower(hashed);
        }
    }

    public string Sha1
    {
        get
        {
            var hashed = SHA1.HashData(Bytes);
            return Convert.ToHexStringLower(hashed);
        }
    }

    public string Sha256
    {
        get
        {
            var hashed = SHA256.HashData(Bytes);
            return Convert.ToHexStringLower(hashed);
        }
    }

    public string Creator { get; init; }
    
    public DateTimeOffset DateCreated { get; init; }
}
