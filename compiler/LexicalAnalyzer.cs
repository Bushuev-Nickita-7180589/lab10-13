using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace compiler
{
    internal class LexicalAnalyzer
    {
        private readonly Keywords _keywordsManager;
        private TextPosition _tokenPosition;

        public string CurrentLexeme { get; private set; }
        public int IntValue { get; private set; }
        public float FloatValue { get; private set; }
        public TextPosition TokenPosition => _tokenPosition;

        private const int MaxInt = 32767;

        public LexicalAnalyzer()
        {
            _keywordsManager = new Keywords();
            _tokenPosition = new TextPosition(1, 0);
            CurrentLexeme = string.Empty;
            IntValue = 0;
            FloatValue = 0.0f;
        }

        public TokenType NextSym()
        {
            while (true)
            {
                while (!InputOutput.IsEOF &&
                       (InputOutput.Ch == ' ' || InputOutput.Ch == '\n' ||
                        InputOutput.Ch == '\r' || InputOutput.Ch == '\t'))
                {
                    InputOutput.NextCh();
                }

                if (InputOutput.IsEOF)
                {
                    return TokenType.Eof;
                }

                _tokenPosition = InputOutput.PositionNow;
                CurrentLexeme = string.Empty;

                TokenType token;
                if (char.IsDigit(InputOutput.Ch))
                {
                    token = RecognizeNumber();
                }
                else if (char.IsLetter(InputOutput.Ch) || InputOutput.Ch == '_')
                {
                    token = RecognizeIdentifier();
                }
                else
                {
                    token = RecognizeSpecialSymbol();
                }

                if (token == TokenType.LComment)
                {
                    while (!InputOutput.IsEOF)
                    {
                        if (InputOutput.Ch == '*' && InputOutput.PeekCh() == ')')
                        {
                            InputOutput.NextCh();
                            InputOutput.NextCh();
                            break;
                        }
                        InputOutput.NextCh();
                    }
                    continue;
                }

                return token;
            }
        }

        private TokenType RecognizeNumber()
        {
            bool isFloat = false;
            long intPart = 0;
            int digitCount = 0;
            StringBuilder lexemeBuilder = new StringBuilder();

            while (!InputOutput.IsEOF && char.IsDigit(InputOutput.Ch))
            {
                int digit = InputOutput.Ch - '0';
                intPart = intPart * 10 + digit;
                digitCount++;
                lexemeBuilder.Append(InputOutput.Ch);
                InputOutput.NextCh();
            }

            if (digitCount > 5)
            {
                InputOutput.Error(203, _tokenPosition);
            }

            if (!InputOutput.IsEOF && InputOutput.Ch == '.')
            {
                if (InputOutput.PeekCh() == '.')
                {
                    isFloat = false;
                }
                else
                {
                    isFloat = true;
                    lexemeBuilder.Append('.');
                    InputOutput.NextCh();

                    while (!InputOutput.IsEOF && char.IsDigit(InputOutput.Ch))
                    {
                        lexemeBuilder.Append(InputOutput.Ch);
                        InputOutput.NextCh();
                    }
                }
            }

            CurrentLexeme = lexemeBuilder.ToString();

            if (!isFloat)
            {
                IntValue = intPart > MaxInt ? MaxInt : (int)intPart;
                return TokenType.IntC;
            }
            else
            {
                if (float.TryParse(CurrentLexeme, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float floatResult))
                {
                    FloatValue = floatResult;
                }
                return TokenType.FloatC;
            }
        }

        private TokenType RecognizeIdentifier()
        {
            StringBuilder lexemeBuilder = new StringBuilder();
            while (!InputOutput.IsEOF && (char.IsLetterOrDigit(InputOutput.Ch) || InputOutput.Ch == '_'))
            {
                lexemeBuilder.Append(InputOutput.Ch);
                InputOutput.NextCh();
            }

            CurrentLexeme = lexemeBuilder.ToString();

            if (CurrentLexeme.Length > 8)
            {
                InputOutput.Error(102, _tokenPosition);
            }

            string lowerLexeme = CurrentLexeme.ToLower();
            byte length = (byte)lowerLexeme.Length;

            if (length <= 9 && _keywordsManager.Kw.ContainsKey(length) &&
                _keywordsManager.Kw[length].ContainsKey(lowerLexeme))
            {
                return _keywordsManager.Kw[length][lowerLexeme];
            }

            return TokenType.Ident;
        }

        private TokenType RecognizeSpecialSymbol()
        {
            char currentChar = InputOutput.Ch;
            CurrentLexeme = currentChar.ToString();
            InputOutput.NextCh();

            switch (currentChar)
            {
                case ':':
                    if (!InputOutput.IsEOF && InputOutput.Ch == '=')
                    {
                        CurrentLexeme += InputOutput.Ch;
                        InputOutput.NextCh();
                        return TokenType.Assign;
                    }
                    return TokenType.Colon;
                case '<':
                    if (!InputOutput.IsEOF && InputOutput.Ch == '=')
                    {
                        CurrentLexeme += InputOutput.Ch; InputOutput.NextCh(); return TokenType.LaterEqual;
                    }
                    if (!InputOutput.IsEOF && InputOutput.Ch == '>')
                    {
                        CurrentLexeme += InputOutput.Ch; InputOutput.NextCh(); return TokenType.LaterGreater;
                    }
                    return TokenType.Later;
                case '>':
                    if (!InputOutput.IsEOF && InputOutput.Ch == '=')
                    {
                        CurrentLexeme += InputOutput.Ch; InputOutput.NextCh(); return TokenType.GreaterEqual;
                    }
                    return TokenType.Greater;
                case '.':
                    if (!InputOutput.IsEOF && InputOutput.Ch == '.')
                    {
                        CurrentLexeme += InputOutput.Ch; InputOutput.NextCh(); return TokenType.TwoPoints;
                    }
                    return TokenType.Point;
                case ';':
                    return TokenType.Semicolon;
                case '=':
                    return TokenType.Equal;
                case ',': 
                    return TokenType.Comma;
                case '*':
                    if (!InputOutput.IsEOF && InputOutput.Ch == ')')
                    {
                        CurrentLexeme += InputOutput.Ch; InputOutput.NextCh(); return TokenType.RComment;
                    }
                    return TokenType.Star;
                case '/':
                    return TokenType.Slash;
                case '+':
                    return TokenType.Plus;
                case '-':
                    return TokenType.Minus;
                case '(':
                    if (!InputOutput.IsEOF && InputOutput.Ch == '*')
                    {
                        CurrentLexeme += InputOutput.Ch; InputOutput.NextCh(); return TokenType.LComment;
                    }
                    return TokenType.LeftPar;
                case ')':
                    return TokenType.RightPar;
                case '[':
                    return TokenType.LBracket;
                case ']': 
                    return TokenType.RBracket;
                case '^':
                    return TokenType.Arrow;
                case '{': 
                    return TokenType.FlPar;
                case '}': 
                    return TokenType.FrPar;
                default:
                    InputOutput.Error(1, _tokenPosition);
                    return TokenType.Unknown;
            }
        }
    }
}
