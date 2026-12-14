using System;
using System.Collections.Generic;

namespace Client.Utilities;

public static class Helpers
{
    extension(string str)
    {
        public IEnumerable<string> Split(Func<char, bool> controller)
        {
            var nextPiece = 0;

            for (var c = 0; c < str.Length; c++)
            {
                if (!controller(str[c]))
                    continue;
            
                yield return str.Substring(nextPiece, c - nextPiece);
                nextPiece = c + 1;
            }

            yield return str[nextPiece..];
        }

        public string TrimMatchingQuotes(char quote)
        {
            if (str.Length >= 2 && str[0] == quote && str[^1] == quote)
                return str.Substring(1, str.Length - 2);

            return str;
        }
    }
}
