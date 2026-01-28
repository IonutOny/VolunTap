using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VolunTap.Services
{
    public static class CleanGeneratedText
    {
        public static string CleanText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            // Eliminam ghilimelele simple/duble de la inceput si sfarsit
            text = text.Trim('\"', '\'');

            // Eliminam toate ghilimelele din text
            text = text.Replace("\"", "").Replace("'", "");

            // Eliminam diacriticele
            var replacements = new Dictionary<char, char>
    {
        {'ă', 'a'}, {'â', 'a'}, {'î', 'i'}, {'ș', 's'}, {'ş', 's'}, {'ț', 't'}, {'ţ', 't'},
        {'Ă', 'A'}, {'Â', 'A'}, {'Î', 'I'}, {'Ș', 'S'}, {'Ş', 'S'}, {'Ț', 'T'}, {'Ţ', 'T'}
    };

            var sb = new StringBuilder(text.Length);
            foreach (var c in text)
            {
                sb.Append(replacements.TryGetValue(c, out var r) ? r : c);
            }

            return sb.ToString();
        }

    }
}
