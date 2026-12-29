using Assets.Scripts.Modules.Interfaces;
using Assets.Scripts.Utils;

namespace Assets.Scripts.Modules
{
	public class MainModule : Agregator, IMainModule
    {
        public const string BASE = "base";
		public const string BONUS = "bonus";

		public double BuyPrice = 1.0;

		public override double Weight
        {
            get
            {
                return 1.0;
            }
            set { }
        }

        public MainModule(IRandom random) : base("Main Module", random) { }

        public override void Initialize()
        {
            base.Initialize();
        }

        public override void Calculate()
        {
            base.Calculate();
        }

        public IModule GetRandomLeafOf(string id)
        {
            IAgregator module = Get<IAgregator>(id);
            if (module != null)
            {
                return module.GetRandomLeaf();
            }
            else
            {
                throw new System.Exception($"Cannot het GetRandomLeafOf of {id} module");
            }
        }
    }
}
