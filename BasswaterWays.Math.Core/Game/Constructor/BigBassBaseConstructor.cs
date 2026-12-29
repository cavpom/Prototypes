using Assets.Scripts.Configs.Abstract;
using Assets.Scripts.Model.Base;
using Assets.Scripts.Modules.BigBass;
using Assets.Scripts.Services;
using Assets.Scripts.Utils;

namespace Assets.Scripts.Constructor
{
    public class BigBassBaseConstructor : BigBassFieldConstructor<BigBassSlotModule>
    {
        public BigBassBaseConstructor(BaseAbstractConfig config, IRandom random) : base(config, random) { }

        protected override BigBassSlotModule CreateModule() => new BigBassSlotModule(config.Name, config.Description);

        protected override void Construct()
        {
            base.Construct();
            InitOverlayService();
            InitFishSymbolFactory();
        }

        protected virtual void InitOverlayService()
        {
            module.overlayService = new OverlayService(module.gameField, (MarkerSymbol)module.symbols.Get(MarkerSymbol.SymbolId), random);
            module.overlayService.SetMarkerMaskWeights(config.MarkerMaskWeights);
            module.mysteryTriggerService = new MysteryTriggerService(config.TriggerProbabilityByMask, random);
        }

        protected virtual void InitFishSymbolFactory()
        {
            module.fishSymbolFactory = new FishSymbolFactory(
                (FishSymbol)module.symbols.Get("E"), config.FishPrizeWeights, random);
        }

    }
}
