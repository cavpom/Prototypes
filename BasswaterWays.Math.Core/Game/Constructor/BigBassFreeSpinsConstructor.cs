using System;
using Assets.Scripts.Configs.FreeSpins;
using Assets.Scripts.Model.Base;
using Assets.Scripts.Modules.BigBass;
using Assets.Scripts.Services;
using Assets.Scripts.Utils;

namespace Assets.Scripts.Constructor
{
    public sealed class BigBassFreeSpinsConstructor : BigBassFieldConstructor<BigBassFreeSpinsModule>
    {
        private FreeSpinsTestConfig FreeSpinsConfig => (FreeSpinsTestConfig)config;

        public BigBassFreeSpinsConstructor(FreeSpinsTestConfig config, IRandom random) : base(config, random) { }

        protected override BigBassFreeSpinsModule CreateModule() => new BigBassFreeSpinsModule(config.Name, config.Description);

        protected override void Construct()
        {
            base.Construct();

            InitFisherScheduler();
			InitFishSymbolFactories();

			module.Calculate();
        }

        private void InitFisherScheduler()
		{
			double[][] weights = FreeSpinsConfig.FisherCountWeightsByTier;
			if (weights.Length != module.CollectMultipliersByTier.Length)
				throw new ArgumentException("Fisher weights and collect multipliers must cover the same tiers.");
			module.fisherScheduler = new FisherScheduler(weights, module.FreeSpinsPerTier, random);
		}

		private void InitFishSymbolFactories()
        {
			var fish = (FishSymbol)module.symbols.Get("E");
			module.fishWithoutFisher = new FishSymbolFactory(fish, FreeSpinsConfig.FishPrizeWeights, random);
			module.fishWithFisher = new FishSymbolFactory(fish, FreeSpinsConfig.FishPrizeWeightsWithFisher, random);
		}
	}
}
