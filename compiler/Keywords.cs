using System;
using System.Collections.Generic;

namespace compiler
{
    internal class Keywords
    {
        public Dictionary<byte, Dictionary<string, TokenType>> Kw { get; private set; }

        public Keywords()
        {
            Kw = new Dictionary<byte, Dictionary<string, TokenType>>();

            var tmp = new Dictionary<string, TokenType>
            {
                ["do"] = TokenType.DoSy,
                ["if"] = TokenType.IfSy,
                ["in"] = TokenType.InSy,
                ["of"] = TokenType.OfSy,
                ["or"] = TokenType.OrSy,
                ["to"] = TokenType.ToSy
            };
            Kw[2] = tmp;

            tmp = new Dictionary<string, TokenType>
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
            };
            Kw[3] = tmp;

            tmp = new Dictionary<string, TokenType>
            {
                ["then"] = TokenType.ThenSy,
                ["else"] = TokenType.ElseSy,
                ["case"] = TokenType.CaseSy,
                ["file"] = TokenType.FileSy,
                ["goto"] = TokenType.GotoSy,
                ["type"] = TokenType.TypeSy,
                ["with"] = TokenType.WithSy
            };
            Kw[4] = tmp;

            tmp = new Dictionary<string, TokenType>
            {
                ["begin"] = TokenType.BeginSy,
                ["while"] = TokenType.WhileSy,
                ["array"] = TokenType.ArraySy,
                ["const"] = TokenType.ConstSy,
                ["label"] = TokenType.LabelSy,
                ["until"] = TokenType.UntilSy
            };
            Kw[5] = tmp;

            tmp = new Dictionary<string, TokenType>
            {
                ["downto"] = TokenType.DownToSy,
                ["packed"] = TokenType.PackedSy,
                ["record"] = TokenType.RecordSy,
                ["repeat"] = TokenType.RepeatSy
            };
            Kw[6] = tmp;

            tmp = new Dictionary<string, TokenType>
            {
                ["program"] = TokenType.ProgramSy
            };
            Kw[7] = tmp;

            tmp = new Dictionary<string, TokenType>
            {
                ["function"] = TokenType.FunctionSy
            };
            Kw[8] = tmp;

            tmp = new Dictionary<string, TokenType>
            {
                ["procedure"] = TokenType.ProcedurenSy
            };
            Kw[9] = tmp;
        }
    }
}