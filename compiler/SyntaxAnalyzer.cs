using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace compiler
{
    internal class SyntaxAnalyzer
    {
        private readonly LexicalAnalyzer _lexer;
        private TokenType _sym;
        private readonly Dictionary<string, (string type, int dimensions)> _symbolTable;

        public SyntaxAnalyzer(LexicalAnalyzer lexer)
        {
            _lexer = lexer;
            _symbolTable = new Dictionary<string, (string, int)>();
            _sym = TokenType.Unknown;
        }

        private void NextSym()
        {
            _sym = _lexer.NextSym();
        }

        private void Accept(TokenType expected, byte errorCode)
        {
            if (_sym == expected)
            {
                NextSym();
            }
            else
            {
                InputOutput.Error(errorCode, _lexer.TokenPosition);
                while (_sym != expected && _sym != TokenType.Eof &&
                       _sym != TokenType.Semicolon && _sym != TokenType.EndSy)
                {
                    NextSym();
                }
                if (_sym == expected)
                {
                    NextSym();
                }
            }
        }

        private void SkipToSync(params TokenType[] syncTokens)
        {
            var syncSet = new HashSet<TokenType>(syncTokens);
            while (_sym != TokenType.Eof && !syncSet.Contains(_sym))
            {
                NextSym();
            }
        }

        private void CheckVarDeclared(string name)
        {
            if (!_symbolTable.ContainsKey(name.ToLower()))
            {
                InputOutput.Error(104, _lexer.TokenPosition);
            }
        }

        public void Parse()
        {
            NextSym();
            ParseProgramHeading();
            ParseDeclarationPart();
            ParseCompoundStatement();
            Accept(TokenType.Point, 61);

            if (_sym != TokenType.Eof && _sym != TokenType.Unknown)
            {
                InputOutput.Error(6, _lexer.TokenPosition);
            }

            Console.WriteLine($"\nАнализ завершен. Описано переменных: {_symbolTable.Count}");
            foreach (var item in _symbolTable)
            {
                Console.WriteLine($"  {item.Key}: {item.Value.type} (размерность: {item.Value.dimensions})");
            }
        }

        private void ParseProgramHeading()
        {
            if (_sym == TokenType.ProgramSy)
            {
                NextSym();
                Accept(TokenType.Ident, 2);
                Accept(TokenType.Semicolon, 14);
            }
        }

        private void ParseDeclarationPart()
        {
            while (_sym == TokenType.VarSy || _sym == TokenType.ConstSy ||
                   _sym == TokenType.TypeSy || _sym == TokenType.LabelSy ||
                   _sym == TokenType.ProcedureSy || _sym == TokenType.FunctionSy)
            {
                if (_sym == TokenType.VarSy)
                {
                    ParseVarDeclaration();
                }
                else
                {
                    SkipToSync(TokenType.BeginSy, TokenType.Eof);
                }
            }
        }

        private void ParseVarDeclaration()
        {
            NextSym();
            while (_sym == TokenType.Ident)
            {
                ParseVarDeclarationList();
            }
        }

        private void ParseVarDeclarationList()
        {
            List<string> variableNames = new List<string>();

            while (true)
            {
                if (_sym == TokenType.Ident)
                {
                    string varName = _lexer.CurrentLexeme.ToLower();

                    if (_symbolTable.ContainsKey(varName))
                    {
                        InputOutput.Error(101, _lexer.TokenPosition);
                    }
                    else
                    {
                        variableNames.Add(varName);
                    }

                    NextSym();
                }
                else
                {
                    InputOutput.Error(2, _lexer.TokenPosition);
                    break;
                }

                if (_sym == TokenType.Comma)
                {
                    NextSym();
                }
                else
                {
                    break;
                }
            }

            Accept(TokenType.Colon, 5);

            string typeName = "unknown";
            int dimensions = 0;

            if (_sym == TokenType.ArraySy)
            {
                var result = ParseArrayType();
                typeName = result.typeName;
                dimensions = result.dimensions;
            }
            else if (_sym == TokenType.Ident)
            {
                typeName = _lexer.CurrentLexeme.ToLower();
                NextSym();
            }
            else
            {
                InputOutput.Error(12, _lexer.TokenPosition);
            }

            foreach (string varName in variableNames)
            {
                if (!_symbolTable.ContainsKey(varName))
                {
                    _symbolTable[varName] = (typeName, dimensions);
                }
            }

            Accept(TokenType.Semicolon, 14);
        }

        private (string typeName, int dimensions) ParseArrayType()
        {
            NextSym();
            Accept(TokenType.LBracket, 11);

            if (_sym == TokenType.IntC)
            {
                NextSym();
            }
            else
            {
                InputOutput.Error(15, _lexer.TokenPosition);
            }

            Accept(TokenType.TwoPoints, 74);

            if (_sym == TokenType.IntC)
            {
                NextSym();
            }
            else
            {
                InputOutput.Error(15, _lexer.TokenPosition);
            }

            Accept(TokenType.RBracket, 12);
            Accept(TokenType.OfSy, 27);

            string elementType = "integer";
            if (_sym == TokenType.Ident)
            {
                elementType = _lexer.CurrentLexeme.ToLower();
                NextSym();
            }
            else
            {
                InputOutput.Error(12, _lexer.TokenPosition);
            }

            return ($"array of {elementType}", 1);
        }

        private void ParseCompoundStatement()
        {
            Accept(TokenType.BeginSy, 17);

            if (_sym != TokenType.EndSy && _sym != TokenType.Eof)
            {
                ParseStatementSequence();
            }

            Accept(TokenType.EndSy, 13);
        }

        private void ParseStatementSequence()
        {
            ParseStatement();

            while (_sym == TokenType.Semicolon)
            {
                NextSym();
                if (_sym == TokenType.EndSy || _sym == TokenType.Eof)
                {
                    break;
                }
                ParseStatement();
            }
        }

        private void ParseStatement()
        {
            switch (_sym)
            {
                case TokenType.Ident: 
                    ParseAssignment(); 
                    break;
                case TokenType.IfSy: 
                    ParseIfStatement(); 
                    break;
                case TokenType.WhileSy: 
                    ParseWhileStatement(); 
                    break;
                case TokenType.RepeatSy: 
                    ParseRepeatStatement(); 
                    break;
                case TokenType.ForSy: 
                    ParseForStatement();
                    break;
                case TokenType.BeginSy: 
                    ParseCompoundStatement(); 
                    break;
                default:
                    if (_sym != TokenType.Semicolon && _sym != TokenType.EndSy)
                    {
                        InputOutput.Error(6, _lexer.TokenPosition);
                    }
                    SkipToSync(TokenType.Semicolon, TokenType.EndSy, TokenType.Eof);
                    break;
            }
        }

        private void ParseAssignment()
        {
            string varName = _lexer.CurrentLexeme.ToLower();
            CheckVarDeclared(varName);

            bool isArray = _symbolTable.ContainsKey(varName) && _symbolTable[varName].dimensions > 0;

            NextSym();

            if (_sym == TokenType.LBracket)
            {
                if (!isArray)
                {
                    InputOutput.Error(138, _lexer.TokenPosition);
                }
                NextSym();
                ParseExpression();
                Accept(TokenType.RBracket, 12);
            }

            Accept(TokenType.Assign, 51);
            ParseExpression();
        }

        private void ParseIfStatement()
        {
            NextSym();
            ParseExpression();
            Accept(TokenType.ThenSy, 52);
            ParseStatement();

            if (_sym == TokenType.ElseSy)
            {
                NextSym();
                ParseStatement();
            }
        }

        private void ParseWhileStatement()
        {
            NextSym();
            ParseExpression();
            Accept(TokenType.DoSy, 54);
            ParseStatement();
        }

        private void ParseRepeatStatement()
        {
            NextSym();

            if (_sym != TokenType.UntilSy && _sym != TokenType.Eof)
            {
                ParseStatementSequence();
            }

            Accept(TokenType.UntilSy, 53);
            ParseExpression();
        }

        private void ParseForStatement()
        {
            NextSym();

            if (_sym == TokenType.Ident)
            {
                string loopVar = _lexer.CurrentLexeme.ToLower();
                CheckVarDeclared(loopVar);
                NextSym();
            }
            else
            {
                InputOutput.Error(2, _lexer.TokenPosition);
            }

            Accept(TokenType.Assign, 51);
            ParseExpression();

            if (_sym == TokenType.ToSy || _sym == TokenType.DownToSy)
            {
                NextSym();
            }
            else
            {
                InputOutput.Error(55, _lexer.TokenPosition);
            }

            ParseExpression();
            Accept(TokenType.DoSy, 54);
            ParseStatement();
        }

        private void ParseExpression()
        {
            ParseSimpleExpression();

            if (_sym == TokenType.Equal || _sym == TokenType.Later ||
                _sym == TokenType.Greater || _sym == TokenType.LaterEqual ||
                _sym == TokenType.GreaterEqual || _sym == TokenType.LaterGreater)
            {
                NextSym();
                ParseSimpleExpression();
            }
        }

        private void ParseSimpleExpression()
        {
            if (_sym == TokenType.Plus || _sym == TokenType.Minus)
            {
                NextSym();
            }

            ParseTerm();

            while (_sym == TokenType.Plus || _sym == TokenType.Minus || _sym == TokenType.OrSy)
            {
                NextSym();
                ParseTerm();
            }
        }

        private void ParseTerm()
        {
            ParseFactor();

            while (_sym == TokenType.Star || _sym == TokenType.Slash ||
                   _sym == TokenType.DivSy || _sym == TokenType.ModSy ||
                   _sym == TokenType.AndSy)
            {
                NextSym();
                ParseFactor();
            }
        }

        private void ParseFactor()
        {
            switch (_sym)
            {
                case TokenType.Ident:
                    string varName = _lexer.CurrentLexeme.ToLower();
                    CheckVarDeclared(varName);
                    NextSym();

                    if (_sym == TokenType.LBracket)
                    {
                        NextSym();
                        ParseExpression();
                        Accept(TokenType.RBracket, 12);
                    }
                    break;

                case TokenType.IntC:
                case TokenType.FloatC:
                    NextSym();
                    break;

                case TokenType.LeftPar:
                    NextSym();
                    ParseExpression();
                    Accept(TokenType.RightPar, 4);
                    break;

                case TokenType.NotSy:
                    NextSym();
                    ParseFactor();
                    break;

                default:
                    InputOutput.Error(58, _lexer.TokenPosition);
                    SkipToSync(TokenType.Semicolon, TokenType.EndSy, TokenType.Eof);
                    break;
            }
        }
    }
}
