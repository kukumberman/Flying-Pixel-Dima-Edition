using System;
using System.Text;

public static class SecurityManager
{
    private static string key = "Cucumber";

    public static string Encrypt(string value)
    {
        return Encrypt(value, key);
    }

    public static string Decrypt(string value)
    {
        return Decrypt(value, key);
    }

    public static string Encrypt(string value, string key)
    {
        var bytes = Encode(Encoding.UTF8.GetBytes(value), key);
        return Convert.ToBase64String(bytes);
    }

    public static string Decrypt(string value, string key)
    {
        var bytes = Encode(Convert.FromBase64String(value), key);
        return Encoding.UTF8.GetString(bytes);
    }

    private static byte[] Encode(byte[] bytes, string key)
    {
        byte[] keyBytes = Encoding.UTF8.GetBytes(key);

        int j = 0;
        for (int i = 0; i < bytes.Length; i++)
        {
            bytes[i] ^= keyBytes[j];
            if (++j == keyBytes.Length) j = 0;
        }
        return bytes;
    }
}
