using seedscode.Models;
using seedscode.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace seedscode
{
    internal class Program
    {
        private static bool _restartRequested = false;

        static void Main(string[] args)
        {
            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
            };

            while (true)
            {
                _restartRequested = false;
                RunApplication();

                if (!_restartRequested)
                {
                    break;
                }
            }
        }

        static void RunApplication()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔═══════════════════════════════════════╗");
            Console.WriteLine("║     BIP39 Seed Converter v1.0         ║");
            Console.WriteLine("╚═══════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Pressione F2 a qualquer momento para voltar ao início");
            Console.ResetColor();
            Console.WriteLine();

            string language;
            string languageOption;
            do
            {
                if (_restartRequested) return;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Escolha o idioma das seeds / Choose language seeds:");
                Console.ResetColor();
                Console.WriteLine("1 - English");
                Console.WriteLine("2 - Portuguese (PT-BR)");
                Console.Write("Opção: ");

                languageOption = ReadLineWithF2() ?? string.Empty;
                if (_restartRequested) return;

                if (languageOption == "1")
                {
                    language = "english";
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($" Idioma selecionado: English");
                    Console.ResetColor();
                    Console.WriteLine();
                    break;
                }
                else if (languageOption == "2")
                {
                    language = "portuguese";
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($" Idioma selecionado: Português");
                    Console.ResetColor();
                    Console.WriteLine();
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("✗ Opção inválida! Escolha 1 ou 2.\n");
                    Console.ResetColor();
                    language = string.Empty;
                }
            } while (string.IsNullOrEmpty(language));

            int seedCount;
            do
            {
                if (_restartRequested) return;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("Quantas palavras tem a carteira? (12, 16 ou 24): ");
                Console.ResetColor();

                var input = ReadLineWithF2();
                if (_restartRequested) return;

                if (!int.TryParse(input, out seedCount) || !new[] { 12, 16, 24 }.Contains(seedCount))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("✗ Opção inválida! Escolha 12, 16 ou 24.\n");
                    Console.ResetColor();
                    seedCount = 0;
                }
            } while (seedCount == 0);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($" Quantidade de seeds: {seedCount}");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey(true);

            try
            {
                var service = new Bip39Service(language);

                while (true)
                {
                    if (_restartRequested) return;

                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("╔═══════════════════════════════════════╗");
                    Console.WriteLine("║          Menu Principal               ║");
                    Console.WriteLine("╚═══════════════════════════════════════╝");
                    Console.ResetColor();
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Idioma: {(language == "english" ? "English" : "Português")} | Seeds: {seedCount}");
                    Console.WriteLine("Pressione F2 para voltar ao início");
                    Console.ResetColor();
                    Console.WriteLine();
                    Console.WriteLine("1 - Converter números para palavras");
                    Console.WriteLine("2 - Converter palavras para números");
                    Console.WriteLine("0 - Sair");
                    Console.Write("\nEscolha uma opção: ");

                    var option = ReadLineWithF2();
                    if (_restartRequested) return;

                    switch (option)
                    {
                        case "1":
                            ConvertNumbersToWords(service, seedCount, language);
                            break;
                        case "2":
                            ConvertWordsToNumbers(service, seedCount, language);
                            break;
                        case "0":
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("Encerrando programa...");
                            Console.ResetColor();
                            return;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\n✗ Opção inválida!");
                            Console.ResetColor();
                            System.Threading.Thread.Sleep(1500);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nErro: {ex.Message}");
                Console.ResetColor();
            }
        }

        static void ConvertNumbersToWords(Bip39Service service, int expectedCount, string language)
        {
            var numbers = new List<string>();
            int currentIndex = 0;

            while (currentIndex < expectedCount)
            {
                if (_restartRequested) return;

                DrawNumbersToWordsScreen(service, numbers, currentIndex, expectedCount);

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"[{currentIndex + 1}/{expectedCount}] Número: ");
                Console.ResetColor();

                var input = ReadLineWithF2() ?? string.Empty;
                if (_restartRequested) return;

                if (string.IsNullOrWhiteSpace(input))
                {
                    continue;
                }

                // Verifica se é um comando de navegação
                if (input.ToLower() == "voltar" && currentIndex > 0)
                {
                    currentIndex--;
                    continue;
                }

                if (input.ToLower().StartsWith("editar "))
                {
                    var parts = input.Split(' ');
                    if (parts.Length == 2 && int.TryParse(parts[1], out int editIndex) && editIndex > 0 && editIndex <= numbers.Count)
                    {
                        currentIndex = editIndex - 1;
                        continue;
                    }
                }

                // Valida o número
                if (!service.IsValidNumber(input))
                {
                    if (currentIndex < numbers.Count)
                    {
                        numbers[currentIndex] = input;
                    }
                    else
                    {
                        numbers.Add(input);
                    }

                    DrawNumbersToWordsScreen(service, numbers, currentIndex, expectedCount);
                    
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n✗ INVÁLIDO: '{input}' não é um número válido (1-2048)!");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Digite um número válido ou 'voltar' para voltar");
                    Console.ResetColor();
                    Console.WriteLine("\nPressione qualquer tecla para tentar novamente...");
                    Console.ReadKey(true);
                    continue;
                }

                // Adiciona ou atualiza o número
                if (currentIndex < numbers.Count)
                {
                    numbers[currentIndex] = input;
                }
                else
                {
                    numbers.Add(input);
                }
                
                currentIndex++;
            }

            // Resultado final
            ShowFinalNumbersToWordsResult(service, numbers);
        }

        static void ConvertWordsToNumbers(Bip39Service service, int expectedCount, string language)
        {
            var words = new List<string>();
            int currentIndex = 0;

            while (currentIndex < expectedCount)
            {
                if (_restartRequested) return;

                DrawWordsToNumbersScreen(service, words, currentIndex, expectedCount);

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"[{currentIndex + 1}/{expectedCount}] Palavra: ");
                Console.ResetColor();

                var input = ReadLineWithF2() ?? string.Empty;
                if (_restartRequested) return;

                if (string.IsNullOrWhiteSpace(input))
                {
                    continue;
                }

                // Verifica se é um comando de navegação
                if (input.ToLower() == "voltar" && currentIndex > 0)
                {
                    currentIndex--;
                    continue;
                }

                if (input.ToLower().StartsWith("editar "))
                {
                    var parts = input.Split(' ');
                    if (parts.Length == 2 && int.TryParse(parts[1], out int editIndex) && editIndex > 0 && editIndex <= words.Count)
                    {
                        currentIndex = editIndex - 1;
                        continue;
                    }
                }

                // Valida a palavra
                if (!service.IsValidWord(input))
                {
                    if (currentIndex < words.Count)
                    {
                        words[currentIndex] = input;
                    }
                    else
                    {
                        words.Add(input);
                    }

                    DrawWordsToNumbersScreen(service, words, currentIndex, expectedCount);
                    
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n✗ INVÁLIDO: '{input}' não está na lista BIP39!");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Digite uma palavra válida ou 'voltar' para voltar");
                    Console.ResetColor();
                    Console.WriteLine("\nPressione qualquer tecla para tentar novamente...");
                    Console.ReadKey(true);
                    continue;
                }

                // Adiciona ou atualiza a palavra
                if (currentIndex < words.Count)
                {
                    words[currentIndex] = input;
                }
                else
                {
                    words.Add(input);
                }
                
                currentIndex++;
            }

            // Resultado final
            ShowFinalWordsToNumbersResult(service, words);
        }

        static void DrawNumbersToWordsScreen(Bip39Service service, List<string> numbers, int currentIndex, int expectedCount)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔═══════════════════════════════════════╗");
            Console.WriteLine("║   Converter Números para Palavras     ║");
            Console.WriteLine("╚═══════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Progresso: {numbers.Count}/{expectedCount}");
            Console.WriteLine("Comandos: 'voltar' | 'editar [número]' | F2 = início");
            Console.ResetColor();
            Console.WriteLine();

            if (numbers.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("Preview das palavras:");
                Console.ResetColor();

                for (int i = 0; i < numbers.Count; i++)
                {
                    var word = service.GetWordFromNumber(numbers[i]);
                    bool isInvalid = word.Contains("INVÁLIDO");
                    bool isCurrent = i == currentIndex;

                    if (isCurrent)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("► ");
                    }
                    else
                    {
                        Console.Write("  ");
                    }

                    if (isInvalid)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"{i + 1}. {numbers[i]} → ✗ INVÁLIDO");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"{i + 1}. {numbers[i]} → {word}");
                    }
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }

        static void DrawWordsToNumbersScreen(Bip39Service service, List<string> words, int currentIndex, int expectedCount)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔═══════════════════════════════════════╗");
            Console.WriteLine("║   Converter Palavras para Números     ║");
            Console.WriteLine("╚═══════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Progresso: {words.Count}/{expectedCount}");
            Console.WriteLine("Comandos: 'voltar' | 'editar [número]' | F2 = início");
            Console.ResetColor();
            Console.WriteLine();

            if (words.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("Preview dos números:");
                Console.ResetColor();

                for (int i = 0; i < words.Count; i++)
                {
                    var number = service.GetNumberFromWord(words[i]);
                    bool isInvalid = number.Contains("INVÁLIDO");
                    bool isCurrent = i == currentIndex;

                    if (isCurrent)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("► ");
                    }
                    else
                    {
                        Console.Write("  ");
                    }

                    if (isInvalid)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"{i + 1}. {words[i]} → ✗ INVÁLIDO");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"{i + 1}. {words[i]} → {number}");
                    }
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }

        static void ShowFinalNumbersToWordsResult(Bip39Service service, List<string> numbers)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔═══════════════════════════════════════╗");
            Console.WriteLine("║         Resultado Final               ║");
            Console.WriteLine("╚═══════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            var finalResult = service.ConvertNumbersToWords(string.Join(" ", numbers));
            var hasInvalid = finalResult.Contains("INVÁLIDO");

            if (hasInvalid)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("⚠ ATENÇÃO: Alguns números são inválidos!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Todas as conversões foram bem-sucedidas!");
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Palavras finais:");
            Console.ResetColor();
            Console.WriteLine(finalResult);

            Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
            Console.ReadKey(true);
        }

        static void ShowFinalWordsToNumbersResult(Bip39Service service, List<string> words)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔═══════════════════════════════════════╗");
            Console.WriteLine("║         Resultado Final               ║");
            Console.WriteLine("╚═══════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            var finalResult = service.ConvertWordsToNumbers(string.Join(" ", words));
            var hasInvalid = finalResult.Contains("INVÁLIDO");

            if (hasInvalid)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("⚠ ATENÇÃO: Algumas palavras são inválidas!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Todas as conversões foram bem-sucedidas!");
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Números finais:");
            Console.ResetColor();
            Console.WriteLine(finalResult);

            Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
            Console.ReadKey(true);
        }

        static string? ReadLineWithF2()
        {
            string input = string.Empty;
            ConsoleKeyInfo key;

            while (true)
            {
                if (Console.KeyAvailable)
                {
                    key = Console.ReadKey(true);

                    if (key.Key == ConsoleKey.F2)
                    {
                        _restartRequested = true;
                        return null;
                    }
                    else if (key.Key == ConsoleKey.Enter)
                    {
                        Console.WriteLine();
                        return input;
                    }
                    else if (key.Key == ConsoleKey.Backspace && input.Length > 0)
                    {
                        input = input.Substring(0, input.Length - 1);
                        Console.Write("\b \b");
                    }
                    else if (!char.IsControl(key.KeyChar))
                    {
                        input += key.KeyChar;
                        Console.Write(key.KeyChar);
                    }
                }
            }
        }
    }
}
