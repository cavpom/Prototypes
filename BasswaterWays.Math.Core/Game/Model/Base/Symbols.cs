using System;
using System.Collections.Generic;

namespace Assets.Scripts.Model.Base
{
    public class Symbols
    {
        public Dictionary<string, Symbol> collection = new Dictionary<string, Symbol>();
        public IEnumerable<string> Keys => collection.Keys;

        public Symbols(string[] symbols)
        {
			foreach (var symbol in symbols)
            {
				UInt16 index = (UInt16)(collection.Count);
                if (symbol == "E") collection[symbol] = new FishSymbol(symbol, index);
                else if (symbol == MarkerSymbol.SymbolId) collection[symbol] = new MarkerSymbol(ColorMask.None, index);
                else collection[symbol] = new Symbol(symbol, index);
			}
		}

        public Symbol Get(string name)
        {
            if (collection.TryGetValue(name, out var symbol))
            {
                return symbol;
            }
            Console.WriteLine($"Symbol with name {name} not found");
            return null;
        }

    }
}
