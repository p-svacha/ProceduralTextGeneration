using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

public static class InputDataReader
{
    public static Dictionary<string, InputDataType> WordCategories = new Dictionary<string, InputDataType>{
        { "Planet", InputDataType.SingleLine},
        { "Country", InputDataType.SingleLine},
        { "Province", InputDataType.SingleLine},
        { "Language", InputDataType.SingleLine },
        { "Gemeinde", InputDataType.SingleLine},
        { "Mineral", InputDataType.SingleLine},
        //{ "TrackmaniaMapNames", InputDataType.SingleLine },
        //{ "FaberSongs", InputDataType.SingleLine},
        //{ "FaberSongText", InputDataType.MultiLine},
        { "Usernames", InputDataType.SingleLine},
        {"EsportUsernames", InputDataType.SingleLine },
        {"EsportTeams", InputDataType.SingleLine },
        { "Murlyndium", InputDataType.SingleLine},
        { "Species", InputDataType.SingleLineClean},
        { "Teams", InputDataType.SingleLineClean},
        //{ "Test", InputDataType.SingleLine},
       
    };
    private const string MultiLineEndInput = "---ENDINPUT---";

    private static Dictionary<string, List<string>> InputWords;

    public static void Init()
    {
        InputWords = new Dictionary<string, List<string>>();

        foreach (KeyValuePair<string, InputDataType> kvp in WordCategories)
        {
            string category = kvp.Key;
            InputDataType inputDataType = kvp.Value;
            Debug.Log("############### READING INPUT DATA >>>" + category + "<<< ###############");

            switch (inputDataType)
            {
                case InputDataType.SingleLine:
                    ReadSingleLineInputs(category, cleanInputs: false);
                    break;

                case InputDataType.SingleLineClean:
                    ReadSingleLineInputs(category, cleanInputs: true);
                    break;

                case InputDataType.MultiLine:
                    ReadMultiLineInputs(category);
                    break;
            }

            Debug.Log("Added " + InputWords[category].Count + " words from the category " + category);
        }
    }

    /// <summary>
    /// Reads all files with input data seperated by category. Can be filtered by a string of accepted chars. Then only words than only contain chars within the acceptedChars string are returned.
    /// </summary>
    /// <param name="acceptedChars"></param>
    /// <returns></returns>
    public static List<string> GetInputWords(string category, string acceptedChars = "")
    {
        List<string> words = new List<string>();
        List<string> invalidWords = new List<string>();

        foreach(string word in InputWords[category])
        {
            if (IsValidWord(word, acceptedChars)) words.Add(word);
            else invalidWords.Add(word);
        }

        if (invalidWords.Count > 0)
        {
            string s = "";
            s += category + ": " + invalidWords.Count + " entries are invalid with the acceptedChars [" + acceptedChars + "]:\n";
            foreach (string d in invalidWords) s += d + "\n";
            Debug.LogWarning(s);
        }

        return words;
    }

    private static void ReadSingleLineInputs(string category, bool cleanInputs)
    {
        List<string> duplicates = new List<string>();
        Dictionary<string, int> charOccurences = new Dictionary<string, int>();
        InputWords.Add(category, new List<string>());

        string line;
        System.IO.StreamReader file = new System.IO.StreamReader("Assets/Resources/InputData/" + category + ".txt", Encoding.UTF8);
        while ((line = file.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue; // Skip empty lines

            string cleanLine = cleanInputs ? StringCleaner.Clean(line) : line;
            if (InputWords[category].Contains(cleanLine)) duplicates.Add(cleanLine);
            else InputWords[category].Add(cleanLine);

            // Count char occurences
            foreach (char c in cleanLine)
            {
                string s = c.ToString();
                if (charOccurences.ContainsKey(s)) charOccurences[s]++;
                else charOccurences.Add(s, 1);
            }
        }
        file.Close();

        if (duplicates.Count > 0)
        {
            string s = "";
            s += category + ": " + duplicates.Count + " entries are duplicate (they were not added multiple times):\n";
            foreach (string d in duplicates) s += d + "\n";
            Debug.LogWarning(s);
        }
        string charString = category + ": Character occurences ordered from most occuring to least occuring:";
        foreach (KeyValuePair<string, int> kvp in charOccurences.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, y => y.Value))
        {
            charString += "\n" + kvp.Key + ": " + kvp.Value;
        }
        Debug.Log(charString);
    }

    private static void ReadMultiLineInputs(string category, string acceptedChars = "")
    {
        InputWords.Add(category, new List<string>());
        string line;
        string currentInput = "";
        System.IO.StreamReader file = new System.IO.StreamReader("Assets/Resources/InputData/" + category + ".txt", Encoding.GetEncoding("iso-8859-1"));
        while ((line = file.ReadLine()) != null)
        {
            if (line == MultiLineEndInput)
            {
                currentInput = currentInput.TrimEnd('\n');
                if(IsValidWord(currentInput, acceptedChars)) InputWords[category].Add(currentInput);
                currentInput = "";
            }
            else
            {
                currentInput += line + "\n";
            }
        }
        file.Close();
    }

    /// <summary>
    /// Returns if a word is valid given the set of accepted characters
    /// </summary>
    private static bool IsValidWord(string word, string acceptedChars)
    {
        if (acceptedChars == "") return true;
        return word.All(x => acceptedChars.Contains(x));
    }
}

public static class StringCleaner
{
    /// <summary>
    /// Cleans a string by:
    /// 1. Making it lowercase
    /// 2. Replacing all apostrophe-like characters with a plain apostrophe (')
    /// 3. Removing all characters except lowercase letters, spaces, hyphens, and apostrophes
    /// </summary>
    public static string Clean(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;

        // Lowercase
        string result = input.ToLowerInvariant();

        // Normalize apostrophes
        result = result.Replace("’", "'")
                       .Replace("‘", "'")
                       .Replace("‛", "'")
                       .Replace("`", "'")
                       .Replace("´", "'");

        // Replace numbers with a general #
        result = result.Replace('0', '#')
            .Replace('1', '#')
            .Replace('2', '#')
            .Replace('3', '#')
            .Replace('4', '#')
            .Replace('5', '#')
            .Replace('6', '#')
            .Replace('7', '#')
            .Replace('8', '#')
            .Replace('9', '#');

        // Replace special letter variants with their base letter
        result = result.Replace("á", "a")
                       .Replace("à", "a")
                       .Replace("ä", "a")
                       .Replace("â", "a")
                       .Replace("ã", "a")
                       .Replace("å", "a")
                       .Replace("ā", "a")
                       .Replace("ă", "a")
                       .Replace("ą", "a")
                       .Replace("ç", "c")
                       .Replace("ć", "c")
                       .Replace("č", "c")
                       .Replace("ď", "d")
                       .Replace("é", "e")
                       .Replace("è", "e")
                       .Replace("ë", "e")
                       .Replace("ê", "e")
                       .Replace("ě", "e")
                       .Replace("ē", "e")
                       .Replace("ė", "e")
                       .Replace("ę", "e")
                       .Replace("í", "i")
                       .Replace("ì", "i")
                       .Replace("ï", "i")
                       .Replace("î", "i")
                       .Replace("ī", "i")
                       .Replace("į", "i")
                       .Replace("ł", "l")
                       .Replace("ń", "n")
                       .Replace("ň", "n")
                       .Replace("ñ", "n")
                       .Replace("ó", "o")
                       .Replace("ò", "o")
                       .Replace("ö", "o")
                       .Replace("ô", "o")
                       .Replace("õ", "o")
                       .Replace("ø", "o")
                       .Replace("ō", "o")
                       .Replace("ő", "o")
                       .Replace("ř", "r")
                       .Replace("ś", "s")
                       .Replace("š", "s")
                       .Replace("ş", "s")
                       .Replace("ť", "t")
                       .Replace("ú", "u")
                       .Replace("ü", "u");

        // Replace some special chars
        result = result.Replace("ß", "ss");
        result = result.Replace("æ", "ae");
        result = result.Replace("œ", "oe");
        result = result.Replace("þ", "th");
        result = result.Replace("ð", "d");

        result = result.Replace("-", " ");
        result = result.Replace("'", "");

        return result;
    }
}
