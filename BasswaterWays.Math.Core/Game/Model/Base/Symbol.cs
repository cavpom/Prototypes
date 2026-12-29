using System;

namespace Assets.Scripts.Model.Base
{
    public class Symbol
    {
        public static Symbol Empty = new Symbol(" ", 0);

		public string Id;
        public UInt16 Index;
        public bool IsWild => Id == "W";
		public bool IsEmpty => Id == " ";
		public bool IsMarker => Id == MarkerSymbol.SymbolId;
        public Symbol(string id, UInt16 index = 0)
        {
            this.Id = id;
            this.Index = index;
		}

        public override string ToString()
        {
			//ʘ⦿❂◎¤◈✪

			return Id != "O" ? Id : "✪";
        }

		public string ToServerString()
        {
            switch (Id)
            {
                case "O": return "S";
                default: return Id;
            }
        }

    }
}
