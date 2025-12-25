using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace seedscode.Utils
{
    public class GenerateOrderedJson
    {
        public static void OrderAndSaveJson(string inputJsonPath, string outputJsonPath)
        {
            try
            {
                var jsonString = File.ReadAllText(inputJsonPath);
                var dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonString);
                
                if (dictionary == null)
                {
                    Console.WriteLine($"Erro ao ler o arquivo: {inputJsonPath}");
                    return;
                }

                var orderedDictionary = dictionary
                    .OrderBy(kvp => int.Parse(kvp.Key))
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

                var options = new JsonSerializerOptions 
                { 
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                
                var orderedJson = JsonSerializer.Serialize(orderedDictionary, options);
                File.WriteAllText(outputJsonPath, orderedJson);
                
                Console.WriteLine($"Arquivo ordenado salvo em: {outputJsonPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        public static void GenerateJsonFromTextFile(string textFilePath, string outputJsonPath)
        {
            try
            {
                var lines = File.ReadAllLines(textFilePath);
                var dictionary = new Dictionary<string, string>();

                for (int i = 0; i < lines.Length; i++)
                {
                    var word = lines[i].Trim();
                    if (!string.IsNullOrEmpty(word))
                    {
                        dictionary[(i + 1).ToString()] = word;
                    }
                }

                var options = new JsonSerializerOptions 
                { 
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                
                var json = JsonSerializer.Serialize(dictionary, options);
                File.WriteAllText(outputJsonPath, json);
                
                Console.WriteLine($"JSON gerado em: {outputJsonPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
    }
}
