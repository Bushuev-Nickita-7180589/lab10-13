using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace compiler
{
    public enum TokenType : byte
    {
        Unknown = 0, Eof = 1, Ident = 2, IntC = 15, FloatC = 82, StringC = 83,
        Semicolon = 14, Colon = 5, Comma = 20, Point = 61, TwoPoints = 74,
        Equal = 16, Star = 21, Slash = 60, Plus = 70, Minus = 71, Arrow = 62, Assign = 51,
        LeftPar = 9, RightPar = 4, LBracket = 11, RBracket = 12, FlPar = 63, FrPar = 64,
        Later = 65, Greater = 66, LaterEqual = 67, GreaterEqual = 68, LaterGreater = 69,
        LComment = 72, RComment = 73,
        DoSy = 24, IfSy = 25, InSy = 26, OfSy = 27, OrSy = 28, ToSy = 29, EndSy = 30, CaseSy = 31, VarSy = 32,
        DivSy = 33, AndSy = 34, NotSy = 35, ForSy = 36, ModSy = 37, NilSy = 38, SetSy = 39,
        ThenSy = 40, ElseSy = 41, FileSy = 42, GotoSy = 43, TypeSy = 44, WithSy = 45,
        BeginSy = 46, WhileSy = 47, ArraySy = 48, ConstSy = 49, LabelSy = 50, UntilSy = 52,
        DownToSy = 53, PackedSy = 54, RecordSy = 55, RepeatSy = 56,
        ProgramSy = 122, FunctionSy = 123, ProcedureSy = 124
    }

    internal class Keywords
    {
        public Dictionary<byte, Dictionary<string, TokenType>> Kw { get; private set; }

        public Keywords()
        {
            Kw = new Dictionary<byte, Dictionary<string, TokenType>>
            {
                [2] = new Dictionary<string, TokenType> 
                { 
                    ["do"] = TokenType.DoSy, 
                    ["if"] = TokenType.IfSy, 
                    ["in"] = TokenType.InSy, 
                    ["of"] = TokenType.OfSy,
                    ["or"] = TokenType.OrSy, 
                    ["to"] = TokenType.ToSy 
                },
                [3] = new Dictionary<string, TokenType> 
                { 
                    ["end"] = TokenType.EndSy,
                    ["var"] = TokenType.VarSy,
                    ["div"] = TokenType.DivSy,
                    ["and"] = TokenType.AndSy,
                    ["not"] = TokenType.NotSy, 
                    ["for"] = TokenType.ForSy, 
                    ["mod"] = TokenType.ModSy,
                    ["nil"] = TokenType.NilSy, 
                    ["set"] = TokenType.SetSy
                },
                [4] = new Dictionary<string, TokenType> 
                { 
                    ["then"] = TokenType.ThenSy, 
                    ["else"] = TokenType.ElseSy,
                    ["case"] = TokenType.CaseSy, 
                    ["file"] = TokenType.FileSy, 
                    ["goto"] = TokenType.GotoSy, 
                    ["type"] = TokenType.TypeSy,
                    ["with"] = TokenType.WithSy
                },
                [5] = new Dictionary<string, TokenType> 
                { 
                    ["begin"] = TokenType.BeginSy, 
                    ["while"] = TokenType.WhileSy, 
                    ["array"] = TokenType.ArraySy,
                    ["const"] = TokenType.ConstSy,
                    ["label"] = TokenType.LabelSy,
                    ["until"] = TokenType.UntilSy
                },
                [6] = new Dictionary<string, TokenType> 
                {
                    ["downto"] = TokenType.DownToSy,
                    ["packed"] = TokenType.PackedSy,
                    ["record"] = TokenType.RecordSy,
                    ["repeat"] = TokenType.RepeatSy 
                },
                [7] = new Dictionary<string, TokenType> 
                { 
                    ["program"] = TokenType.ProgramSy
                },
                [8] = new Dictionary<string, TokenType> 
                {
                    ["function"] = TokenType.FunctionSy
                },
                [9] = new Dictionary<string, TokenType> 
                {
                    ["procedure"] = TokenType.ProcedureSy 
                }
            };
        }
    }
}
