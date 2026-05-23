using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace compiler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("КОМПИЛЯТОР ПАСКАЛЯ\n");
            string inputFile = GetInputFile();
            if (inputFile == null)
            {
                return;
            }

            Console.WriteLine("\n=== СОДЕРЖИМОЕ ФАЙЛА ===");
            ShowFileContent(inputFile);

            Console.WriteLine("\n=== ЛЕКСИЧЕСКИЙ АНАЛИЗ ===");
            string outputFile = Path.ChangeExtension(inputFile, ".tokens.txt");
            LexicalAnalysis(inputFile, outputFile);

            Console.WriteLine("\n=== СИНТАКСИЧЕСКИЙ И СЕМАНТИЧЕСКИЙ АНАЛИЗ ===");
            SyntaxAnalysis(inputFile);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static string GetInputFile()
        {
            while (true)
            {
                Console.Write("Введите путь к файлу с программой на Паскале: ");
                string path = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(path))
                {
                    Console.WriteLine("Путь не может быть пустым.");
                    continue;
                }

                if (!File.Exists(path))
                {
                    Console.WriteLine($"Ошибка: файл '{path}' не найден.");
                    continue;
                }

                return path;
            }
        }

        static void ShowFileContent(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            Console.WriteLine($"Файл: {Path.GetFileName(filePath)}");
            Console.WriteLine($"Строк: {lines.Length}");
            Console.WriteLine(new string('-', 40));

            for (int i = 0; i < lines.Length; i++)
            {
                Console.WriteLine($"{i + 1,3}: {lines[i]}");
            }
            Console.WriteLine(new string('-', 40));
        }

        static void LexicalAnalysis(string inputFile, string outputFile)
        {
            InputOutput.Init(inputFile);
            LexicalAnalyzer lexer = new LexicalAnalyzer();

            string tokenCodes = "";
            int count = 0;

            Console.WriteLine("Токены:");
            Console.WriteLine(new string('-', 40));

            TokenType token = lexer.NextSym();
            while (token != TokenType.Eof && token != TokenType.Unknown)
            {
                string code = ((byte)token).ToString();
                tokenCodes += code + " ";
                count++;

                string desc = GetTokenDescription(token, lexer);
                Console.WriteLine($"{count,3}: {desc} (код: {code})");

                token = lexer.NextSym();
            }

            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Всего токенов: {count}");

            File.WriteAllText(outputFile, tokenCodes.Trim());
            Console.WriteLine($"Коды токенов сохранены в: {outputFile}");
        }

        static string GetTokenDescription(TokenType token, LexicalAnalyzer lexer)
        {
            switch (token)
            {
                case TokenType.Ident:
                    return $"идентификатор '{lexer.CurrentLexeme}'";
                case TokenType.IntC:
                    return $"целое число '{lexer.CurrentLexeme}'";
                case TokenType.FloatC:
                    return $"вещественное число '{lexer.CurrentLexeme}'";
                case TokenType.StringC:
                    return $"строка '{lexer.CurrentLexeme}'";
                default:
                    return $"'{lexer.CurrentLexeme}'";
            }
        }

        static void SyntaxAnalysis(string inputFile)
        {
            InputOutput.Init(inputFile);
            LexicalAnalyzer lexer = new LexicalAnalyzer();
            SyntaxAnalyzer parser = new SyntaxAnalyzer(lexer);

            parser.Parse();

            Console.WriteLine(new string('-', 40));

            if (InputOutput.Errors.Count > 0)
            {
                Console.WriteLine($"Найдено ошибок: {InputOutput.Errors.Count}");
                foreach (var error in InputOutput.Errors)
                {
                    string desc = InputOutput.GetErrorDescription(error.ErrorCode);
                    Console.WriteLine($"  Строка {error.ErrorPosition.LineNumber}, " +
                                      $"позиция {error.ErrorPosition.CharNumber}: " +
                                      $"ошибка {error.ErrorCode} ({desc})");
                }
            }
            else
            {
                Console.WriteLine("Ошибок не найдено.");
            }
        }
    }
}