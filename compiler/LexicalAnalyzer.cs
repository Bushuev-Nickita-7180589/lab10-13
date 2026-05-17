using System;

namespace compiler
{
    public enum TokenType : byte
    {
        Equal = 16,
        Comma = 20,
        Star = 21,
        Semicolon = 14,
        Colon = 5,
        Point = 61,
        Arrow = 62,
        LeftPar = 9,
        RightPar = 4,
        LBracket = 11,
        RBracket = 12,
        FlPar = 63,
        FrPar = 64,
        Later = 65,
        Greater = 66,
        LaterEqual = 67,
        GreaterEqual = 68,
        LaterGreater = 69,
        Plus = 70,
        Minus = 71,
        LComment = 72,
        RComment = 73,
        Assign = 51,
        TwoPoints = 74,
        Slash = 60,

        Ident = 2,
        FloatC = 82,
        IntC = 15,

        DoSy = 24,
        IfSy = 25,
        InSy = 26, 
        OfSy = 27, 
        OrSy = 28, 
        ToSy = 29,

        EndSy = 30,
        CaseSy = 31, 
        VarSy = 32, 
        DivSy = 33,
        AndSy = 34,
        NotSy = 35, 
        ForSy = 36, 
        ModSy = 37, 
        NilSy = 38, 
        SetSy = 39,

        ThenSy = 40,
        ElseSy = 41,
        FileSy = 42,
        GotoSy = 43,
        TypeSy = 44,
        WithSy = 45,

        BeginSy = 46,
        WhileSy = 47,
        ArraySy = 48, 
        ConstSy = 49,
        LabelSy = 50,
        UntilSy = 52,

        DownToSy = 53,
        PackedSy = 54,
        RecordSy = 55,
        RepeatSy = 56,

        ProgramSy = 122,
        FunctionSy = 123,
        ProcedurenSy = 124
    }

    internal class LexicalAnalyzer
    {
        private TokenType _symbol;
        private TextPosition _token;
        private string _addrName;
        private int _nmbInt;
        private float _nmbFloat;
        private char _oneSymbol;

        private readonly Keywords _keywordsManager = new Keywords();

        public TokenType NextSym()
        {
            while (!InputOutput.IsEOF && (InputOutput.Ch == ' ' || InputOutput.Ch == '\n' || InputOutput.Ch == '\r' || InputOutput.Ch == '\t'))
            {
                InputOutput.NextCh();
            }

            if (InputOutput.IsEOF)
            {
                return 0;
            }

            _token.LineNumber = InputOutput.PositionNow.LineNumber;
            _token.CharNumber = InputOutput.PositionNow.CharNumber;

            if (char.IsDigit(InputOutput.Ch))
            {
                byte digit;
                short maxInt = short.MaxValue;
                _nmbInt = 0;

                while (char.IsDigit(InputOutput.Ch))
                {
                    digit = (byte)(InputOutput.Ch - '0');
                    if (_nmbInt < maxInt / 10 || (_nmbInt == maxInt / 10 && digit <= maxInt % 10))
                    {
                        _nmbInt = 10 * _nmbInt + digit;
                    }
                    else
                    {
                        InputOutput.Error(203, InputOutput.PositionNow);
                        _nmbInt = 0;
                        while (char.IsDigit(InputOutput.Ch))
                        {
                            InputOutput.NextCh();
                        }
                    }
                    InputOutput.NextCh();
                }
                _symbol = TokenType.IntC;
            }
            else if (char.IsLetter(InputOutput.Ch))
            {
                string name = "";
                while (char.IsLetterOrDigit(InputOutput.Ch))
                {
                    name += InputOutput.Ch;
                    InputOutput.NextCh();
                }

                string lowerName = name.ToLower();
                byte length = (byte)lowerName.Length;

                if (_keywordsManager.Kw.ContainsKey(length) && _keywordsManager.Kw[length].ContainsKey(lowerName))
                {
                    _symbol = _keywordsManager.Kw[length][lowerName];
                }
                else
                {
                    _symbol = TokenType.Ident;
                    _addrName = name;
                }
            }
            else
            {
                switch (InputOutput.Ch)
                {
                    case '<':
                        InputOutput.NextCh();
                        if (InputOutput.Ch == '=')
                        {
                            _symbol = TokenType.LaterEqual;
                            InputOutput.NextCh();
                        }
                        else if (InputOutput.Ch == '>')
                        {
                            _symbol = TokenType.LaterGreater;
                            InputOutput.NextCh();
                        }
                        else
                        {
                            _symbol = TokenType.Later;
                        }
                        break;

                    case ':':
                        InputOutput.NextCh();
                        if (InputOutput.Ch == '=')
                        {
                            _symbol = TokenType.Assign;
                            InputOutput.NextCh();
                        }
                        else
                        {
                            _symbol = TokenType.Colon;
                        }
                        break;

                    case ';':
                        _symbol = TokenType.Semicolon;
                        InputOutput.NextCh();
                        break;

                    case '.':
                        InputOutput.NextCh();
                        if (InputOutput.Ch == '.')
                        {
                            _symbol = TokenType.TwoPoints;
                            InputOutput.NextCh();
                        }
                        else
                        {
                            _symbol = TokenType.Point;
                        }
                        break;

                    default:
                        InputOutput.NextCh();
                        break;
                }
            }

            return _symbol;
        }
    }
}