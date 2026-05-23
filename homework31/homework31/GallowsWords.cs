using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace homework31
{
    public class GallowsWords
    {
        private Random random = new Random();

        public string GetWord(string path)
        {
            var lines = File.ReadAllLines(path);
            var words = lines
                .Select(CryptoWords.Decrypt)
                .ToList();

            return words[random.Next(words.Count)];
        }
    }
}
