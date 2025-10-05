using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class Encryption : MonoBehaviour
{
    private static readonly byte[] IV = new byte[] { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F, 0x10 };

    public static string EncryptString(string plainText, string key)
    {
        if (string.IsNullOrEmpty(plainText))
            throw new System.ArgumentNullException(nameof(plainText));
        if (string.IsNullOrEmpty(key))
            throw new System.ArgumentNullException(nameof(key));

        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = System.Text.Encoding.UTF8.GetBytes(key);
            aesAlg.IV = IV;
            aesAlg.Mode = CipherMode.CBC;

            ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

            using (MemoryStream msEncrypt = new MemoryStream())
            {
                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                {
                    using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(plainText);
                    }
                }
                return System.Convert.ToBase64String(msEncrypt.ToArray());
            }
        }
    }

    public static string XorEncryptDecrypt(string input, string key)
    {
        var inputBytes = Encoding.UTF8.GetBytes(input);
        var keyBytes = Encoding.UTF8.GetBytes(key);
        var outputBytes = new byte[inputBytes.Length];

        for (int i = 0; i < inputBytes.Length; i++)
        {
            outputBytes[i] = (byte)(inputBytes[i] ^ keyBytes[i % keyBytes.Length]);
        }

        return Encoding.UTF8.GetString(outputBytes);
    }

    public static string DecryptString(string encryptedText, string key)
    {
        if (string.IsNullOrEmpty(encryptedText))
            throw new System.ArgumentNullException(nameof(encryptedText));
        if (string.IsNullOrEmpty(key))
            throw new System.ArgumentNullException(nameof(key));

        byte[] cipherBytes = System.Convert.FromBase64String(encryptedText);

        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = System.Text.Encoding.UTF8.GetBytes(key);
            aesAlg.IV = IV;
            aesAlg.Mode = CipherMode.CBC;

            ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

            using (MemoryStream msDecrypt = new MemoryStream(cipherBytes))
            {
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                {
                    using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                    {
                        return srDecrypt.ReadToEnd();
                    }
                }
            }
        }
    }

    public static string[] EncryptStringArray(string[] plainTextArray, string key)
    {
        if (plainTextArray == null || plainTextArray.Length == 0)
            throw new System.ArgumentNullException(nameof(plainTextArray));
        if (string.IsNullOrEmpty(key))
            throw new System.ArgumentNullException(nameof(key));

        string[] encryptedArray = new string[plainTextArray.Length];

        for (int i = 0; i < plainTextArray.Length; i++)
        {
            encryptedArray[i] = EncryptString(plainTextArray[i], key);
        }

        return encryptedArray;
    }

    public static string[] DecryptStringArray(string[] encryptedTextArray, string key)
    {
        if (encryptedTextArray == null || encryptedTextArray.Length == 0)
            throw new System.ArgumentNullException(nameof(encryptedTextArray));
        if (string.IsNullOrEmpty(key))
            throw new System.ArgumentNullException(nameof(key));

        string[] decryptedArray = new string[encryptedTextArray.Length];

        for (int i = 0; i < encryptedTextArray.Length; i++)
        {
            decryptedArray[i] = DecryptString(encryptedTextArray[i], key);
        }

        return decryptedArray;
    }
}
