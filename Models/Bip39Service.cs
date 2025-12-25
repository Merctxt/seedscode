using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace seedscode.Models
{
    public class Bip39Service
    {
        private Dictionary<string, string> _words = new();
        private Dictionary<string, string> _reverseWords = new();
        private readonly string _language;

        public Bip39Service(string language)
        {
            _language = language;
            LoadWords();
        }

        private void LoadWords()
        {
            string fileName = _language.ToLower() == "english" 
                ? "bip39_english.json" 
                : "bip39_portuguese.json";

            // Tenta encontrar o arquivo em diferentes locais
            string[] possiblePaths = new[]
            {
                Path.Combine("utils", fileName),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "utils", fileName),
                Path.Combine(Directory.GetCurrentDirectory(), "utils", fileName),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "utils", fileName)
            };

            string? foundPath = null;
            foreach (var path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    foundPath = path;
                    break;
                }
            }

            if (foundPath == null)
            {
                var searchedPaths = string.Join("\n  - ", possiblePaths);
                throw new FileNotFoundException(
                    $"Arquivo não encontrado: {fileName}\n\n" +
                    $"Caminhos pesquisados:\n  - {searchedPaths}\n\n" +
                    $"Diretório base: {AppDomain.CurrentDomain.BaseDirectory}\n" +
                    $"Diretório atual: {Directory.GetCurrentDirectory()}");
            }

            var jsonString = File.ReadAllText(foundPath);
            _words = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonString) ?? new Dictionary<string, string>();
            
            _reverseWords = _words.ToDictionary(kvp => kvp.Value.ToLower(), kvp => kvp.Key);
        }

        public string ConvertNumbersToWords(string numbers)
        {
            var numberList = numbers.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            var words = new List<string>();

            foreach (var num in numberList)
            {
                words.Add(GetWordFromNumber(num));
            }

            return string.Join(" ", words);
        }

        public string ConvertWordsToNumbers(string words)
        {
            var wordList = words.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            var numbers = new List<string>();

            foreach (var word in wordList)
            {
                numbers.Add(GetNumberFromWord(word));
            }

            return string.Join(" ", numbers);
        }

        public string GetWordFromNumber(string number)
        {
            if (_words.ContainsKey(number.Trim()))
            {
                return _words[number.Trim()];
            }
            return $"[{number}:INVÁLIDO]";
        }

        public string GetNumberFromWord(string word)
        {
            var lowerWord = word.Trim().ToLower();
            if (_reverseWords.ContainsKey(lowerWord))
            {
                return _reverseWords[lowerWord];
            }
            return $"[{word}:INVÁLIDO]";
        }

        public bool IsValidNumber(string number)
        {
            return _words.ContainsKey(number.Trim());
        }

        public bool IsValidWord(string word)
        {
            return _reverseWords.ContainsKey(word.Trim().ToLower());
        }

        public bool ValidateSeedCount(int count)
        {
            return count == 12 || count == 16 || count == 24;
        }
    }
}
