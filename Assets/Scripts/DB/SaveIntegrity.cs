using UnityEngine;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

//This file helps to defend from corruption and simple tampering by hashing the save and storing it in a .sha256 file.
//While it can defend against basic tampering if the person is determined enough they could break through, but for a single player game it is sufficent enough.
public static class SaveIntegrity
{
    private static string ChecksumPath(string filePath) => filePath + ".sha256";

    //Retries the file operation a few times with a short delay before it gives up completely.
    private static T WithRetry<T>(Func<T> action, int maxAttempts = 5, int delayMs = 100)
    {
        for (int attempt = 0; attempt < maxAttempts - 1; attempt++)
        {
            try
            {
                return action();
            }
            catch (IOException)
            {
                Thread.Sleep(delayMs);
            }
        }
        return action(); // last attempt: let it throw if it still fails
    }

    //Hashes the file's contents with SHA-256 and returns it as a hex string.
    private static string ComputeHash(string filePath)
    {
        return WithRetry(() =>
        {
            using (SHA256 sha256 = SHA256.Create())
            using (FileStream stream = File.OpenRead(filePath))
            {
                byte[] hashBytes = sha256.ComputeHash(stream);
                return BytesToHex(hashBytes);
            }
        });
    }

    private static string BytesToHex(byte[] bytes)
    {
        StringBuilder hex = new StringBuilder(bytes.Length * 2);
        foreach (byte b in bytes)
            hex.AppendFormat(b.ToString("x2"));
        return hex.ToString();
    }

    //Checks whether the file path's current content matches the stored checksum and if so returns true.
    // If there is no checksum (first open on the game) it will also be treated as valid since there is nothing to compare against.
    public static bool IsValid(string filePath)
    {
        if (!File.Exists(filePath))
            return false;

        string checksumFilePath = ChecksumPath(filePath);
        if (!File.Exists(checksumFilePath))
            return true;

        string storedHash = File.ReadAllText(checksumFilePath).Trim();
        string computedHash = ComputeHash(filePath);

        return storedHash == computedHash;
    }

    //This is called after every successful write
    //Refreshes the .bak copy and writes a fresh checksum for both the primary & backup save
    public static void SecureSave(string filePath, string backupPath)
    {
        if (!File.Exists(filePath))
            return;

        WithRetry(() => { File.Copy(filePath, backupPath, overwrite: true); return true; });
        string hash = ComputeHash(filePath);
        File.WriteAllText(ChecksumPath(filePath), hash);
        File.WriteAllText(ChecksumPath(backupPath), hash);
    }

    //Restores the primary save from the backup, if the backup passes the integrity check so that if the backup is also corrupted it doesn't use that.
    public static bool TryRestoreFromBackup(string filePath, string backupPath)
    {
        if (!IsValid(backupPath))
            return false;

        WithRetry(() => { File.Copy(backupPath, filePath, overwrite: true); return true; });
        WithRetry(() => { File.Copy(ChecksumPath(backupPath), ChecksumPath(filePath), overwrite: true); return true; });
        return true;
    }
}