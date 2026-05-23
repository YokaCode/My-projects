using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace homework31
{
    public class CryptoWords
    {
        public static void Encrypt(string path)
        {
            if (!File.Exists(path))
                return;

            string[] words = File.ReadAllLines(path);

            List<string> encryptedWords = new();

            foreach (string w in words)
            {
                string encrypted = Convert.ToBase64String(Encoding.UTF8.GetBytes(w));
                encryptedWords.Add(encrypted);
            }

            File.WriteAllLines("words_encrypted.txt", encryptedWords);
        }

        public static string Decrypt(string word)
        {
            string decrypted = Encoding.UTF8.GetString(Convert.FromBase64String(word));
            return decrypted;
        }
    }
}
