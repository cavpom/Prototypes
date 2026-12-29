using Assets.Scripts.Model.Base;

namespace Assets.Scripts.Modules.BigBass
{
    public abstract class BigBassFieldModule : SlotModule
    {
        public Symbols symbols;
        public Combinations combinations;
        public Reels reels;
        public GameField gameField;

        protected BigBassFieldModule(string name, string description) : base(name, description) { }
    }
}
