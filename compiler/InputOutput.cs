using System;
using System.Collections.Generic;
using System.IO;

namespace compiler
{
    public struct TextPosition
    {
        public uint LineNumber { get; set; }
        public byte CharNumber { get; set; }

        public TextPosition(uint lineNumber = 0, byte charNumber = 0)
        {
            LineNumber = lineNumber;
            CharNumber = charNumber;
        }
    }

    public struct Err
    {
        public TextPosition ErrorPosition { get; set; }
        public byte ErrorCode { get; set; }

        public Err(TextPosition errorPosition, byte errorCode)
        {
            ErrorPosition = errorPosition;
            ErrorCode = errorCode;
        }
    }

    internal class InputOutput
    {
        private const byte MaxErrors = 9;

        public static char Ch { get; set; }
        public static TextPosition PositionNow { get; set; } = new TextPosition();
        public static List<Err> Errors { get; } = new List<Err>();
        public static bool IsEOF { get; private set; } = false;

        private static string _line;
        private static byte _lastInLine = 0;
        private static StreamReader _file;
        private static uint _errCount = 0;

        public static void Init(string filePath)
        {
            IsEOF = false;
            _errCount = 0;
            Errors.Clear();

            if (File.Exists(filePath))
            {
                _file = new StreamReader(filePath);
                PositionNow = new TextPosition(1, 0);
                ReadNextLine();

                if (!IsEOF)
                {
                    Ch = _line[0];
                }
            }
            else
            {
                Console.WriteLine($"Ошибка: Файл {filePath} не найден!");
                IsEOF = true;
            }
        }

        public static void NextCh()
        {
            if (IsEOF) return;

            var currentPos = PositionNow;

            if (currentPos.CharNumber == _lastInLine)
            {
                ListThisLine();

                if (Errors.Count > 0)
                {
                    ListErrors();
                }

                ReadNextLine();
                currentPos.LineNumber++;
                currentPos.CharNumber = 0;
            }
            else
            {
                currentPos.CharNumber++;
            }

            PositionNow = currentPos;

            if (!IsEOF)
            {
                Ch = _line[PositionNow.CharNumber];
            }
        }

        private static void ListThisLine()
        {
            Console.WriteLine($"{PositionNow.LineNumber,4} | {_line}");
        }

        private static void ReadNextLine()
        {
            if (!_file.EndOfStream)
            {
                _line = _file.ReadLine() + " ";
                _lastInLine = (byte)(_line.Length - 1);
                Errors.Clear();
            }
            else
            {
                IsEOF = true;
                End();
            }
        }

        private static void End()
        {
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine($"Компиляция завершена: ошибок — {_errCount}!");
            _file.Close();
        }

        private static void ListErrors()
        {
            foreach (Err item in Errors)
            {
                _errCount++;
                string s = "**";

                if (_errCount < 10)
                {
                    s += "0";
                }
                s += $"{_errCount}**";

                int offset = 7 + item.ErrorPosition.CharNumber;
                s = s.PadRight(offset, ' ');

                s += $"^ ошибка код {item.ErrorCode}";
                Console.WriteLine(s);
            }
        }

        public static void Error(byte errorCode, TextPosition position)
        {
            if (Errors.Count <= MaxErrors)
            {
                Errors.Add(new Err(position, errorCode));
            }
        }
    }
}