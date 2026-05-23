using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace compiler
{
    public readonly struct TextPosition
    {
        public uint LineNumber { get; }
        public byte CharNumber { get; }

        public TextPosition(uint lineNumber, byte charNumber)
        {
            LineNumber = lineNumber;
            CharNumber = charNumber;
        }
    }

    public readonly struct Err
    {
        public TextPosition ErrorPosition { get; }
        public byte ErrorCode { get; }

        public Err(TextPosition errorPosition, byte errorCode)
        {
            ErrorPosition = errorPosition;
            ErrorCode = errorCode;
        }
    }

    internal static class InputOutput
    {
        private const byte MaxErrors = 9;
        private const byte MaxErrorsPerLine = 3;

        public static char Ch { get; private set; }
        public static TextPosition PositionNow { get; private set; }
        public static List<Err> Errors { get; }
        public static bool IsEOF { get; private set; }

        private static string _line;
        private static byte _lastInLine;
        private static StreamReader _file;
        private static uint _errCount;
        private static readonly List<Err> _currentLineErrors;

        static InputOutput()
        {
            Errors = new List<Err>();
            _currentLineErrors = new List<Err>();
            _line = string.Empty;
            IsEOF = true;
        }

        public static void Init(string filePath)
        {
            IsEOF = false;
            _errCount = 0;
            Errors.Clear();
            _currentLineErrors.Clear();

            if (File.Exists(filePath))
            {
                _file = new StreamReader(filePath);
                PositionNow = new TextPosition(1, 0);
                ReadNextLine();

                if (!IsEOF && _line.Length > 0)
                {
                    Ch = _line[0];
                }
                else
                {
                    IsEOF = true;
                    Ch = '\0';
                }
            }
            else
            {
                Console.WriteLine($"Ошибка: Файл {filePath} не найден!");
                IsEOF = true;
                Ch = '\0';
            }
        }

        public static void NextCh()
        {
            if (IsEOF)
            {
                Ch = '\0';
                return;
            }

            var currentPos = PositionNow;

            if (currentPos.CharNumber >= _lastInLine)
            {
                ListThisLine();
                ListCurrentLineErrors();
                ReadNextLine();

                if (!IsEOF)
                {
                    PositionNow = new TextPosition(currentPos.LineNumber + 1, 0);
                }
                else
                {
                    Ch = '\0';
                    return;
                }
            }
            else
            {
                PositionNow = new TextPosition(currentPos.LineNumber, (byte)(currentPos.CharNumber + 1));
            }

            if (!IsEOF && PositionNow.CharNumber < _line.Length)
            {
                Ch = _line[PositionNow.CharNumber];
            }
            else
            {
                Ch = '\0';
            }
        }

        public static char PeekCh()
        {
            if (IsEOF)
            {
                return '\0';
            }
            int nextIndex = PositionNow.CharNumber + 1;
            return nextIndex < _line.Length ? _line[nextIndex] : '\0';
        }

        private static void ListThisLine()
        {
            if (!string.IsNullOrEmpty(_line))
            {
                string displayLine = _line.TrimEnd();
                Console.WriteLine($"{PositionNow.LineNumber,4} | {displayLine}");
            }
        }

        private static void ReadNextLine()
        {
            if (_file != null && !_file.EndOfStream)
            {
                _line = _file.ReadLine();
                if (_line == null)
                {
                    IsEOF = true;
                    End();
                    return;
                }

                _line += " ";
                _lastInLine = (byte)(_line.Length - 1);
                _currentLineErrors.Clear();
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
            Console.WriteLine($"Компиляция завершена: ошибок — {_errCount}");
            _file?.Close();
        }

        private static void ListCurrentLineErrors()
        {
            foreach (Err item in _currentLineErrors)
            {
                _errCount++;
                string s = $"**{_errCount:D2}**";

                int offset = 7 + item.ErrorPosition.CharNumber;
                if (offset > s.Length)
                {
                    s = s.PadRight(offset, ' ');
                }

                string desc = GetErrorDescription(item.ErrorCode);
                s += $"^ ошибка код {item.ErrorCode} ({desc})";
                Console.WriteLine(s);
            }
            _currentLineErrors.Clear();
        }

        public static void Error(byte errorCode, TextPosition position)
        {
            Err newError = new Err(position, errorCode);

            if (Errors.Count < MaxErrors)
            {
                Errors.Add(newError);
            }

            if (_currentLineErrors.Count < MaxErrorsPerLine)
            {
                _currentLineErrors.Add(newError);
            }
        }

        public static string GetErrorDescription(byte errorCode)
        {
            switch (errorCode)
            {
                case 1:
                    return "Недопустимый символ";
                case 2: 
                    return "Ожидался идентификатор";
                case 4: 
                    return "Ожидалась ')'";
                case 5:
                    return "Ожидалось ':'";
                case 6:
                    return "Синтаксическая ошибка / Лишние символы";
                case 11:
                    return "Ожидалась '['";
                case 12:
                    return "Ожидалось ']' или тип";
                case 13:
                    return "Ожидалось 'end'";
                case 14:
                    return "Ожидалась ';'";
                case 15: 
                    return "Ожидалась целая константа";
                case 17: 
                    return "Ожидалось 'begin'";
                case 27:
                    return "Ожидалось 'of'";
                case 51:
                    return "Ожидалось ':='";
                case 52:
                    return "Ожидалось 'then'";
                case 53:
                    return "Ожидалось 'until'";
                case 54:
                    return "Ожидалось 'do'";
                case 55:
                    return "Ожидалось 'to' или 'downto'";
                case 58:
                    return "Ошибка в выражении";
                case 61: 
                    return "Ожидалась '.' в конце";
                case 74:
                    return "Ожидалось '..'";
                case 101:
                    return "Повторное описание переменной";
                case 102:
                    return "Слишком длинный идентификатор";
                case 104:
                    return "Переменная не описана";
                case 138:
                    return "Переменная не является массивом";
                case 203:
                    return "Слишком длинное число / Переполнение";
                default:
                    return "Неизвестная ошибка";
            }
        }
    }
}
