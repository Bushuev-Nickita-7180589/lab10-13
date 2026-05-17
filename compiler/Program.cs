using System;
using System.IO;

namespace compiler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Запуск тестирования модуля ввода-вывода ===\n");

            RunStandardTest();
            RunEmptyFileTest();
            RunErrorOverflowTest();

            Console.WriteLine("\nВсе тесты завершены. Нажмите Enter для выхода...");
            Console.ReadLine();
        }

        private static void RunStandardTest()
        {
            Console.WriteLine("--- ТЕСТ 1: Стандартный файл с симуляцией ошибки ---");
            string filePath = "test_standard.pas";
            File.WriteAllText(filePath,
@"program Test;
var
  x: integer;
begin
  x := 10;
  if x > 5 then
end.");

            InputOutput.Init(filePath);

            while (!InputOutput.IsEOF)
            {
                if (InputOutput.PositionNow.LineNumber == 5 && InputOutput.PositionNow.CharNumber == 5)
                {
                    InputOutput.Error(51, InputOutput.PositionNow);
                }

                InputOutput.NextCh();
            }
            Console.WriteLine();
        }

        private static void RunEmptyFileTest()
        {
            Console.WriteLine("--- ТЕСТ 2: Пустой файл ---");
            string filePath = "test_empty.pas";
            File.WriteAllText(filePath, "");

            InputOutput.Init(filePath);

            while (!InputOutput.IsEOF)
            {
                InputOutput.NextCh();
            }
            Console.WriteLine();
        }

        private static void RunErrorOverflowTest()
        {
            Console.WriteLine("--- ТЕСТ 3: Превышение лимита ошибок (больше 9) ---");
            string filePath = "test_errors.pas";
            File.WriteAllText(filePath, "строка с кучей ошибок");

            InputOutput.Init(filePath);

            while (!InputOutput.IsEOF)
            {
                InputOutput.Error(99, InputOutput.PositionNow);
                InputOutput.NextCh();
            }
            Console.WriteLine();
        }
    }
}